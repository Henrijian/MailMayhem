using UnityEngine;

public class MailBox : MonoBehaviour
{
    public GameObject hitEffectPrefab;  // Assign your particle prefab in Inspector

    private void OnTriggerEnter(Collider other)
    {
        // If the mail has a tag "Mail" or a Mail script
        if (other.CompareTag("Mail"))
        {
            DestinationController destinationController = DestinationController.instance;
            if (destinationController == null)
            {
                Debug.LogError("destinationController is null:", destinationController);
                return;
            }

            if (destinationController.getCurrentMailbox() == this.gameObject)
            {
                // Increase score
                DeliveryController.instance.Deliver(1);
                AudioSource audioSource = GetComponent<AudioSource>();
                audioSource.Play(0);


                // Instantiate the effect
                SpawnHitEffect(other.transform.position);

                // Option 1: Destroy the mail
                Destroy(other.gameObject);

                // Option 2: Or disable/hide it if you want a different behavior
                // other.gameObject.SetActive(false);
            }

        }
    }

    private void SpawnHitEffect(Vector3 spawnPosition)
    {
        if (hitEffectPrefab != null)
        {
            // Instantiate the effect at the mail’s position or near the mailbox
            GameObject effect = Instantiate(hitEffectPrefab, spawnPosition, Quaternion.identity);

            // Optionally destroy after a short time if the particle system doesn't self-destruct
            Destroy(effect, 2f);
        }
    }
}
