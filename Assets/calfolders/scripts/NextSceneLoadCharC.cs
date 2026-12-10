using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class NextSceneLoadCharC : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "sceneexitC")
        {
            SceneManager.LoadScene("CalScene2_CharC");
            //Debug.Log(SceneManager.GetActiveScene().name);
        }

    }

}
