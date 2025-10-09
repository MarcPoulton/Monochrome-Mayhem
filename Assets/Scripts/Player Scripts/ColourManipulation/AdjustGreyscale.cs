using System.Linq;
using UnityEngine;

public class AdjustGreyscale : MonoBehaviour
{
    public Material greyscaleMaterial;         // Reference to the original greyscale material
    [Range(0, 1)] public float greyscaleLevel = 1f;
    public float greyscaleChangeRate = 1f; // How much the greyscale changes with each button press
    public float revertDelay = 3f; // Time in seconds before greyscale starts to revert
    public float revertSpeed = 0.2f; // Speed of greyscale reverting back to full greyscale
    public float inputLockDuration = 2f; // Timed delay during which input is locked
    public float flashRate = 5f; // How fast the platform flashes when UI bar is at or below 20%

    [Header("Enemy Interaction")]
    public LayerMask enemyMask;               // Layer(s) used by enemies
    public float enemyDetectRadius = 0.75f;   // Detection radius added around platform bounds

    private MaterialPropertyBlock propertyBlock;
    private Renderer rendererComponent;
    private Collider2D platformCollider; // Reference to the platforms collider
    private float timeSinceChange = 0f; // Tracks time since the last button press

    // Flag to block input across scripts
    public static bool inputLocked = false; // Block further input until grayscale recovers
    private float inputLockTimer = 0f; // Local timer for input lock

    // This flag determines wether the restore key is actively pressed in this session, it starts as false.
    public static bool restoreActive = false; 

    private KeybindManager keybindManager;
    public static bool IsAnyPlatformFullColour = false; // Track if any platform is fully coloured

    void Start()
    {
        // Initialize MaterialPropertyBlock and get the renderer component
        propertyBlock = new MaterialPropertyBlock();
        rendererComponent = GetComponent<Renderer>();

        // Apply the greyscale material to the renderer
        rendererComponent.material = greyscaleMaterial;

        // Get the Collider2D component
        platformCollider = GetComponent<Collider2D>();

    // Use modern API to locate any active KeybindManager instance
    keybindManager = Object.FindAnyObjectByType<KeybindManager>(FindObjectsInactive.Exclude);

        // Optional
        restoreActive = false;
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
        bool isActiveForPlayer = greyscaleLevel < 1f;
        Physics2D.IgnoreCollision(other, platformCollider, isActiveForPlayer);
    }

    void Update()
    {
        // Increase timer every frame
        timeSinceChange += Time.deltaTime;
        if (inputLocked)
        {
            inputLockTimer -= Time.deltaTime;
            if (inputLockTimer <= 0)
            {
                inputLocked = false;
            }
        }

        // Priority: If grey key is pressed force grey and stop flashing
        if (Input.GetKeyDown(keybindManager.GetKey("GreyColourKey")))
        {
            greyscaleLevel = 1f;
            timeSinceChange = 0f;
            UIBarController.isGreyActive = true; // stop flash
            restoreActive = false;
        }
        // If restore colour is pressed, set to fully coloured
        else if (Input.GetKey(keybindManager.GetKey("RestoreColourKey")))
        {
            greyscaleLevel = 0f;
            timeSinceChange = 0f;
            UIBarController.isGreyActive = false;
            restoreActive = true;
        }
        // Ensure proper flashing when UI bar is at 20% or less**
        else if (UIBarController.CurrentValue <= 0.2f && UIBarController.CurrentValue > 0f && UIBarController.isGreyActive == false)
        {
            greyscaleLevel = Mathf.PingPong(Time.time * flashRate, 1f);
        }

        // If the UI bar fully empties, force platform back to grey
        if (UIBarController.CurrentValue <= 0f)
        {
            greyscaleLevel = 1f;  // Fully grey out the platform
            UIBarController.isGreyActive = true;
            restoreActive = false;
        }

        // Decide if platform is active for the player
        bool isActiveForPlayer = greyscaleLevel < 1f;

        // Detect nearby enemies using an OverlapBox based on the collider bounds
        Bounds bounds = platformCollider != null ? platformCollider.bounds : new Bounds(transform.position, Vector3.one);
        Vector2 center = bounds.center;
        Vector2 size = new Vector2(bounds.size.x + enemyDetectRadius, bounds.size.y + enemyDetectRadius);
        var enemyCols = Physics2D.OverlapBoxAll(center, size, 0f, enemyMask);

        if (isActiveForPlayer)
        {
            // Platform for player: enable collider and make enemies pass through
            platformCollider.enabled = true;
            foreach (var e in enemyCols)
            {
                if (e == null) continue;
                Physics2D.IgnoreCollision(e, platformCollider, true);
            }
        }
        else
        {
            // Platform inactive for player: enable only when enemy is near; allow enemy collision
            bool enemyNearby = enemyCols != null && enemyCols.Length > 0;
            platformCollider.enabled = enemyNearby;
            if (enemyNearby)
            {
                foreach (var e in enemyCols)
                {
                    if (e == null) continue;
                    Physics2D.IgnoreCollision(e, platformCollider, false);
                }
            }
        }

        // Update static tracking variable using the modern API (exclude inactive, no sorting for speed)
        IsAnyPlatformFullColour = Object
            .FindObjectsByType<AdjustGreyscale>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .Any(p => p.greyscaleLevel == 0f);

        // Update the MaterialPropertyBlock with the new greyscale value
        propertyBlock.SetFloat("_GreyscaleAmount", greyscaleLevel);
        rendererComponent.SetPropertyBlock(propertyBlock);
    }
    
    // Lock input for the specified duration
    void LockInput()
    {
        inputLocked = true;
        inputLockTimer = inputLockDuration;
    }
}
