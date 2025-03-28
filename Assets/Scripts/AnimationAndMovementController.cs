using UnityEngine;
using UnityEngine.InputSystem;

public class AnimationAndMovementController : MonoBehaviour
{
  [Header("Movement Settings")]
  public float moveSpeed = 5.0f;
  public float rotationSpeed = 5.0f;
  public float animationSpeed = 1.0f;
  public float runMultiplier = 3.0f;

  // declare reference variables
  PlayerInput playerInput;
  CharacterController characterController;
  Animator animator;

  // variables to store optimized setter/getter parameters IDs
  int isWalkingHash;
  int isRunningHash;

  // variables to store player input values
  Vector2 currentMovementInput;
  Vector3 currentMovement;
  Vector3 currentRunMovement;
  bool isMovementPressed;
  bool isRunPressed;

  // Awake is called earlier than Start() in Unity's event life cycle
  void Awake()
  {
    playerInput = new PlayerInput();
    characterController = GetComponent<CharacterController>();
    animator = GetComponent<Animator>();

    isWalkingHash = Animator.StringToHash("isWalking");
    isRunningHash = Animator.StringToHash("isRunning");

    playerInput.CharacterControls.Move.started += onMovementInput;
    playerInput.CharacterControls.Move.canceled += onMovementInput;
    playerInput.CharacterControls.Move.performed += onMovementInput;
    playerInput.CharacterControls.Run.started += onRun;
    playerInput.CharacterControls.Run.canceled += onRun;
    playerInput.CharacterControls.Run.performed += onRun;
  }

  void onMovementInput(InputAction.CallbackContext context)
  {
    currentMovementInput = context.ReadValue<Vector2>();
    // Calculate movement direction based on player's orientation
    currentMovement = (transform.forward * currentMovementInput.y + transform.right * currentMovementInput.x).normalized;
    currentRunMovement = currentMovement * runMultiplier;
    isMovementPressed = currentMovementInput.x != 0 || currentMovementInput.y != 0;
  }

  void onRun(InputAction.CallbackContext context)
  {
    isRunPressed = context.ReadValueAsButton();
  }
  void handleRotation()
  {
    Vector3 positionToLookAt;
    // the change in position our character should point to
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

  void handleAnimation()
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
  }

  void handleGravity()
  {
    if (characterController.isGrounded)
    {
      float groundedGravity = -0.5f;
      currentMovement.y += groundedGravity;
      currentRunMovement.y += groundedGravity;
    }
    else
    {
      float groundedGravity = -9.8f;
      currentMovement.y += groundedGravity;
      currentRunMovement.y += groundedGravity;
    }
  }

  // Update is called once per frame
  void Update()
  {
    handleRotation();
    handleAnimation();
    handleGravity();
    if (isRunPressed)
    {
      characterController.Move(currentRunMovement * Time.deltaTime * moveSpeed);
    }
    else
    {
      characterController.Move(currentMovement * Time.deltaTime * moveSpeed);
    }
  }

  void FixedUpdate()
  {
    animator.speed = animationSpeed;
  }

  void OnEnable()
  {
    // enable the character controls action map
    playerInput.CharacterControls.Enable();
  }

  void Osable()
  {
    // disable the character controls action map
    playerInput.CharacterControls.Disable();
  }
}