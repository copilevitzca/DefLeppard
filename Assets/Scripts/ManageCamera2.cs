using UnityEngine;

public class ManageCamera2 : MonoBehaviour

{
    [Header("Target Settings")]
    public Transform target; // The object to follow

    [Header("Movement Settings")]
    public float moveSpeed = 5f; // Movement speed in units per second
    public float followDistance = 5f; // Distance behind the target
    public float heightOffset = 2f; // Height above the target

    [Header("Input Settings")]
    public bool useArrowKeys = true; // Toggle between arrow keys and WASD

    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("CameraFollowAndMove: No target assigned.");
            return;
        }

        // Follow target position
        Vector3 followPos = target.position - target.forward * followDistance + Vector3.up * heightOffset;
        transform.position = followPos;

        // Always look at the target
        transform.LookAt(target);

        // Handle manual movement
        HandleMovement();
    }

    private void HandleMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (useArrowKeys)
        {
            // Arrow keys
            horizontal = Input.GetAxisRaw("Horizontal"); // Left/Right arrows
            vertical = Input.GetAxisRaw("Vertical");     // Up/Down arrows
        }
        else
        {
            // WASD keys
            if (Input.GetKey(KeyCode.A)) horizontal = -1;
            if (Input.GetKey(KeyCode.D)) horizontal = 1;
            if (Input.GetKey(KeyCode.W)) vertical = 1;
            if (Input.GetKey(KeyCode.S)) vertical = -1;
        }

        // Move camera in world space
        Vector3 moveDir = new Vector3(horizontal, 0f, vertical).normalized;
        transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.World);
    }
}
