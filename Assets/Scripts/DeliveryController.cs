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
}
