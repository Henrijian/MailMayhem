using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ThirdPersonCameraController : MonoBehaviour
{
    [Header("References")]
    public Transform player;                     // The player/character to follow
    public CharacterController characterController; 
    public Camera cam;                           // Reference to the actual Camera component

    [Header("Position Settings")]
    public float followHeight = 2f;              // How high the camera is above the player's position
    public float positionSmooth = 5f;            // Larger = faster camera movement

    [Header("Rotation Settings")]
    public float rotationSmooth = 5f;            // Larger = faster rotation alignment

    [Header("Zoom Settings")]
    public float desiredDistance = 5f;           // Default distance from the player
    public float minDistance = 2f;               // Minimum allowed camera distance
    public float maxDistance = 10f;              // Maximum allowed camera distance
    public float zoomRate = 2f;                  // Scroll wheel zoom speed

    [Header("Manual Override Settings (Optional)")]
    public bool allowManualCamera = false;       // Toggle manual orbit
    public float manualRotationSpeed = 120f;     // Mouse X speed
    public float manualVerticalSpeed = 80f;      // Mouse Y speed
    public float minVerticalAngle = -20f;        // Clamp camera looking down
    public float maxVerticalAngle = 80f;         // Clamp camera looking up

    [Header("Collision Settings")]
    public bool useCameraCollision = true;       // Toggle collision on/off
    public float collisionOffset = 0.2f;         // Extra offset from hit surface
    public float collisionRadius = 0.5f;         // Sphere radius used for collision checks
    public LayerMask collisionLayers;            // Layers the camera can collide with

    // Internals
    private float currentDistance;               // The "actual" distance for smooth zoom
    private float xAngle;                        // Horizontal angle
    private float yAngle;                        // Vertical angle
    private Vector3 lastMovementDirection = Vector3.forward;

    // We'll create one hidden sphere collider at runtime for ComputePenetration usage
    private static Collider s_dummyCollider = null;

    private void Start()
    {
        if (!player)
        {
            Debug.LogError("ThirdPersonCameraController: Please assign a 'player' Transform.");
            enabled = false;
            return;
        }

        if (!cam) 
            cam = GetComponent<Camera>(); // Attempt to get the camera if not assigned

        // Initialize angles from the current camera rotation
        Vector3 camEuler = transform.eulerAngles;
        xAngle = camEuler.y;
        yAngle = camEuler.x;

        // Initialize the current distance to the desired distance
        currentDistance = desiredDistance;

        // Create our hidden dummy collider once (if not already created)
        EnsureDummyColliderExists();
    }

    private void LateUpdate()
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

        // 5. Smoothly move currentDistance toward desiredDistance (for a nicer zoom feel)
        currentDistance = Mathf.Lerp(currentDistance, desiredDistance, positionSmooth * Time.deltaTime);

        // 6. Construct the final rotation
        Quaternion desiredRotation = Quaternion.Euler(yAngle, xAngle, 0f);

        // 7. Calculate the ideal camera position behind the player
        Vector3 pivot = player.position + Vector3.up * followHeight;
        Vector3 idealDirection = desiredRotation * Vector3.back;
        Vector3 idealPosition = pivot + idealDirection * currentDistance;

        // 8. If enabled, perform a collision check so camera won't clip through geometry
        if (useCameraCollision)
        {
            idealPosition = ResolveCameraCollision(pivot, idealPosition);
        }

        // 9. Smoothly move the camera to that position
        transform.position = Vector3.Lerp(transform.position, idealPosition, positionSmooth * Time.deltaTime);

        // 10. Smoothly rotate the camera to face the correct direction
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
    }

    // Reads horizontal movement from a CharacterController's velocity (or fallback to player's forward).
    private Vector3 GetPlayerMovementDirection()
    {
        if (characterController)
        {
            Vector3 velocity = characterController.velocity;
            velocity.y = 0f; // ignore vertical
            return velocity;
        }
        else
        {
            // If you have a custom controller or if player.forward is always the movement direction, use that
            return player.forward;
        }
    }

    // Optional manual rotation with mouse:
    private void HandleManualCamera(ref float desiredYAngle)
    {
        // Change the mouse button index as needed
        if (Input.GetMouseButton(0)) // e.g., left mouse to rotate
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            xAngle += mouseX * manualRotationSpeed * 0.02f;
            yAngle -= mouseY * manualVerticalSpeed * 0.02f;
            yAngle = Mathf.Clamp(yAngle, minVerticalAngle, maxVerticalAngle);

            // If the user is rotating manually, override auto-rotation
            desiredYAngle = xAngle;
        }
        else
        {
            // If we aren’t manually rotating, gradually move xAngle back to the auto angle
            xAngle = Mathf.LerpAngle(xAngle, desiredYAngle, rotationSmooth * Time.deltaTime);
        }
    }

    // Zoom in/out with the mouse scroll wheel. Adjust desiredDistance within limits.
    private void HandleZoom()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scrollInput) > 0.001f)
        {
            desiredDistance -= scrollInput * zoomRate;
            desiredDistance = Mathf.Clamp(desiredDistance, minDistance, maxDistance);
        }
    }

    // 1) SphereCast from pivot to desired camera position.
    // 2) OverlapSphere + ComputePenetration to push the camera out of any side collisions.
    private Vector3 ResolveCameraCollision(Vector3 fromPos, Vector3 toPos)
    {
        Vector3 direction = (toPos - fromPos);
        float distance = direction.magnitude;
        if (distance < 0.001f) return toPos; // avoid dividing by zero

        direction.Normalize();

        // -- Step A: SphereCast to see if there's an obstacle on the direct path --
        if (Physics.SphereCast(fromPos, collisionRadius, direction, out RaycastHit hit, distance, collisionLayers))
        {
            float safeDist = hit.distance - collisionOffset;
            // Enforce a minimum distance so the camera never goes inside the player
            safeDist = Mathf.Max(safeDist, minDistance);
            toPos = fromPos + direction * safeDist;
        }

        // -- Step B: OverlapSphere at the final position. If still inside something (like a corner),
        //            use ComputePenetration to push out.
        Collider[] overlaps = Physics.OverlapSphere(toPos, collisionRadius, collisionLayers);
        foreach (Collider coll in overlaps)
        {
            // If colliding, push out
            if (Physics.ComputePenetration(
                s_dummyCollider, toPos, Quaternion.identity,
                coll, coll.transform.position, coll.transform.rotation,
                out Vector3 pushDir, out float pushDist))
            {
                toPos += pushDir * pushDist;
            }
        }

        return toPos;
    }

    /// <summary>
    /// Create (once) a hidden sphere collider used for Physics.ComputePenetration checks.
    /// </summary>
    private void EnsureDummyColliderExists()
    {
        if (s_dummyCollider == null)
        {
            // Create a hidden GameObject with a SphereCollider
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "CameraCollisionDummy";
            go.hideFlags = HideFlags.HideInHierarchy; 
            // Turn off renderer & any other components we don't need
            Destroy(go.GetComponent<MeshRenderer>());
            Destroy(go.GetComponent<MeshFilter>());

            // We'll keep the SphereCollider
            SphereCollider sphere = go.GetComponent<SphereCollider>();
            sphere.isTrigger = false;

            // Add a rigidbody so ComputePenetration works reliably
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            // Hide in the scene
            go.SetActive(false);

            s_dummyCollider = sphere;
        }
    }

    private void Update()
    {
        // Make sure our dummy collider radius matches collisionRadius every frame
        if (s_dummyCollider != null)
        {
            SphereCollider sphere = s_dummyCollider as SphereCollider;
            sphere.radius = collisionRadius;
        }
    }
}