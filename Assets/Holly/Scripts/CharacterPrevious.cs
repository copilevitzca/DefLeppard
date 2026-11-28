using UnityEngine;
using UnityEngine.SceneManagement; 

public class CharacterPrevious : MonoBehaviour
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

    //Previous Character
    public void OnClick()
    {
        characters[selectedCharacter].SetActive(false);
        selectedCharacter--;

        if (selectedCharacter < 0)
        {
            selectedCharacter += characters.Length;
        }
    }
}
