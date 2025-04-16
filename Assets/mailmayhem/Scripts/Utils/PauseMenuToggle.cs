using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PauseMenuToggle : MonoBehaviour 
{
    private CanvasGroup canvasGroup;
    public CanvasGroup defaultCanvas;
    public CanvasGroup[] canvases;

    // Start is called before the first frame update
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if(canvasGroup == null){
            Debug.LogError("CanvasGroup is null:", canvasGroup);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp (KeyCode.Escape)) {
            if (canvasGroup.interactable) {
                foreach(CanvasGroup canvas in canvases) {
                    canvas.interactable = false;
                    canvas.blocksRaycasts = false;
                    canvas.alpha = 0f;
                }
                defaultCanvas.interactable = true;
                defaultCanvas.blocksRaycasts = true;
                defaultCanvas.alpha = 1f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
                canvasGroup.alpha = 0f;
                Time.timeScale = 1f;
            } else {
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
                canvasGroup.alpha = 1f;
                Time.timeScale = 0f;
            }
        } 
    }
}