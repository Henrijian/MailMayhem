using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Animator))]
public class ThrowController : MonoBehaviour
{
    public GameObject mailPrefab;     // Assign in Inspector
    public Transform handTransform;   // Transform of the hand or throw origin
    public float throwForce = 10f;    // Adjust as needed

    // Declare reference variables
    PlayerInput playerInput;
    Animator animator;

    // Variables to store optimized setter/getter parameter IDs
    int throwHash;

    // Variables to store player input values
    bool isThrowPressed;

    void Awake()
    {
        // Initially set reference variables
        playerInput = new PlayerInput();
        animator = GetComponent<Animator>();

        // Set the parameter hash references
        throwHash = Animator.StringToHash("throw");

        // Set the player input callbacks
        playerInput.CharacterControls.Throw.started += onThrow;
        playerInput.CharacterControls.Throw.canceled += onThrow;
    }

    void onThrow(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isThrowPressed = true;
        }
    }

    private void Update()
    {
        if (isThrowPressed)
        {
            animator.SetTrigger(throwHash);
            isThrowPressed = false;
        }
    }

    // This method can be called via an Animation Event at the right moment in the throw animation.
    public void SpawnMail()
    {
        GameObject mail = Instantiate(mailPrefab, handTransform.position, handTransform.rotation);

        // If you want it to fly outward, attach a Rigidbody to your mail prefab.
        Rigidbody mailRigidBody = mail.GetComponent<Rigidbody>();
        if (mailRigidBody != null)
        {
            mailRigidBody.AddForce(transform.forward * throwForce, ForceMode.VelocityChange);
        }
    }

    void OnEnable()
    {
        // enable the character controls action map
        playerInput.CharacterControls.Enable();
    }

    void OnDisable()
    {
        // disable the character controls action map
        playerInput.CharacterControls.Disable();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mail"))
        {
            Mail mailComponent = other.gameObject.GetComponent<Mail>();
            if (mailComponent.IsCollectible)
            {
                // Pickup logic
                PickUpMail(other.gameObject);
            }
        }
    }

    private void PickUpMail(GameObject mail)
    {
        Debug.Log($"Pick up mail");
        // Option 1: Destroy and increment some "mail in hand" count
        // Option 2: Attach mail to player's hand transform or inventory
        // For now, let's just do a simple approach:
        Destroy(mail);
        // Now the player can throw again if you track an "ammo" system, etc.
    }
}