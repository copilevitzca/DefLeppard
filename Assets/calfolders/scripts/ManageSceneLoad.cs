using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic; 


public class ManageSceneLoad : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    //public void OnClickButtonLoadSceneByName(string name)
    //{
       //SceneManager.LoadScene("CalScene");

    //}



// once cal scene loaded, destroy on load event manager for Holly scene 



  
}
