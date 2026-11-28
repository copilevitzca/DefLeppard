using UnityEngine;
using UnityEngine.SceneManagement; 

public class CharacterSelection : MonoBehaviour
{
    public GameObject[] characters;
    public int selectedCharacter = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         characters[selectedCharacter].SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
