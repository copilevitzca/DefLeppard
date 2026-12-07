using UnityEngine;
using UnityEngine.UI;

public class CharacterButtons : MonoBehaviour
{

    public GameObject[] characters;
    public Button nextButton;
    public Button previousButton;

    private int currentIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (characters == null || characters.Length == 0)
        {

        }

        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetActive(i == 0);
        }

        if (nextButton != null)
        nextButton.onClick.AddListener(ShowNext);

        if (previousButton != null)
        previousButton.onClick.AddListener(ShowPrevious);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowNext()
    {
        characters[currentIndex].SetActive(false);

        currentIndex = (currentIndex + 1) % characters.Length;
        characters[currentIndex].SetActive(true); 
    }

    public void ShowPrevious()
    {
        characters[currentIndex].SetActive(false);

        currentIndex = (currentIndex - 1 + characters.Length) % characters.Length;
        characters[currentIndex].SetActive(true); 
    }

    private void ShowCurrent()
    {
        for (int i = 0; i < characters.Length; i ++)
        {
            characters[i].SetActive(i == currentIndex);
        }
    }
}
