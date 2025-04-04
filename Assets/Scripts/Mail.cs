using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mail : MonoBehaviour
{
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

    IEnumerator ResetIsCollectibleRoutine()
    {
        yield return new WaitForSeconds(collectibleAfterSeconds);
        isCollectible = true;
    }
}
