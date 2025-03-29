using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(AudioSource))]
public class PlayerMotor : MonoBehaviour {

    [Header("References")]
    private NavMeshAgent navAgent;
    private PlayerController playerController;
    private Transform target;

    private AudioSource footstepAudio; // AudioSource component
    public AudioClip[] footstepSounds; // Array of footstep sounds
    public float footstepDelay = 0.5f; // Delay between footstep sounds
    private float lastFootstepTime = 0f;

    [Header("Movement Settings")]
    [SerializeField] private float turnSpeed = 360f; // degrees per second
    [SerializeField] private float smoothSpeed = 0.1f; // smoothing for positional updates
    private Vector3 velocitySmooth;
    
    [Header("Agent Settings")]
    [SerializeField] private float defaultStoppingDistance = 0.1f;
    [SerializeField] private float focusedStoppingDistanceMultiplier = 0.8f;

    // Cache main camera for performance.
    private Camera mainCamera;

    void Awake() {
        // Cache frequently used components
        navAgent = GetComponent<NavMeshAgent>();
        playerController = GetComponent<PlayerController>();
        mainCamera = Camera.main;
    }

    void Start() {
        // Configure agent for natural movement
        navAgent.acceleration = 8f;
        navAgent.angularSpeed = 360f;
        navAgent.stoppingDistance = defaultStoppingDistance;
        navAgent.updateRotation = true;

        footstepAudio = GetComponent<AudioSource>();

        // Subscribe to focus change events.
        playerController.onFocusChangedCallback += OnFocusChanged;
    }

    // Handles movement input from WASD or joystick.
    public void WASDMove(bool usingJoystick) {
        // Get input vector.
        float horizontal = usingJoystick ? Input.GetAxis("Horizontal Joystick") : Input.GetAxis("Horizontal");
        float vertical = usingJoystick ? Input.GetAxis("Vertical Joystick") : Input.GetAxis("Vertical");
        Vector3 inputVector = new Vector3(horizontal, 0, vertical);

        // Validate input to avoid unnecessary processing.
        if (inputVector.sqrMagnitude < 0.01f) {
            return;
        }

        // Convert input from camera space to world space.
        Vector3 worldDirection = mainCamera.transform.TransformDirection(inputVector);
        worldDirection.y = 0; // maintain horizontal movement

        // Calculate and set the destination.
        Vector3 destination = transform.position + worldDirection;
        MoveToPoint(destination);
    }

    // For point-and-click movement.
    public void MoveToPoint(Vector3 point) {
        navAgent.SetDestination(point);
    }

    // Handles changes when the player focuses on an interactable.
    private void OnFocusChanged(Interactable newFocus) {
        if (newFocus != null) {
            navAgent.stoppingDistance = newFocus.radius * focusedStoppingDistanceMultiplier;
            navAgent.updateRotation = false;
            target = newFocus.interactionTransform;
        } else {
            navAgent.stoppingDistance = defaultStoppingDistance;
            navAgent.updateRotation = true;
            target = null;
        }
    }

    void Update() {
        if (target != null) {
            // Continue moving towards the current target.
            MoveToPoint(target.position);
            RotateTowardsTarget(target.position);
        } else if (navAgent.velocity.sqrMagnitude > 0.1f) {
            // Rotate based on current movement direction.
            Quaternion targetRot = Quaternion.LookRotation(navAgent.velocity);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        // Smoothly update the player's position to avoid abrupt changes.
        if (navAgent.remainingDistance > navAgent.stoppingDistance) {
            Vector3 smoothPos = Vector3.SmoothDamp(transform.position, navAgent.nextPosition, ref velocitySmooth, smoothSpeed);
            transform.position = smoothPos;
        }

        if (navAgent.velocity.magnitude > 0.1f && Time.time - lastFootstepTime > footstepDelay)
        {
            PlayFootstepSound();
            lastFootstepTime = Time.time; // Reset footstep timer
        }
    }

    private void PlayFootstepSound()
    {
        if (footstepSounds.Length > 0 && footstepAudio != null)
        {
            int randomIndex = Random.Range(0, footstepSounds.Length); // Pick a random footstep sound
            footstepAudio.clip = footstepSounds[randomIndex];
            footstepAudio.Play();
        }
    }

    // Smoothly rotates the player to face a given target position.
    private void RotateTowardsTarget(Vector3 targetPosition) {
        Vector3 direction = (targetPosition - transform.position);
        direction.y = 0; // restrict to horizontal plane

        if (direction.sqrMagnitude < 0.001f)
            return; // avoid invalid rotation when the target is too close

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    // Optional: Visualize the NavMeshAgent path in the editor for debugging.
    private void OnDrawGizmosSelected() {
        if (navAgent != null && navAgent.hasPath) {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, navAgent.destination);
            foreach (Vector3 corner in navAgent.path.corners) {
                Gizmos.DrawSphere(corner, 0.2f);
            }
        }
    }
}