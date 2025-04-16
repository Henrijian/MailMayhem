using UnityEngine;

public class CollectItems : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip successAudioClip;
    public AudioClip failedAudioClip;

    private void OnTriggerEnter(Collider other)
    {
        // 1. Only trigger if the colliding object is tagged "Player"
        if (!other.CompareTag("Player"))
        {
            // Optional: play failed audio if you want, e.g.:
            /*
            if (failedAudioClip != null)
                AudioSource.PlayClipAtPoint(failedAudioClip, transform.position);
            */
            return;
        }

        // 2. Retrieve or create an AudioSource on the Player to play success sound
        AudioSource audioSource = other.GetComponent<AudioSource>();
        if (!audioSource)
            audioSource = other.gameObject.AddComponent<AudioSource>();
            
        // 3. Play the success sound
        if (successAudioClip != null)
            audioSource.PlayOneShot(successAudioClip);

        // 4. Increase the Player’s health by 20
        //    (Assumes the Player object or its child has a PlayerStats component)
        PlayerStats playerStats = other.GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.Heal(20);
            playerStats.HealHunger(12);
            Debug.Log("Player healed by 20 HP and hunger restored!");
        }
        else
        {
            Debug.LogWarning("No PlayerStats found on the Player!");
        }

        // 5. Destroy this pickup object so it can’t be collected again
        Destroy(gameObject);
    }
}