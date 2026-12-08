using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovetoNeuroAnim : MonoBehaviour
{
    [SerializeField]
    private Animator MovetoNeuro;

    private bool state = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClickGoNeuroBT ()
    {
        state = !state;

    }
}
