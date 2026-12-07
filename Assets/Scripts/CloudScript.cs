using UnityEngine;
using System.Collections;

public class CloudScript : MonoBehaviour
{
    [Header("UI Element to Move")]
    public RawImage rawImage;

    [Header("Movement Settings")]
    public Vector2 startPosition = new Vector2(-200f, 0f); // Starting anchored position
    public Vector2 endPosition = new Vector2(200f, 0f);    // Ending anchored position
    public float speed = 100f; // Pixels per second

    private RectTransform rectTransform;
    private Vector2 targetPosition;

    void Start()
    {
        // Validate RawImage reference
        if (rawImage == null)
        {
            Debug.LogError("RawImage reference is missing. Please assign it in the Inspector.");
            enabled = false;
            return;
        }

        // Cache RectTransform
       // rectTransform = rawImage.rectTransform;

        // Set initial position
        rectTransform.anchoredPosition = startPosition;
        targetPosition = endPosition;
    }

    void Update()
    {
        // Move towards target position
        rectTransform.anchoredPosition = Vector2.MoveTowards(
            rectTransform.anchoredPosition,
            targetPosition,
            speed * Time.deltaTime
        );

        // Reverse direction when target reached
        if (Vector2.Distance(rectTransform.anchoredPosition, targetPosition) < 0.1f)
        {
            targetPosition = (targetPosition == endPosition) ? startPosition : endPosition;
        }
    }
}
