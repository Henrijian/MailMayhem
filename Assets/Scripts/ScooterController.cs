using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ScooterController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxMoveSpeed = 50.0f; // Maximum forward speed
    public float turnSpeed = 50.0f;    // Rotation speed for turning
    public float secondsToMaxMoveSpeed = 10.0f; // Time to reach max speed
    public float secondsToZeroSpeed = 5.0f;    // Time to slow to a stop

    [Header("Gravity Settings")]
    public float gravity = 9.81f;       // Gravity force
    public float groundedGravity = -0.1f; // Small downward force when grounded

    [Header("Exhaust Smoke")]
    public ParticleSystem exhaustSmoke;
    public float minEmissionRate = 5f; // Idle emission
    public float maxEmissionRate = 20f; // Full speed emission

    // Reference variables
    private PlayerInput playerInput;
    private CharacterController characterController;

    // Input and movement variables
    private Vector2 currentMovementInput;
    private float moveSpeed = 0.0f;
    private float verticalSpeed = 0.0f;

    private void Awake()
    {
        playerInput = new PlayerInput();
        characterController = GetComponent<CharacterController>();

        // Set up input callbacks
        playerInput.CharacterControls.Move.started += OnMovementInput;
        playerInput.CharacterControls.Move.canceled += OnMovementInput;
        playerInput.CharacterControls.Move.performed += OnMovementInput;
    }

    private void OnMovementInput(InputAction.CallbackContext context)
    {
        currentMovementInput = context.ReadValue<Vector2>();
    }

    private void HandleAcceleration()
    {
        if (currentMovementInput.y > 0) // Forward input (W key)
        {
            float acceleration = maxMoveSpeed / secondsToMaxMoveSpeed;
            moveSpeed += acceleration * Time.deltaTime;
        }
        else // No forward input
        {
            float deceleration = maxMoveSpeed / secondsToZeroSpeed;
            moveSpeed -= deceleration * Time.deltaTime;
        }
        moveSpeed = Mathf.Clamp(moveSpeed, 0, maxMoveSpeed);
        // Optional: Uncomment for debugging
        // Debug.Log($"Move speed = {moveSpeed}");
    }

    private void HandleRotation()
    {
        float turnInput = currentMovementInput.x; // Left/right input (A/D keys)
        transform.Rotate(0, turnInput * turnSpeed * Time.deltaTime, 0);
    }

    private void HandleGravity()
    {
        if (characterController.isGrounded)
        {
            verticalSpeed = groundedGravity; // Keep scooter grounded
        }
        else
        {
            verticalSpeed -= gravity * Time.deltaTime; // Apply gravity when airborne
        }
    }

    private void HandleExhaustSmoke()
    {
        if (exhaustSmoke)
        {
            var emission = exhaustSmoke.emission;
            float speedRatio = moveSpeed / maxMoveSpeed;
            float emissionRate = Mathf.Lerp(minEmissionRate, maxEmissionRate, speedRatio);
            emission.rateOverTime = emissionRate;
        }
    }

    private void Update()
    {
        HandleAcceleration();
        HandleRotation();
        HandleGravity();

        // Calculate and apply movement
        Vector3 horizontalMove = transform.forward * moveSpeed;
        Vector3 verticalMove = Vector3.up * verticalSpeed;
        characterController.Move((horizontalMove + verticalMove) * Time.deltaTime);

        HandleExhaustSmoke();
    }

    private void OnEnable()
    {
        playerInput.CharacterControls.Enable();
        characterController.enabled = true;
        if (exhaustSmoke)
        {
            exhaustSmoke.gameObject.SetActive(true);
        }
        Reset();
    }

    private void OnDisable()
    {
        playerInput.CharacterControls.Disable();
        characterController.enabled = false;
        if (exhaustSmoke)
        {
            exhaustSmoke.gameObject.SetActive(false);
        }
        Reset();
    }

    private void Reset()
    {
        moveSpeed = 0.0f;
        verticalSpeed = 0.0f;
        if (exhaustSmoke)
        {
            var emission = exhaustSmoke.emission;
            emission.rateOverTime = 0;
        }
    }
}