using UnityEngine;

// A simple "Zelda-like" camera that automatically positions and orients itself
// behind the player's movement direction, with optional manual override and zoom.
// Attach this script to your Camera GameObject.
public class ThirdPersonCameraController: MonoBehaviour
{
    [Header("References")]
    public Transform player;                    // The player or character to follow
    public CharacterController characterController; // Or your custom controller to get movement direction

    [Header("Position Settings")]
    public float followHeight = 2f;            // How high the camera is above the player
    public float positionSmooth = 5f;          // Larger = faster movement

    [Header("Rotation Settings")]
    public float rotationSmooth = 5f;          // Larger = faster rotation alignment

    [Header("Zoom Settings")]
    public float desiredDistance = 5f;         // Default distance from the player
    public float minDistance = 2f;            // Minimum zoom distance
    public float maxDistance = 10f;           // Maximum zoom distance
    public float zoomRate = 2f;               // Scroll wheel zoom speed

    [Header("Manual Override Settings (Optional)")]
    public bool allowManualCamera = false;     // Toggle manual orbit
    public float manualRotationSpeed = 120f;   // Mouse X speed
    public float manualVerticalSpeed = 80f;
    public float minVerticalAngle = -20f;      // Clamp camera looking down
    public float maxVerticalAngle = 80f;       // Clamp camera looking up

    // Internals
    private float currentDistance;             // The "actual" distance for smooth zoom
    private float xAngle;                      // Horizontal angle
    private float yAngle;                      // Vertical angle
    private Vector3 lastMovementDirection = Vector3.forward;

    void Start()
    {
        if (!player)
        {
            Debug.LogError("ZeldaLikeCamera: Please assign a 'player' Transform.");
            enabled = false;
            return;
        }

        // Initialize angles from the current camera rotation
        Vector3 camEuler = transform.eulerAngles;
        xAngle = camEuler.y;
        yAngle = camEuler.x;

        // Initialize the current distance to the desired distance
        currentDistance = desiredDistance;
    }

    void LateUpdate()
    {
        if (!player) return;

        // 1. Figure out the player's movement direction on the horizontal plane
        Vector3 movementDirection = GetPlayerMovementDirection();
        if (movementDirection.sqrMagnitude > 0.001f)
        {
            lastMovementDirection = movementDirection.normalized;
        }

        // 2. Compute the *auto* desired horizontal angle from the movement direction
        float desiredYAngle = Mathf.Atan2(lastMovementDirection.x, lastMovementDirection.z) * Mathf.Rad2Deg;

        // 3. Handle optional manual camera override (mouse)
        if (allowManualCamera)
        {
            HandleManualCamera(ref desiredYAngle);
        }
        else
        {
            // If manual camera is not allowed, smoothly blend xAngle to auto direction
            xAngle = Mathf.LerpAngle(xAngle, desiredYAngle, rotationSmooth * Time.deltaTime);
        }

        // 4. Handle zoom (mouse scroll wheel)
        HandleZoom();

        // 5. Smoothly move currentDistance towards desiredDistance (for a nicer zoom feel)
        currentDistance = Mathf.Lerp(currentDistance, desiredDistance, positionSmooth * Time.deltaTime);

        // 6. Construct the final rotation
        Quaternion desiredRotation = Quaternion.Euler(yAngle, xAngle, 0f);

        // 7. Calculate the ideal camera position behind the player
        Vector3 targetPos = player.position
            - (desiredRotation * Vector3.forward * currentDistance)
            + (Vector3.up * followHeight);

        // 8. Smoothly move the camera to that position
        transform.position = Vector3.Lerp(transform.position, targetPos, positionSmooth * Time.deltaTime);

        // 9. Smoothly rotate the camera to face the correct direction
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
    }

    // Reads horizontal movement from a CharacterController's velocity (or fallback to player's forward).
    private Vector3 GetPlayerMovementDirection()
    {
        if (characterController)
        {
            // For a CharacterController, we can check velocity
            Vector3 velocity = characterController.velocity;
            velocity.y = 0f; // ignore vertical
            return velocity;
        }
        else
        {
            // If you have a custom system, or if your player.forward is always the movement direction, use that
            return player.forward;
        }
    }

    // Optional manual rotation with mouse: 
    // Hold Right Mouse Button to rotate horizontally/vertically.
    private void HandleManualCamera(ref float desiredYAngle)
    {
        if (Input.GetMouseButton(0)) // right mouse button
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            // Update angles
            xAngle += mouseX * manualRotationSpeed * 0.02f;
            yAngle -= mouseY * manualVerticalSpeed * 0.02f;
            yAngle = Mathf.Clamp(yAngle, minVerticalAngle, maxVerticalAngle);

            // If the user is rotating manually, the auto-rotation is overridden by xAngle
            desiredYAngle = xAngle;
        }
        else
        {
            // If we aren't manually rotating, 
            // gradually move xAngle back to the auto angle (desiredYAngle)
            xAngle = Mathf.LerpAngle(xAngle, desiredYAngle, rotationSmooth * Time.deltaTime);
        }
    }

    // Zoom in/out with the mouse scroll wheel. Adjusts desiredDistance within limits.
    private void HandleZoom()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scrollInput) > 0.001f)
        {
            desiredDistance -= scrollInput * zoomRate;
            desiredDistance = Mathf.Clamp(desiredDistance, minDistance, maxDistance);
        }
    }
}