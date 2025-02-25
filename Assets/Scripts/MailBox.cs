using UnityEngine;

public class MailBox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // If the mail has a tag "Mail" or a Mail script
        if (other.CompareTag("Mail"))
        {
            // Increase score
            DeliveryController.instance.AddScore(1);

            // Option 1: Destroy the mail
            Destroy(other.gameObject);

            // Option 2: Or disable/hide it if you want a different behavior
            // other.gameObject.SetActive(false);
        }
    }
}
