using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class ToggleHighlights : MonoBehaviour

{
    //public void OnMouseOver();
    private bool isOver = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.GetComponent<Outline>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseEnter()
    {
        //If your mouse hovers over the GameObject with the script attached, output this message
        Debug.Log("Mouse is over GameObject.");
        
        isOver = true; 
        transform.GetComponent<Outline>().enabled = isOver;


    }


    void OnMouseExit()
    {
        //The mouse is no longer hovering over the GameObject so output this message each frame
        Debug.Log("Mouse is no longer on GameObject.");

        isOver = false; 
        transform.GetComponent<Outline>().enabled = isOver;
    }
}
