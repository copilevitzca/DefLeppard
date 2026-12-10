using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class NextSceneLoadB : MonoBehaviour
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
        if (other.tag == "sceneexitB")
        {
            SceneManager.LoadScene("CalScene2_CharABC]/CalScene2_CharB");
            //Debug.Log(SceneManager.GetActiveScene().name);
        }

    }
}
