using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class AnimationAndMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5.0f;
    public float rotationSpeed = 5.0f;
    public float animationSpeed = 1.0f;
    public float runMultiplier = 3.0f;

    [Header("Jump Settings")]
    public float maxJumpHeight = 1.0f;
    public float maxJumpTime = 0.75f;
    public float secondJumpAdditionalHeight = 0.5f;
    public float thirdJumpAdditionalHeight = 0.5f;

    [Header("FX Settings")]
    public AudioClip jumpSound;
    public AudioSource audioSource;
    public ParticleSystem jumpParticlePrefab;

    [Header("Throw Settings")]
    public GameObject thrownObjectPrefab; // Assign in Inspector
    public Transform throwingPosition;   // Transform of the hand or throw origin
    public float throwForce = 20f;    // Adjust as needed

    // Declare reference variables
    PlayerInput playerInput;
    CharacterController characterController;
    Animator animator;

    // Variables to store optimized setter/getter parameter IDs
    int isWalkingHash;
    int isRunningHash;
    int isJumpingHash;
    int jumpCountHash;
    int throwHash;
    int isDeadHash;

    // Variables to store player input values
    Vector2 currentMovementInput;
    Vector3 currentMovement;
    Vector3 currentRunMovement;
    Vector3 appliedMovement;
    bool isMovementPressed;
    bool isRunPressed;
    bool isThrowPressed;

    // Gravity variables
    float gravity = -9.8f;
    float groundedGravity = -0.05f;

    // Jumping variables
    bool jumpRequested = false; // New flag to track jump button presses
    float initialJumpVelocity;
    bool isJumpAnimating = false;
    int jumpCount = 0;
    Dictionary<int, float> initialJumpVelocities = new Dictionary<int, float>();
    Coroutine currentJumpResetRoutine = null;

    // Dead variables
    bool isDead = false;

    public bool IsDead
    {
        set
        {
            Debug.Log($"IsDead = {isDead}, value = {value}");
            if (value != isDead)
            {
                animator.SetBool(isDeadHash, value);
                isDead = value;
            }
        }

        get
        {
            return isDead;
        }
    }

    // Awake is called earlier than Start() in Unity's event life cycle
    void Awake()
    {
        // Initially set reference variables
        playerInput = new PlayerInput();
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        // Set the parameter hash references
        isWalkingHash = Animator.StringToHash("isWalking");
        isRunningHash = Animator.StringToHash("isRunning");
        isJumpingHash = Animator.StringToHash("isJumping");
        jumpCountHash = Animator.StringToHash("jumpCount");
        throwHash = Animator.StringToHash("throw");
        isDeadHash = Animator.StringToHash("isDead");

        // Set the player input callbacks
        playerInput.CharacterControls.Move.started += OnMovementInput;
        playerInput.CharacterControls.Move.canceled += OnMovementInput;
        playerInput.CharacterControls.Move.performed += OnMovementInput;
        playerInput.CharacterControls.Run.started += OnRun;
        playerInput.CharacterControls.Run.canceled += OnRun;
        playerInput.CharacterControls.Jump.started += OnJump;
        playerInput.CharacterControls.Jump.canceled += OnJump;
        playerInput.CharacterControls.Throw.started += OnThrow;
        playerInput.CharacterControls.Throw.canceled += OnThrow;

        SetupJumpVariables();
    }

    void OnMovementInput(InputAction.CallbackContext context)
    {
        currentMovementInput = context.ReadValue<Vector2>();
        // Calculate movement direction based on player's orientation
        currentMovement = (transform.forward * currentMovementInput.y + transform.right * currentMovementInput.x).normalized;
        currentRunMovement = currentMovement * runMultiplier;
        isMovementPressed = currentMovementInput.x != 0 || currentMovementInput.y != 0;
    }

    void OnRun(InputAction.CallbackContext context)
    {
        isRunPressed = context.ReadValueAsButton();
    }

    void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            jumpRequested = true;
        }
    }

    void OnThrow(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isThrowPressed = true;
        }
    }

    void SetupJumpVariables()
    {
        float timeToApex = maxJumpTime / 2;
        gravity = (-2 * maxJumpHeight) / Mathf.Pow(timeToApex, 2);
        initialJumpVelocity = (2 * maxJumpHeight) / timeToApex;
        // second jump
        timeToApex = Mathf.Sqrt((2 * secondJumpAdditionalHeight) / -gravity);
        float secondJumpInitialJumpVelocity = (2 * secondJumpAdditionalHeight) / timeToApex;
        // third jump
        timeToApex = Mathf.Sqrt((2 * thirdJumpAdditionalHeight) / -gravity);
        float thirdJumpInitialJumpVelocity = (2 * thirdJumpAdditionalHeight) / timeToApex;

        initialJumpVelocities.Clear();
        initialJumpVelocities.Add(1, initialJumpVelocity);
        initialJumpVelocities.Add(2, secondJumpInitialJumpVelocity);
        initialJumpVelocities.Add(3, thirdJumpInitialJumpVelocity);
    }

    void HandleRotation()
    {
        // the change in position our character should point to
        Vector3 positionToLookAt;
        positionToLookAt.x = currentMovement.x;
        positionToLookAt.y = 0.0f;
        positionToLookAt.z = currentMovement.z;

        // the current rotation of our character
        Quaternion currentRotation = transform.rotation;

        if (isMovementPressed)
        {
            // create a new rotation based on where the player is currently pressing
            Quaternion targetRotation = Quaternion.LookRotation(positionToLookAt);
            transform.rotation = Quaternion.Slerp(currentRotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void HandleAnimation()
    {
        bool isWalking = animator.GetBool(isWalkingHash);
        bool isRunning = animator.GetBool(isRunningHash);

        if (isMovementPressed && !isWalking)
        {
            animator.SetBool(isWalkingHash, true);
        }
        else if (!isMovementPressed && isWalking)
        {
            animator.SetBool(isWalkingHash, false);
        }

        if ((isMovementPressed && isRunPressed) && !isRunning)
        {
            animator.SetBool(isRunningHash, true);
        }
        else if ((!isMovementPressed || !isRunPressed) && isRunning)
        {
            animator.SetBool(isRunningHash, false);
        }

        if (isThrowPressed)
        {
            animator.SetTrigger(throwHash);
            isThrowPressed = false;
        }
    }

    void HandleGravity()
    {
        bool isFalling = currentMovement.y <= 0.0f;
        float fallMultiplier = 2.0f;

        if (characterController.isGrounded) // apply proper gravity if the player is grounded or not
        {
            if (isJumpAnimating)
            {
                animator.SetBool(isJumpingHash, false);
                isJumpAnimating = false;
                currentJumpResetRoutine = StartCoroutine(JumpResetRoutine());
            }
            currentMovement.y = groundedGravity;
            appliedMovement.y = groundedGravity;
        }
        else if (isFalling) // additional gravity applied after reaching apex of jump
        {
            float previousYVelocity = currentMovement.y;
            currentMovement.y = currentMovement.y + (gravity * fallMultiplier * Time.deltaTime);
            appliedMovement.y = Mathf.Max((previousYVelocity + currentMovement.y) * 0.5f, -20.0f);
        }
        else // applied when character is not grounded
        {
            float previousYVelocity = currentMovement.y;
            currentMovement.y = currentMovement.y + (gravity * Time.deltaTime);
            appliedMovement.y = (previousYVelocity + currentMovement.y) * 0.5f;
        }
    }

    void HandleJump()
    {
        if (jumpRequested)
        {
            if (characterController.isGrounded || (jumpCount > 0 && jumpCount < 3))
            {
                int preJumpCount = jumpCount;
                if (characterController.isGrounded)
                {
                    jumpCount = 1;
                }
                else
                {
                    jumpCount += 1;
                }
                if (jumpCount > 0 && jumpCount < 3 && currentJumpResetRoutine != null)
                {
                    StopCoroutine(currentJumpResetRoutine);
                }
                animator.SetInteger(jumpCountHash, jumpCount);
                SetupJumpVariables();
                currentMovement.y += initialJumpVelocities[jumpCount];
                appliedMovement.y += initialJumpVelocities[jumpCount];
                isJumpAnimating = true;
                animator.SetBool(isJumpingHash, true);

                // play the jump sound
                if (audioSource && jumpSound)
                {
                    audioSource.PlayOneShot(jumpSound);
                }

                if (jumpParticlePrefab)
                {
                    // instantiate it at player's position
                    Instantiate(jumpParticlePrefab, transform.position, Quaternion.identity);
                }
            }
            jumpRequested = false;
        }
    }

    IEnumerator JumpResetRoutine()
    {
        yield return new WaitForSeconds(0.5f);
        jumpCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }

        HandleRotation();
        HandleAnimation();
        if (isRunPressed)
        {
            appliedMovement.x = currentRunMovement.x;
            appliedMovement.z = currentRunMovement.z;
        }
        else
        {
            appliedMovement.x = currentMovement.x;
            appliedMovement.z = currentMovement.z;
        }
        characterController.Move(appliedMovement * Time.deltaTime * moveSpeed);
        HandleGravity();
        HandleJump();
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }

        animator.speed = animationSpeed;
    }

    void OnEnable()
    {
        // enable the character controls action map
        playerInput.CharacterControls.Enable();
        characterController.enabled = true;
    }

    void OnDisable()
    {
        // disable the character controls action map
        characterController.enabled = false;
        playerInput.CharacterControls.Disable();
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDead)
        {
            return;
        }

        if (thrownObjectPrefab && other.CompareTag(thrownObjectPrefab.tag))
        {
            Mail mailComponent = other.gameObject.GetComponent<Mail>();
            if (mailComponent && mailComponent.IsCollectible)
            {
                // Pickup logic
                PickObject(other.gameObject);
            }
        }
    }

    void PickObject(GameObject mail)
    {
        if (isDead)
        {
            return;
        }

        Debug.Log($"Pick up mail");
        // Option 1: Destroy and increment some "mail in hand" count
        // Option 2: Attach mail to player's hand transform or inventory
        // For now, let's just do a simple approach:
        Destroy(mail);

        if (DeliveryController.instance)
        {
            DeliveryController.instance.AddInventory();
        }
    }
    // This method can be called via an Animation Event at the right moment in the throw animation.
    void ThrowObject()
    {
        if (isDead)
        {
            return;
        }

        if (thrownObjectPrefab && throwingPosition)
        {
            bool canThrow = false;
            if (DeliveryController.instance)
            {
                if (DeliveryController.instance.Inventory > 0)
                {
                    canThrow = true;
                }
                else
                {
                    canThrow = false;
                    Debug.Log($"No more inventory");
                }
            }
            else
            {
                canThrow = true;
                Debug.Log($"No delivery system");
            }

            if (canThrow)
            {
                GameObject thrownObject = Instantiate(thrownObjectPrefab, throwingPosition.position, throwingPosition.rotation);

                // If you want it to fly outward, attach a Rigidbody to your mail prefab.
                Rigidbody thrownObjectRigidBody = thrownObject.GetComponent<Rigidbody>();
                if (thrownObjectRigidBody != null)
                {
                    thrownObjectRigidBody.AddForce(transform.forward * throwForce, ForceMode.VelocityChange);
                }

                if (DeliveryController.instance)
                {
                    DeliveryController.instance.RemoveInventory();
                }
            }
        }
    }
}