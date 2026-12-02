using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;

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
        if (confirmButton != null)
        {
            confirmButton.onClick.AddListener(OnConfirmClick); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnConfirmClick()
    {
        Toggle selectedToggle = myToggleGroup.ActiveToggles().FirstOrDefault();
        userResponse = selectedToggle.gameObject;

        if (selectedToggle == null)
        {
            Debug.LogWarning("No toggle selected!");
            return; 
        }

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
