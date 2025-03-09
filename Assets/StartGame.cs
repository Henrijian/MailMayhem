using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;



public class StartGame : MonoBehaviour
{

    public string sceneName;
    // Update is called once per frame
    public void Load()
    {

        SceneManager.LoadScene(sceneName);
        Time.timeScale = 1f;


    }
}
