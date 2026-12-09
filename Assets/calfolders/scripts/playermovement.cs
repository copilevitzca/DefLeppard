using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class playermovement : MonoBehaviour
{
    [SerializeField]
    public float speed = 60.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    
    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            Debug.Log("Right Arrow Pressed");
            transform.Translate(new Vector3(-speed * Time.deltaTime,0,0));
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Debug.Log("Left Arrow Pressed"); 
            transform.Translate(new Vector3(speed * Time.deltaTime,0,0));
        }
        if (Input.GetKey(KeyCode.DownArrow))
        { 
            Debug.Log("Down Arrow Pressed");
            transform.Translate(new Vector3(speed * Time.deltaTime,0,1)); 
        }
        if(Input.GetKey(KeyCode.UpArrow)) 
        { 
            Debug.Log("Up Arrow Pressed");
            transform.Translate(new Vector3(speed * Time.deltaTime,0,-1)); 
        } 


    }
}
