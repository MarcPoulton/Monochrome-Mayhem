using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    // Define the possible states for the player.
    private enum PlayerState
    {
        Idle,
        Move,
        Climb,
        Jump
    }

    private PlayerState currentState;

    private Animator animator;
    private Rigidbody2D rb;

    [Tooltip("Minimum input magnitude required to consider the player as moving.")]
    public float movementThreshold = 0.1f;

    [Tooltip("Set this flag externally when the player is on a friction platform.")]
    public bool isOnFrictionPlatform = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        // Start with Idle
        currentState = PlayerState.Idle;
        HandleIdle();
    }

    void Update()
    {
        // If a jump is triggered externally, currentState would be set to Jump.
        // Otherwise, decide the state based on input and collision.

        // Check if on a friction platform and there is vertical input for climbing.
        if (isOnFrictionPlatform && Mathf.Abs(Input.GetAxisRaw("Vertical")) > movementThreshold)
        {
            currentState = PlayerState.Climb;
        }
        // Else if there is horizontal movement input.
        else if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > movementThreshold)
        {
            currentState = PlayerState.Move;
        }
        else
        {
            // No significant input: idle.
            currentState = PlayerState.Idle;
        }

        // Use a switch–case to call the appropriate animation method.
        switch (currentState)
        {
            case PlayerState.Idle:
                HandleIdle();
                break;
            case PlayerState.Move:
                HandleMove();
                break;
            case PlayerState.Climb:
                HandleClimb();
                break;
            case PlayerState.Jump:
                // Jump is handled via TriggerJump; do not continuously call its animation.
                break;
        }
    }

    // Call this method from your jump script when a jump occurs.
    public void TriggerJump()
    {
        currentState = PlayerState.Jump;
        HandleJump();
    }

    void HandleIdle()
    {
        // Only switch to Idle if not already playing.
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
        {
            animator.Play("Idle", 0, 0f);
        }
    }

    void HandleMove()
    {
        // Only switch to Move if not already playing.
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Move"))
        {
            animator.Play("Move", 0, 0f);
        }
    }

    void HandleClimb()
    {
        // Only switch to Climb if not already playing.
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Climb"))
        {
            animator.Play("Climb", 0, 0f);
        }
    }

    void HandleJump()
    {
        // Only switch to Climb if not already playing.
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Jump"))
        {
            animator.Play("Jump", 0, 0f);
        }
    }
}
