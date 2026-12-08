using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

//cal code
public class DialogueController : MonoBehaviour
{
    public TextMeshProUGUI DialogueText;
    public string[] Sentences;
    private int Index =0;
    public float DialogueSpeed;
    private bool startDialogue = true;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            NextSentence();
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
        Debug.Log("Next Sentence");
        if(Index <= Sentences.Length -1)
        {
            DialogueText.text = "";
            StartCoroutine(WriteSentence());
        }   
    }

    }

