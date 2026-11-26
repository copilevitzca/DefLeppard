using UnityEngine;

public class HighlightonHover : MonoBehaviour
{
    private Color originalColor;
    private Renderer rend;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rend = GetComponent<Renderer>();
        //originalColor + rend.material.color;
        
    }

    void OnMouseEnter()
    {
        rend.material.color = Color.yellow;
    }

    void OnMouseExit()
    {
        rend.material.color = originalColor;
    }
   
}

