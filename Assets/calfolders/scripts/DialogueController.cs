using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class DialogueController : MonoBehaviour
{
    public TextMeshProUGUI DialogueText;
    public string[] Sentences;
    private int Index = 0;
    public float DialogueSpeed;
    private bool startDialogue = true;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        { 
            if (startDialogue)
        {
            startDialogue = false;
            //NextSentence();
        }

        else 
        {
            Debug.Log("Space Pressed Not Start");
            NextSentence();
        }
        }
    }
    
    IEnumerator WriteSentence()
    {
        foreach(char Character in Sentences[Index].ToCharArray())
        {
            DialogueText.text += Character;
            yield return new WaitForSeconds(DialogueSpeed);
        }
        Index++;
    }

    void NextSentence()
    {
        if(Index <= Sentences.Length -1)
        {
            DialogueText.text = "";
            StartCoroutine(WriteSentence());
        }
        else 
        {
            DialogueText.text = "";
            Index = 0;
            startDialogue = true;  
        }   
    }

    }

