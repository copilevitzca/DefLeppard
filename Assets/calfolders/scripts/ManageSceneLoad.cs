using UnityEngine;
using UnityEngine.SceneManagement;
public class ManageSceneLoad : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClickButtonLoadSceneByName(string name)
    {
       SceneManager.LoadScene("CalScene");

    }



// once cal scene loaded, destroy on load event manager for Holly scene 



  
}
