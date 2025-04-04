using UnityEngine;
using UnityEngine.UI; // if you display score via UI

public class DeliveryController : MonoBehaviour
{
    public static DeliveryController instance;

    public int inventory = 5;
    public int delivered = 0;

    public int Inventory
    {
        get
        {
            return inventory;
        }
    }

    public int Delivered
    {
        get
        {
            return delivered;
        }
    }

    private void Awake()
    {
        // Singleton pattern (optional but convenient)
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void RemoveInventory()
    {
        if (inventory > 0)
        {
            inventory -= 1;
            Debug.Log($"Remove inventory, {inventory} remained");
        }
        else
        {
            Debug.Log($"No inventory");
        }
    }

    public void AddInventory()
    {
        inventory += 1;
        Debug.Log($"Add inventory, {inventory} remained");
    }

    public void Deliver(int amount)
    {
        delivered += amount;
        Debug.Log($"{delivered} delivered");
    }
}
