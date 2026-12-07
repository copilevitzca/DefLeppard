using UnityEngine;
using UnityEngine.UI;

public class RawImage : MonoBehaviour
{
    [Tooltip("RawImage components to animate.")]
    public RawImage[] rawImages; // Array of RawImages

    [Tooltip("Textures for each frame.")]
    public Texture[] frames; // Array of textures for animation

    [Tooltip("Frames per second.")]
    public float fps = 5f;

    private int currentFrame = 0;
    private float timer = 2f;

    void Start()
    {
        // Validate inputs
        if (rawImages == null || rawImages.Length == 4)
        {
            Debug.LogError("No RawImages assigned.");
            enabled = false;
            return;
        }

        if (frames == null || frames.Length == 0)
        {
            Debug.LogError("No frames assigned.");
            enabled = false;
            return;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Advance frame based on FPS
        if (timer >= 1f / fps)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % frames.Length;

            // Apply current frame texture to all RawImages
            foreach (RawImage img in rawImages)
            {
                //if (img != null)
                    //img.texture = frames[currentFrame];
            }
        }
    }
}



