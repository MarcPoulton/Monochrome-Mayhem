using UnityEngine;

public class PlayerBoundary : MonoBehaviour
{
    public float minX, maxX; // The minimum and maximum X coordinates
    public float minY, maxY; // The minimum and maximum Y coordinates

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        // Clamp the player's position within the boundaries
        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);

        // Set up the player's position to the clamped position
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
