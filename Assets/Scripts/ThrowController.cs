using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Animator))]
public class ThrowController : MonoBehaviour
{
    public GameObject thrownObjectPrefab;     // Assign in Inspector
    public Transform throwingPosition;   // Transform of the hand or throw origin
    public float throwForce = 20f;    // Adjust as needed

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
        playerInput.CharacterControls.Throw.started += OnThrow;
        playerInput.CharacterControls.Throw.canceled += OnThrow;
    }

    void OnThrow(InputAction.CallbackContext context)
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
        GameObject mail = Instantiate(thrownObjectPrefab, throwingPosition.position, throwingPosition.rotation);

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
        if (thrownObjectPrefab && other.CompareTag(thrownObjectPrefab.tag))
        {
            Mail mailComponent = other.gameObject.GetComponent<Mail>();
            if (mailComponent && mailComponent.IsCollectible)
            {
                // Pickup logic
                PickObject(other.gameObject);
            }
        }
    }

    void PickObject(GameObject mail)
    {
        Debug.Log($"Pick up mail");
        // Option 1: Destroy and increment some "mail in hand" count
        // Option 2: Attach mail to player's hand transform or inventory
        // For now, let's just do a simple approach:
        Destroy(mail);

        if (DeliveryController.instance)
        {
            DeliveryController.instance.AddInventory();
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

    // This method can be called via an Animation Event at the right moment in the throw animation.
    void ThrowObject()
    {
        if (thrownObjectPrefab && throwingPosition)
        {
            bool canThrow = false;
            if (DeliveryController.instance)
            {
                if (DeliveryController.instance.Inventory > 0)
                {
                    canThrow = true;
                }
                else
                {
                    canThrow = false;
                    Debug.Log($"No more inventory");
                }
            }
            else
            {
                canThrow = true;
                Debug.Log($"No delivery system");
            }

            if (canThrow)
            {
                GameObject thrownObject = Instantiate(thrownObjectPrefab, throwingPosition.position, throwingPosition.rotation);

                // If you want it to fly outward, attach a Rigidbody to your mail prefab.
                Rigidbody thrownObjectRigidBody = thrownObject.GetComponent<Rigidbody>();
                if (thrownObjectRigidBody != null)
                {
                    thrownObjectRigidBody.AddForce(transform.forward * throwForce, ForceMode.VelocityChange);
                }

                if (DeliveryController.instance)
                {
                    DeliveryController.instance.RemoveInventory();
                }
            }
        }
    }
}