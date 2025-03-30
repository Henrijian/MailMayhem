using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AnimationAndMovementController))]
public class ScooterMounterController : MonoBehaviour
{
    public float scooterCloseEnoughForRideDistance = 3.0f;

    // Declare reference variables
    private PlayerInput playerInput;
    private AnimationAndMovementController playerController;
    private Animator animator;

    // Variables to store optimized setter/getter parameter IDs
    private int isRidingHash;

    // Variables to store player input values
    private bool isEquipPressed;
    private bool isMounted = false;
    private ScooterMounteeCountroller scooterMounteeController = null;

    // Awake is called earlier than Start() in Unity's event life cycle
    void Awake()
    {
        // Initially set reference variables
        playerInput = new PlayerInput();
        playerController = GetComponent<AnimationAndMovementController>();
        animator = GetComponent<Animator>();

        // Set the parameter hash references
        isRidingHash = Animator.StringToHash("isRiding");

        // Set the player input callbacks
        playerInput.CharacterControls.Equip.started += onEquip;
        playerInput.CharacterControls.Equip.canceled += onEquip;
    }

    void onEquip(InputAction.CallbackContext context)
    {
        isEquipPressed = context.ReadValueAsButton();
    }

    // Update is called once per frame
    void Update()
    {
        if (isEquipPressed)
        {
            isEquipPressed = false;
            if (!isMounted)
            {
                // Attempt to mount
                MountScooter();
            }
            else
            {
                // Attempt to unmount
                UnmountScooter();
            }
        }
    }

    private void MountScooter()
    {
        if (!scooterMounteeController)
        {
            return;
        }

        // Check if the player is near the scooter
        float scooterDistance = float.MaxValue;

        scooterDistance = Vector3.Distance(transform.position, scooterMounteeController.transform.position);

        if (scooterDistance <= scooterCloseEnoughForRideDistance)
        {
            // Disable player movement
            playerController.enabled = false;

            scooterMounteeController.Mount(transform);

            // Mark as mounted
            isMounted = true;

            // Start riding animation
            animator.SetBool(isRidingHash, true);
        }
    }

    private void UnmountScooter()
    {
        if (!scooterMounteeController)
        {
            return;
        }

        // Stop riding animation
        animator.SetBool(isRidingHash, false);

        // Mark as unmounted
        isMounted = false;

        scooterMounteeController.Unmount(transform);

        // Re-enable player movement
        playerController.enabled = true;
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

    void OnTriggerEnter(Collider other)
    {
        GameObject collidedGameObject = other.transform.gameObject;
        if (collidedGameObject.GetComponent<ScooterMounteeCountroller>() != null)
        {
            scooterMounteeController = collidedGameObject.GetComponent<ScooterMounteeCountroller>();
        }
    }

    void OnTriggerExit(Collider other)
    {
        GameObject collidedGameObject = other.transform.gameObject;
        if (collidedGameObject.GetComponent<ScooterController>() != null)
        {
            scooterMounteeController = null;
        }
    }
}
