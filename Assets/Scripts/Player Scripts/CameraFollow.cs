using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Reference to players transform
    public float smoothSpeed = 0.125f; // Controls the smoothness of the camera movement
    public Vector3 offset; // Offset to maintain distance between the player and camera

    public Vector2 minBounds; // Minimum boundary for camera movement
    public Vector2 maxBounds; // Maximun boundary for camera movement

    private Camera cam;

    void Start()
    {
        if ( player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        // Get the camera component
        cam = Camera.main;
    }

    void LateUpdate()
    {
        // Calculate the desired position for the camera
        Vector3 desiredPosition = player.position + offset;

        // Clamp the desired position within the specified boundaries
        float clampedX = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
        float clampedY = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);

        
        // Apply clamping to keep the camera within bounds
        Vector3 clampedPosition = new Vector3(clampedX, clampedY, desiredPosition.z);

        // Smoothly move the camera towards the clamped position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, clampedPosition, smoothSpeed);

        // Update the camera position
        transform.position = smoothedPosition;
    }
}
