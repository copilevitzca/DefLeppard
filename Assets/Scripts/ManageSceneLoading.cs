using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic; 

public class ManageSceneLoading : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
    SceneManager.LoadScene(sceneName);
    }
}