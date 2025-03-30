using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private Renderer myRenderer;
    [SerializeField] private Color newColor = Color.red;

    void Start()
    {
        // If not assigned, try to fetch it automatically
        if (!myRenderer) myRenderer = GetComponent<Renderer>();

        // Change the color (creates a unique material instance for this object)
        myRenderer.material.color = newColor;
    }
}
