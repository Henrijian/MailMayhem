using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(AudioSource))]
public class PlayerMotor : MonoBehaviour
{
    public NavMeshAgent agent;
    public LayerMask groundLayer; // Ground detection layer for raycasting

    private Transform target;

    private AudioSource footstepAudio; // AudioSource component
    public AudioClip[] footstepSounds; // Array of footstep sounds
    public float footstepDelay = 0.5f; // Delay between footstep sounds
    private float lastFootstepTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        footstepAudio = GetComponent<AudioSource>(); // Get the AudioSource
    }

    void Update()
    {
        // If we have a focus target, move towards it
        if (target != null)
        {
            MoveToPoint(target.position);
            FaceTarget();
        }
    }

    public void WASDMove(bool usingJoystick)
    {
        Vector3 goal;

        if (!usingJoystick)
        {
            // WASD movement (Keyboard)
            goal = transform.position
                  + Camera.main.transform.right * Input.GetAxis("Horizontal")
                  + Camera.main.transform.forward * Input.GetAxis("Vertical");
        }
        else
        {
            // Joystick movement
            goal = transform.position
                 + Camera.main.transform.right * Input.GetAxis("Horizontal Joystick")
                 + Camera.main.transform.forward * Input.GetAxis("Vertical Joystick");
        }

        Vector3 groundPosition = GetGroundPosition(goal);
        if (groundPosition != Vector3.zero)
        {
            agent.SetDestination(groundPosition);
        }

        if (agent.velocity.magnitude > 0.1f && Time.time - lastFootstepTime > footstepDelay)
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

    public void MoveToPoint(Vector3 point)
    {
        // Move directly to the point, checking for ground below
        Vector3 groundPosition = GetGroundPosition(point);
        if (groundPosition != Vector3.zero)
        {
            agent.SetDestination(groundPosition);
        }
    }

    Vector3 GetGroundPosition(Vector3 targetPosition)
    {
        RaycastHit hit;
        // Perform a raycast to detect the ground under the target position
        if (Physics.Raycast(targetPosition + Vector3.up * 10f, Vector3.down, out hit, Mathf.Infinity, groundLayer))
        {
            return hit.point;  // Returns the point on the ground
        }
        return Vector3.zero; // No valid ground detected
    }

    public void OnFocusChanged(Transform newTarget)
    {
        target = newTarget;
    }

    void FaceTarget()
    {
        // Make the player face the target
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }
}