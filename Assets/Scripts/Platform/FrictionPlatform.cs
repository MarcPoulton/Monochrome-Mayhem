using UnityEngine;

public class FrictionPlatform : MonoBehaviour
{
    private PhysicsMaterial2D originalMaterial; // Store player's original material
    public PhysicsMaterial2D frictionMaterial; // Assign in inspector (high friction)

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.collider.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                // Store original material and apply friction material
                originalMaterial = collision.collider.sharedMaterial;
                collision.collider.sharedMaterial = frictionMaterial;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            collision.collider.sharedMaterial = originalMaterial; // Restore original material
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        
    }
}
