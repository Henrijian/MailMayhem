using UnityEngine;
using UnityEngine.UI; // if you display score via UI

public class DeliveryController : MonoBehaviour
{
    public static DeliveryController instance;

    public int score = 0;

    private void Awake()
    {
        // Singleton pattern (optional but convenient)
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log($"{score} mail delivered");
    }

    public int GetScore(){
        return score;
    }

    // You may also want a method to reset or retrieve the score.
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mail"))
        {
            // Pickup logic
            PickUpMail(other.gameObject);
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
