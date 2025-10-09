using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;        // Speed at which the player moves.
    public float climbSpeed = 3f;       // Vertical movement speed when on a friction platform
    public Rigidbody2D rb;              // Reference to the player's Rigidbody2D.

    private Vector2 movement;           // Stores the direction of movement.
    private bool isOnFrictionPlatform = false; // True when player is on a friction platform
    private KeybindManager keybindManager;


    void Start()
    {
        rb.freezeRotation = true;
        rb.GetComponent<Rigidbody2D>();
        keybindManager = Object.FindAnyObjectByType<KeybindManager>(FindObjectsInactive.Exclude);
    }

    void Update()
    {
        if (keybindManager != null)
        {
            // Use configured keys for horizontal movement:
            float horizontal = 0f;
            if (Input.GetKey(keybindManager.GetKey("MoveLeftKey")))
                horizontal = -1f;
            if (Input.GetKey(keybindManager.GetKey("MoveRightKey")))
                horizontal = 1f;
            movement.x = horizontal;

            // (Vertical input is handled in FixedUpdate if on friction platform)
        }
    }

    void FixedUpdate()
    {
        if (isOnFrictionPlatform)
        {
            float vertical = 0f;
            if (keybindManager != null)
            {
                if (Input.GetKey(keybindManager.GetKey("ClimbUpKey")))
                    vertical = 1f;
                if (Input.GetKey(keybindManager.GetKey("ClimbDownKey")))
                    vertical = -1f;
            }
            rb.linearVelocity = new Vector2(movement.x * moveSpeed, vertical * climbSpeed);
        }
        else
        {
            // Normal movement: use horizontal input; vertical velocity is determined by gravity
            rb.linearVelocity = new Vector2(movement.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    // When colliding with a friction platform, enable vertical control
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Friction Platform"))
        {
            isOnFrictionPlatform = true;
            GetComponent<PlayerAnimationController>().isOnFrictionPlatform = true;
        }
    }

    // When leaving a friction platform, revert to normal physics
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Friction Platform"))
        {
            isOnFrictionPlatform = false;
            GetComponent<PlayerAnimationController>().isOnFrictionPlatform = false;
        }
    }
}
