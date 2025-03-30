using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mail : MonoBehaviour
{
    public float rotationSpeed = 50f;
    public float collectibleAfterSeconds = 0.5f;
    private bool isCollectible = false;

    public bool IsCollectible
    {
        get
        {
            return isCollectible;
        }
    }

    private void Awake()
    {
        StartCoroutine(ResetIsCollectibleRoutine());
    }

    void Update()
    {
        // Rotate around the Y-axis, but you can choose any axes you like
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }

    IEnumerator ResetIsCollectibleRoutine()
    {
        yield return new WaitForSeconds(collectibleAfterSeconds);
        isCollectible = true;
    }
}
