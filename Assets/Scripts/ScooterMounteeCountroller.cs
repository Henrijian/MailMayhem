using UnityEngine;

[RequireComponent(typeof(ScooterController))]
public class ScooterMounteeCountroller : MonoBehaviour
{
    public Transform seatPoint;

    ScooterController scooterController;
    void Awake()
    {
        // Initially set reference variables
        scooterController = GetComponent<ScooterController>();
    }

    public void Mount(Transform rider)
    {
        // Parent to scooter seat
        rider.SetParent(seatPoint);
        rider.localPosition = Vector3.zero;
        rider.localRotation = Quaternion.identity;

        // Enable scooter controller
        scooterController.enabled = true;
        GetComponent<AudioSource>().Play();
    }

    public void Unmount(Transform rider)
    {
        // Unparent player
        rider.SetParent(null);
        // Place the player back near the scooter. 
        // A simple approach might be to just move them behind the scooter:
        rider.position = transform.position + transform.right * 2f;

        // Disable scooter controller
        scooterController.enabled = false;
        GetComponent<AudioSource>().Stop();
    }
}
