using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using System;

public class PatientAImagingQ : MonoBehaviour
{
    public GameObject userResponse;

    public GameObject correctResponse;

    [SerializeField]
    private GameObject positiveFeedback;

    [SerializeField]
    private GameObject negativeFeedback;

    [SerializeField]
    private ToggleGroup myToggleGroup;

    public Button confirmButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Toggle selectedToggle = myToggleGroup.ActiveToggles().FirstOrDefault();
        try {
            userResponse = selectedToggle.gameObject;
        }       
        catch (NullReferenceException ex) {
            Debug.Log("Awaiting for User Response...");
        }
        
    }

    public void OnConfirmClick()
    {
        //Toggle selectedToggle = myToggleGroup.ActiveToggles().FirstOrDefault();
        //userResponse = selectedToggle.gameObject;

        if (userResponse == correctResponse)
        {
            positiveFeedback.SetActive(true);
        }

        else 
        {
            negativeFeedback.SetActive(true);
        }
    }
}
