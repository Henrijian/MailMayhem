using UnityEngine;

/* Camera controller that always stays behind the player,
 * supports smooth zoom, and prevents the camera from going through obstacles.
 * Updated to position the camera closer to the player.
 */
public class CameraController : MonoBehaviour {

    public Transform target;                   // The player's transform
    public float smoothSpeed = 2f;               // Smoothing speed for camera movement

    // Zoom parameters
    public float currentZoom = 1f;               // Current zoom multiplier
    public float maxZoom = 3f;                   // Maximum zoom level
    public float minZoom = 0.3f;                 // Minimum zoom level
    public float zoomSensitivity = 0.7f;         // Zoom sensitivity

    // Camera positioning parameters (relative to the player)
    public float distance = 5f;                  // Reduced horizontal distance behind the player
    public float height = 2f;                    // Reduced vertical offset above the player
    public float sideOffset = 0f;                // Optional lateral offset

    // Collision avoidance parameter
    public float collisionOffset = 0.5f;         // How far from an obstacle the camera should stay

    private float zoomSmoothV;                   // Velocity reference for SmoothDamp (zoom)
    private float targetZoom;                    // The desired zoom level

    void Start() {
        targetZoom = currentZoom;
    }

    void Update() {
        // Use the PlayerController to determine which input axis to use for zooming.
        PlayerController pController = target.GetComponent<PlayerController>();
        float scroll = pController.usingJoystick
            ? Input.GetAxisRaw("Mouse ScrollWheel Joystick") * zoomSensitivity
            : Input.GetAxisRaw("Mouse ScrollWheel") * zoomSensitivity;

        if (Mathf.Abs(scroll) > 0.01f) {
            targetZoom = Mathf.Clamp(targetZoom - scroll, minZoom, maxZoom);
        }
        currentZoom = Mathf.SmoothDamp(currentZoom, targetZoom, ref zoomSmoothV, 0.15f);
    }

    void LateUpdate() {
        // Calculate the desired camera position so that it stays behind the player.
        // We use the player's forward vector to always position the camera behind them.
        Vector3 desiredPosition = target.position 
            - target.forward * (distance * currentZoom) 
            + Vector3.up * (height * currentZoom)
            + target.right * sideOffset;

        // Collision avoidance: Raycast from the player's position to the desired camera position.
        Vector3 direction = desiredPosition - target.position;
        float desiredDistance = direction.magnitude;
        direction.Normalize();

        RaycastHit hit;
        if (Physics.Raycast(target.position, direction, out hit, desiredDistance)) {
            // If an obstacle is hit, adjust the desired position to avoid clipping.
            desiredPosition = hit.point - direction * collisionOffset;
        }

        // Smoothly move the camera to the calculated desired position.
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        // Make sure the camera always looks at the player.
        transform.LookAt(target.position);
    }
}