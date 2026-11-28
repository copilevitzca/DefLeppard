using UnityEngine;
using UnityEngine.SceneManagement; 

public class CharacterNext : MonoBehaviour
{
    public GameObject[] characters;
    public int selectedCharacter = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Next Character
    public void OnClick()
    {
        characters[selectedCharacter].SetActive(false);
        selectedCharacter = (selectedCharacter + 1) % characters.Length;
        characters[selectedCharacter].SetActive(true);
    }
}
