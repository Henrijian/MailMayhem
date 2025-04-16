using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public CanvasGroup canvasToSwitch;
    public CanvasGroup currentCanvas;

    public void Switch()
    {
        currentCanvas.alpha = 0;
        currentCanvas.interactable = false;
        currentCanvas.blocksRaycasts = false;
        canvasToSwitch.alpha = 1;
        canvasToSwitch.interactable = true;
        canvasToSwitch.blocksRaycasts = true;
    }
}