using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class sceneloader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Translate(transform.forward * Time.deltaTime * 2f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "sceneexit")
        {
            SceneManager.LoadScene(4);
        }
    }
}
