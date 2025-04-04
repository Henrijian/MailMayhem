using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(PlayerMotor))]
public class PlayerController : MonoBehaviour {

    public delegate void OnFocusChanged(Interactable newFocus);
    public OnFocusChanged onFocusChangedCallback;

    [Header("[Controller Settings]")]
    public bool pointClickMovement = false;  // Enable point-and-click movement
    public bool usingJoystick = false;       
    public string joystickName = "";         

    [Header("[Interactable Settings]")]
    public Interactable focus;                // Current focus (item, enemy, etc.)

    [Header("[Movement Settings]")]
    public LayerMask movementMask;            // For ground raycasts
    public LayerMask interactionMask;         // For interactable raycasts

    [Header("[Turning Settings]")]
    public float turnSpeed = 180f;  // Degrees per second to turn toward target

    PlayerMotor motor;                       
    public Camera cam;                       

    // Cached components for efficiency.
    CharacterAnimator characterAnimator;
    CharacterCombat characterCombat;

    void Start ()
    {
        motor = GetComponent<PlayerMotor>();
        cam = Camera.main;
        characterAnimator = GetComponent<CharacterAnimator>();
        characterCombat = GetComponent<CharacterCombat>();
    }

    void Update()
    {
        // Prevent any input processing if the player is dead.
        if (Player.instance.playerStats.currentHealth <= 0)
            return;

        // Do not process input if the pointer is over UI.
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        // POINT-CLICK MOVEMENT MODE
        if (pointClickMovement)
        {
            usingJoystick = false;
            joystickName = null;

            // Left click to move.
            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = cam.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, movementMask))
                {
                    motor.MoveToPoint(hit.point);
                    SetFocus(null);
                }
            }

            // Right click to set focus (interactable).
            if (Input.GetMouseButtonDown(1))
            {
                Ray ray = cam.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100f, interactionMask))
                {
                    SetFocus(hit.collider.GetComponent<Interactable>());
                }
            }

            // Process focus if available.
            if (focus != null)
            {
                float distance = Vector3.Distance(focus.transform.position, transform.position);
                EnemyController enemyController = focus.GetComponent<EnemyController>();
                if (enemyController != null && distance <= enemyController.lookRadius)
                {
                    if (focus.transform.CompareTag("Enemy") &&
                        focus.GetComponent<CharacterStats>().currentHealth > 0)
                    {
                        characterCombat.Battle();
                        if (characterCombat.healthSlider)
                        {
                            characterCombat.healthSlider.gameObject.SetActive(true);
                        }
                        if (Input.GetMouseButtonDown(1))
                        {
                            focus.GetComponent<Enemy>().Interact();
                        }
                    }
                }
            }
            else
            {
                characterCombat.Normal();
                if (characterCombat.healthSlider)
                {
                    characterCombat.healthSlider.gameObject.SetActive(false);
                }
            }
        }
        // WASD/Joystick MOVEMENT MODE
        else
        {
            List<string> controllers = new List<string>(Input.GetJoystickNames());
            if (controllers.Count == 0)
                controllers.Add("");

            if (!string.IsNullOrEmpty(controllers[0]))
            {
                joystickName = controllers[0];
                usingJoystick = true;
                Debug.Log("Using Controller: " + joystickName);

                float h = Input.GetAxis("Horizontal Joystick");
                float v = Input.GetAxis("Vertical Joystick");
                if (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f)
                {
                    motor.WASDMove(true);
                }
            }
            else
            {
                joystickName = "Keyboard";
                usingJoystick = false;
                float h = Input.GetAxis("Horizontal");
                float v = Input.GetAxis("Vertical");
                if (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f)
                {
                    motor.WASDMove(false);
                }
            }
        }
    }

    private void OnTriggerStay(Collider ingameObj)
    {
        // Do not process if using point-click or if the player is dead.
        if (pointClickMovement || Player.instance.playerStats.currentHealth <= 0)
            return;

        if (ingameObj != null)
        {
            if (ingameObj.CompareTag("Item"))
            {
                Debug.Log("Press Keyboard >E< or Joystick >X< to interact with: " + ingameObj.name);
                if (Input.GetButtonDown("Interact"))
                {
                    ingameObj.GetComponent<ItemPickup>().Interact();
                }
            }

            if (ingameObj.CompareTag("Enemy") && ingameObj.GetComponent<CharacterStats>().currentHealth > 0)
            {
                characterCombat.Battle();
                if (characterCombat.healthSlider)
                {
                    characterCombat.healthSlider.gameObject.SetActive(true);
                }
                FaceTarget(ingameObj.transform);
                Debug.Log("Enemy in range " + gameObject.name);
                if (Input.GetButtonDown("Interact"))
                {
                    ingameObj.GetComponent<Enemy>().Interact();
                }
            }
        }
    }

    private void OnTriggerExit(Collider ingameObj)
    {
        if (pointClickMovement)
            return;
      
        if (ingameObj.CompareTag("Item"))
            Debug.Log("Object " + ingameObj.name + " not in range anymore");

        if (ingameObj.CompareTag("Enemy"))
        {
            characterCombat.Normal();
            if (characterCombat.healthSlider)
            {
                characterCombat.healthSlider.gameObject.SetActive(false);
            }
            if (ingameObj.GetComponent<CharacterCombat>().healthSlider)
            {
                ingameObj.GetComponent<CharacterCombat>().healthSlider.gameObject.SetActive(false);
            }
            Debug.Log("Enemy " + ingameObj.name + " not in range anymore");
        }
    }

    void SetFocus (Interactable newFocus)
    {
        if (onFocusChangedCallback != null)
            onFocusChangedCallback.Invoke(newFocus);

        if (focus != newFocus && focus != null)
        {
            focus.OnDefocused();
        }
        focus = newFocus;
        if (focus != null)
        {
            focus.OnFocused(transform);
        }
    }

    // Smoothly rotate the player to face a target transform.
    void FaceTarget(Transform targetTransform)
    {
        // Do not turn if the player is dead.
        if (Player.instance.playerStats.currentHealth <= 0)
            return;

        // Only face target if the player is moving slowly.
        float currentSpeed = characterAnimator.animator.GetFloat("Speed Percent");
        if (currentSpeed > 0.5f)
            return;

        Vector3 direction = (targetTransform.position - transform.position).normalized;
        if (direction == Vector3.zero)
            return;

        // Create a rotation that faces the target while ignoring vertical differences.
        Quaternion targetRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));

        // Use RotateTowards for constant turn speed.
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }
}