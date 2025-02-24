using UnityEngine;

public class ThrowController : MonoBehaviour
{
    public Animator animator;         // Assign in Inspector
    public GameObject mailPrefab;     // Assign in Inspector
    public Transform handTransform;   // Transform of the hand or throw origin
    public Transform playerTransform;   // Transform of the player
    public float throwForce = 10f;    // Adjust as needed

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)) // for example
        {
            animator.SetTrigger("Throw");
        }
    }

    // This method can be called via an Animation Event at the right moment in the throw animation.
    public void SpawnMail()
    {
        GameObject mail = Instantiate(mailPrefab, handTransform.position, handTransform.rotation);
        Debug.Log($"Position: {handTransform.position}");

        // If you want it to fly outward, attach a Rigidbody to your mail prefab.
        Rigidbody rb = mail.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(playerTransform.right * throwForce, ForceMode.VelocityChange);
        }
    }
}