using Unity.VisualScripting;
using UnityEngine;

public class RandomGreyscalePlatform : MonoBehaviour
{
    public Material greyscaleMaterial; // Assign the platform's material
    public float minDuration = 1f; // Minimum time to stay in one state
    public float maxDuration = 5f; // Maximum time to stay in one state
    private float greyscaleLevel; // 1 - grey 0 - colour

    [Header("Enemy Interaction")]
    public LayerMask enemyMask;             // Layer(s) used by enemies
    public float enemyDetectRadius = 0.75f; // Detection radius to enable for enemies when inactive for player

    private float timer;
    private float targetDuration;

    private Renderer rendererComponent;
    private MaterialPropertyBlock propertyBlock;
    private Collider2D platformCollider;
    private Collider2D[] playerColliders; // Cache player's colliders

    private bool isGrey = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Auto-assign components if not set
        rendererComponent = GetComponent<Renderer>();
        platformCollider = GetComponent<Collider2D>();

        propertyBlock = new MaterialPropertyBlock();
        rendererComponent.material = greyscaleMaterial;

        SetRandomDuration();
        SetState(true); // Start as grey (inactive for player)

        // Cache player colliders
        var playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
            playerColliders = playerGO.GetComponentsInChildren<Collider2D>(includeInactive: false);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= targetDuration)
        {
            timer = 0f;
            SetRandomDuration();
            SetState(!isGrey); // Toggle state
        }

        // Update greyscale shader
        propertyBlock.SetFloat("_GreyscaleAmount", greyscaleLevel);
        rendererComponent.SetPropertyBlock(propertyBlock);

        // Determine if platform is active for player: not grey
        bool isActiveForPlayer = !isGrey;

        // Use collider bounds if enabled; fallback to renderer bounds otherwise
        Bounds b;
        if (platformCollider != null && platformCollider.enabled)
            b = platformCollider.bounds;
        else if (rendererComponent != null)
            b = rendererComponent.bounds;
        else
            b = new Bounds(transform.position, Vector3.one);
        Vector2 center = b.center;
        Vector2 size = new Vector2(b.size.x + enemyDetectRadius, b.size.y + enemyDetectRadius);
        var enemyCols = Physics2D.OverlapBoxAll(center, size, 0f, enemyMask);

        if (isActiveForPlayer)
        {
            // Platform for player: enable and make enemies pass through
            if (platformCollider != null) platformCollider.enabled = true;
            foreach (var e in enemyCols)
            {
                if (e == null) continue;
                if (platformCollider != null) Physics2D.IgnoreCollision(e, platformCollider, true);
            }

            // Ensure player collides normally with platform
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
            // Platform inactive for player: keep collider enabled so enemies can always stand; remove ignores
            if (platformCollider != null) platformCollider.enabled = true;
            foreach (var e in enemyCols)
            {
                if (e == null) continue;
                if (platformCollider != null) Physics2D.IgnoreCollision(e, platformCollider, false);
            }

            // Make the player pass through when platform inactive for player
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

    void SetRandomDuration()
    {
        targetDuration = Random.Range(minDuration, maxDuration);
    }

    void SetState(bool grey)
    {
        isGrey = grey;
        greyscaleLevel = grey ? 1f : 0f;
        // Do not toggle collider here; Update() manages collider and enemy ignores.
    }
}
