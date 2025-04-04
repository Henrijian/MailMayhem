using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(CharacterInputController))]
public class CharacterMovementController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody rigidBody;
    private CharacterInputController characterInputController;

    [Header("Movement Settings")]
    [SerializeField] public float animationSpeed = 1f;
    [SerializeField] public float rootMovementSpeed = 1f;
    [SerializeField] public float rootTurnSpeed = 1f;

    float inputForward = 0f;
    float inputTurn = 0f;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
            Debug.Log("Animator could not be found");

        rigidBody = GetComponent<Rigidbody>();
        if (rigidBody == null)
            Debug.Log("Rigid body could not be found");

        characterInputController = GetComponent<CharacterInputController>();
        if (characterInputController == null)
            Debug.Log("Character input controller could not be found");
    }

    private void Update()
    {
        if (characterInputController.enabled)
        {
            inputForward = characterInputController.Forward;
            inputTurn = characterInputController.Turn;
        }
    }

    void FixedUpdate()
    {
        animator.SetFloat("velX", inputTurn);
        animator.SetFloat("velY", inputForward);

        animator.speed = animationSpeed;
    }

    void OnAnimatorMove()
    {
        Vector3 newRootPosition = animator.rootPosition;
        Quaternion newRootRotation = animator.rootRotation;

        // Here, you could scale the difference in position and rotation to make the character go faster or slower
        // newRootPosition += (newRootPosition - this.transform.position) * rootMovementSpeed;
        newRootPosition = Vector3.LerpUnclamped(this.transform.position, newRootPosition, rootMovementSpeed);
        newRootRotation = Quaternion.LerpUnclamped(this.transform.rotation, newRootRotation, rootTurnSpeed);

        rigidBody.MovePosition(newRootPosition);
        rigidBody.MoveRotation(newRootRotation);
    }
}
