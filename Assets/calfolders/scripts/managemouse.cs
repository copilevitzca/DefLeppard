using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class managemouse : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Debug.Log("L Mouse Button CLick" + Input.mousePosition);
        }
       
        if (Input.GetMouseButton(1))
        {
            Debug.Log("R Mouse Button Click" + Input.mousePosition);
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("L Mouse Button has been pressed down");
        }

           if (Input.GetMouseButtonUp(0))
        {
            Debug.Log("R Mouse Button has been pressed down");
        }
    }
}
