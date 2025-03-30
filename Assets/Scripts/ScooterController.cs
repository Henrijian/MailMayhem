using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ScooterController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;       // How fast the scooter moves forward/backward
    public float turnSpeed = 50f;       // How fast the scooter rotates left/right

    [Header("Gravity Settings")]
    public float gravity = 9.81f;       // Gravity force
    public float groundedGravity = -0.1f; // A slight negative force to keep the scooter "snapped" to the ground
    
    // Declare reference variables
    PlayerInput playerInput;
    private CharacterController characterController;

    // Variables to store player input values
    Vector2 currentMovementInput;
    Vector3 currentMovement;
    bool isMovementPressed;

    private void Awake()
    {
        // Initially set reference variables
        playerInput = new PlayerInput();
        characterController = GetComponent<CharacterController>();

        // Set the player input callbacks
        playerInput.CharacterControls.Move.started += OnMovementInput;
        playerInput.CharacterControls.Move.canceled += OnMovementInput;
        playerInput.CharacterControls.Move.performed += OnMovementInput;
    }

    void OnMovementInput(InputAction.CallbackContext context)
    {
        currentMovementInput = context.ReadValue<Vector2>();
        // Calculate movement direction based on player's orientation
        currentMovement = (transform.forward * currentMovementInput.y + transform.right * currentMovementInput.x).normalized;
        isMovementPressed = currentMovementInput.x != 0 || currentMovementInput.y != 0;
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
            transform.rotation = Quaternion.Slerp(currentRotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    void HandleGravity()
    {
        if (characterController.isGrounded)
        {
            // A small negative value keeps us firmly on the ground
            currentMovement.y = groundedGravity;
        }
        else
        {
            // Apply gravity over time if in the air
            currentMovement.y -= gravity * Time.deltaTime;
        }
    }

    private void Update()
    {
        HandleRotation();
        characterController.Move(currentMovement * Time.deltaTime * moveSpeed);
        HandleGravity();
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
        playerInput.CharacterControls.Disable();
        characterController.enabled = false;
    }
}
