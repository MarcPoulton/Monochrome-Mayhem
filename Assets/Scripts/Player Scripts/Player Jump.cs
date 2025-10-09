using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    public float jumpForce = 5f;
    public LayerMask groundLayer; // Define a ground layer to detect ground
    public float groundCheckDistance = 0.1f; // Unused after switching to contact-based checks

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool jumpRequest;
    private KeybindManager keybindManager;
    private Collider2D playerCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        keybindManager = Object.FindAnyObjectByType<KeybindManager>(FindObjectsInactive.Exclude);

        // Cache the main player collider for contact-based ground detection
        playerCollider = GetComponent<Collider2D>();
        if (playerCollider == null)
        {
            // Fallback: search in children
            playerCollider = GetComponentInChildren<Collider2D>();
        }
    }

    void Update()
    {
        // Check if the player presses the jump key and is grounded
        if (keybindManager != null && Input.GetKeyDown(keybindManager.GetKey("JumpKey")) && isGrounded)
        {
            jumpRequest = true;
        }
    }

    void FixedUpdate()
    {
        // Handle the jump in FixedUpdate for consistent physics
        if (jumpRequest)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            GetComponent<PlayerAnimationController>().TriggerJump();
            jumpRequest = false;
        }

        // Contact-based ground detection respects Physics2D.IgnoreCollision
        isGrounded = IsGrounded();
    }

    // Contact-based ground detection
    private bool IsGrounded()
    {
        if (playerCollider == null) return false;
        return playerCollider.IsTouchingLayers(groundLayer);
    }
}
