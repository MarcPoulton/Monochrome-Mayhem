using UnityEngine;

public class ColliderEnable : MonoBehaviour
{
    public Collider2D platformCollider;
    public Renderer platformRenderer;
    public LayerMask enemyMask;               // Layer(s) used by enemies
    public float enemyDetectRadius = 0.75f;   // Radius around platform center to detect enemies

    private Collider2D[] playerColliders;     // Cached player colliders for selective ignore

    void Start()
    {
        // Cache player colliders (supports multiple colliders on the player rig)
        var playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            playerColliders = playerGO.GetComponentsInChildren<Collider2D>(includeInactive: false);
        }

        // Auto-assign references if not set in Inspector
        if (platformCollider == null)
            platformCollider = GetComponent<Collider2D>();
        if (platformRenderer == null)
            platformRenderer = GetComponent<Renderer>();
    }
    void Update()
    {
        // Get the current platform color
        Color currentColour = platformRenderer.material.color;

        // Check if the platform is black or white
        bool isPlatformBlack = IsColourBlack(currentColour);
        bool isPlatformWhite = IsColourWhite(currentColour);

        // Determine if the collider should be enabled
        bool isColliderActiveForPlayer = (isPlatformBlack && ColourAllowedManager.Instance.IsBlackAllowed)
                                        || (isPlatformWhite && !ColourAllowedManager.Instance.IsBlackAllowed);

        // Use collider bounds if enabled; otherwise fall back to renderer bounds
        Bounds b;
        if (platformCollider != null && platformCollider.enabled)
        {
            b = platformCollider.bounds;
        }
        else if (platformRenderer != null)
        {
            b = platformRenderer.bounds;
        }
        else
        {
            b = new Bounds(transform.position, Vector3.one);
        }
        Vector2 center = b.center;
        Vector2 size = new Vector2(b.size.x + enemyDetectRadius, b.size.y + enemyDetectRadius);
        var enemyCols = Physics2D.OverlapBoxAll(center, size, 0f, enemyMask);

        if (isColliderActiveForPlayer)
        {
            // Platform is for player: keep collider enabled, but make enemies pass through
            if (platformCollider != null) platformCollider.enabled = true;
            foreach (var e in enemyCols)
            {
                if (e == null) continue;
                if (platformCollider != null) Physics2D.IgnoreCollision(e, platformCollider, true);
            }

            // Ensure player collides normally when platform is for the player
            if (playerColliders != null)
            {
                foreach (var pc in playerColliders)
                {
                    if (pc == null) continue;
                    if (platformCollider != null) Physics2D.IgnoreCollision(pc, platformCollider, false);
                }
            }
        }
        else
        {
            // Platform is opposite of player: keep collider enabled so enemies can always stand
            if (platformCollider != null) platformCollider.enabled = true;
            // Allow collision for any nearby enemies (remove ignores)
            foreach (var e in enemyCols)
            {
                if (e == null) continue;
                if (platformCollider != null) Physics2D.IgnoreCollision(e, platformCollider, false);
            }

            // Make the player pass through when platform is not for the player
            if (playerColliders != null)
            {
                foreach (var pc in playerColliders)
                {
                    if (pc == null) continue;
                    if (platformCollider != null) Physics2D.IgnoreCollision(pc, platformCollider, true);
                }
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleEnemyContact(collision.collider);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        HandleEnemyContact(collision.collider);
    }

    void HandleEnemyContact(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyMask) == 0) return;

        // Evaluate player-active state based on current colour
        Color c = platformRenderer.material.color;
        bool isPlatformBlack = IsColourBlack(c);
        bool isPlatformWhite = IsColourWhite(c);
        bool isColliderActiveForPlayer = (isPlatformBlack && ColourAllowedManager.Instance.IsBlackAllowed)
                                        || (isPlatformWhite && !ColourAllowedManager.Instance.IsBlackAllowed);

        // If platform active for player, force ignore; else allow collision
        Physics2D.IgnoreCollision(other, platformCollider, isColliderActiveForPlayer);
    }

    // Check if the colour is approximately black
    private static bool IsColourBlack(Color currentColour)
    {
        return currentColour.r < 0.1f && currentColour.g < 0.1f && currentColour.b < 0.1f;
    }

    // Check if the colour is approximately white
    private bool IsColourWhite(Color currentColour)
    {
        return currentColour.r > 0.9f && currentColour.g > 0.9f && currentColour.b > 0.9f;
    }
}