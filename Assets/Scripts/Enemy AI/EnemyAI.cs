using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;            // Movement speed for patrol/chase
    public float patrolTime = 2f;           // Duration of continuous patrol before idling
    public float minIdleTime = 0.5f;        // Minimum idle duration between patrols
    public float maxIdleTime = 2f;          // Maximum idle duration between patrols

    public float chaseRange = 5f;           // Distance at which enemy starts chasing the player
    public float attackRange = 1f;          // Distance at which enemy initiates attack
    public float attackCooldown = 1f;       // Cooldown time between attacks

    public LayerMask lineOfSightMask;
    public float eyeHeight = 0.5f;          // Eye height offset for line-of-sight ray
    [Header("Ground / Ledge Detection")]
    public LayerMask groundLayer;           // Layers considered ground for edge checks
    public Transform groundCheck;           // Optional: child transform at the feet
    public float groundCheckRadius = 0.1f;  // Radius for grounded check
    public float ledgeCheckDistance = 0.6f; // How far ahead to look for ground while patrolling
    public float wallCheckDistance = 0.3f;  // Optional: detect wall in front to turn around

    [Header("Edge Jump Settings")]
    public bool allowEdgeJump = true;       // If true, enemy may jump gaps when patrolling
    public float jumpForce = 7f;            // Upward velocity when jumping
    public float jumpForwardBoost = 0.5f;   // Extra forward speed during jump
    public float maxJumpGap = 2f;           // Max horizontal gap the enemy will attempt to jump
    public float maxJumpRise = 0.5f;        // Max height the landing can be above current pos
    public float maxJumpDrop = 1.5f;        // Max drop allowed to landing

    [Header("Platform Polarity (Opposite of Player)")]
    public bool useOppositeOfPlayerPlatforms = false; // Disabled by default; ColliderEnable now handles polarity
    public LayerMask whitePlatformsMask;             // Assign all white platforms layers
    public LayerMask blackPlatformsMask;             // Assign all black platforms layers

    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;
    private PlayerJump playerJump;
    private Collider2D selfCollider;

    private enum State { Patrol, Idle, Chase, Attack }
    private State currentState = State.Patrol;

    private float patrolTimer;
    private float idleTimer;
    private float direction = 1f;           // 1 means moving right; -1 means left

    // Cache platform colliders for per-enemy IgnoreCollision toggling
    private System.Collections.Generic.List<Collider2D> whitePlatformColliders = new System.Collections.Generic.List<Collider2D>();
    private System.Collections.Generic.List<Collider2D> blackPlatformColliders = new System.Collections.Generic.List<Collider2D>();
    private LayerMask lastAppliedEnemyGroundMask;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        selfCollider = GetComponent<Collider2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerJump = playerObj.GetComponent<PlayerJump>();
        }
        else
            Debug.LogError("Player not found. Make sure your player is tagged 'Player'.");

        // If using enemy-side polarity (not recommended now), prepare caches
        if (useOppositeOfPlayerPlatforms)
        {
            BuildPlatformColliderCaches();
            ApplyOppositePlatformSettings();
        }

        // Initialize patrol state
        SetRandomPatrolDirection();
        patrolTimer = patrolTime;
        currentState = State.Patrol;
        if (animator != null)
            animator.Play("Walk", 0, 0f);
    }

    void Update()
    {
        // Polarity syncing handled by ColliderEnable; enemy-side disabled unless explicitly turned on

        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                LookForPlayer();
                break;
            case State.Idle:
                Idle();
                LookForPlayer();
                break;
            case State.Chase:
                Chase();
                break;
            case State.Attack:
                // Attack is handled in the coroutine.
                break;
        }
    }

    // PATROL: Enemy moves in a random horizontal direction
    void Patrol()
    {
        // Edge/wall handling before applying movement
        if (!IsGroundAhead() || IsWallAhead())
        {
            // Decide whether to jump or turn
            if (allowEdgeJump && IsGrounded() && CanJumpGap(out Vector2 landingPoint))
            {
                JumpAcross(landingPoint);
            }
            else
            {
                TurnAround();
            }
        }

        // Set horizontal velocity
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        if (animator != null && !animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"))
            animator.Play("Walk", 0, 0f);

        // Flip enemy based on current direction
        if (direction > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (direction < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        patrolTimer -= Time.deltaTime;
        if (patrolTimer <= 0)
        {
            // Transition to idle state with a random duration
            currentState = State.Idle;
            idleTimer = Random.Range(minIdleTime, maxIdleTime);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (animator != null)
                animator.Play("Idle", 0, 0f);
        }
    }

    // IDLE: Enemy stands still for a random duration
    void Idle()
    {
        idleTimer -= Time.deltaTime;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if (animator != null && !animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
            animator.Play("Idle", 0, 0f);
        if (idleTimer <= 0)
        {
            // Resume patrol after idle period
            SetRandomPatrolDirection();
            patrolTimer = patrolTime;
            currentState = State.Patrol;
            if (animator != null)
                animator.Play("Walk", 0, 0f);
        }
    }

    // Look for the player to transition from Patrol or Idle to Chase
    void LookForPlayer()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= chaseRange && HasLineOfSight())
        {
            currentState = State.Chase;
            if (animator != null)
                animator.Play("Walk", 0, 0f);
        }
    }

    // CHASE: Enemy moves toward the player
    void Chase()
    {
        if (player == null) return;

        // Compute normalized direction vector to the player
        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(directionToPlayer.x * moveSpeed, rb.linearVelocity.y);

        // Flip enemy to face the player
        if (directionToPlayer.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (directionToPlayer.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= attackRange && currentState != State.Attack)
        {
            StartCoroutine(Attack());
        }

        // If the player moves out of chase range, return to patrol
        if (distance > chaseRange)
        {
            currentState = State.Patrol;
            patrolTimer = patrolTime;
            SetRandomPatrolDirection();
            if (animator != null)
                animator.Play("Walk", 0, 0f);
        }
    }

    // ATTACK: Coroutine to perform attack behavior
    IEnumerator Attack()
    {
        currentState = State.Attack;
        rb.linearVelocity = Vector2.zero;
        if (animator != null)
            animator.SetTrigger("Attack");

        // Wait for the attack cooldown duration
        yield return new WaitForSeconds(attackCooldown);

        currentState = State.Chase;
    }

    // Cast a ray to check if there's a clear line-of-sight to the player
    bool HasLineOfSight()
    {
        if (player == null) return false;

        Vector2 origin = (Vector2)transform.position + Vector2.up * eyeHeight;
        Collider2D playerCol = player.GetComponent<Collider2D>();
        Vector2 target = playerCol != null ? (Vector2)playerCol.bounds.center : (Vector2)player.position;
        Vector2 toTarget = target - origin;
        float dist = Mathf.Min(chaseRange, toTarget.magnitude);
        Vector2 dir = toTarget.normalized;

        // Debug ray
        Debug.DrawRay(origin, dir * dist, Color.red);

        // Cast against both Player and blocking layers included in lineOfSightMask
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, dist, lineOfSightMask);
        if (hits == null || hits.Length == 0) return false;

        // Ensure we ignore our own collider and decide based on first meaningful hit
        Collider2D selfCol = GetComponent<Collider2D>();
        foreach (var h in hits)
        {
            if (h.collider == null) continue;
            if (selfCol != null && h.collider == selfCol) continue;
            return h.collider.CompareTag("Player");
        }
        return false;
    }

    // Choose a random patrol direction (-1 or 1)
    void SetRandomPatrolDirection()
    {
        direction = Random.Range(0, 2) * 2 - 1;
    }

    // --- Helpers: Ground / Edge / Jump logic ---
    bool IsGrounded()
    {
        Vector2 center = groundCheck != null ? (Vector2)groundCheck.position : (Vector2)transform.position + Vector2.down * 0.1f;
        return Physics2D.OverlapCircle(center, groundCheckRadius, groundLayer) != null;
    }

    bool IsGroundAhead()
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(direction * ledgeCheckDistance, 0.1f);
        Debug.DrawRay(origin, Vector2.down * 2f, Color.green);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 2f, groundLayer);
        return hit.collider != null;
    }

    bool IsWallAhead()
    {
        if (wallCheckDistance <= 0f) return false;
        Vector2 origin = (Vector2)transform.position + Vector2.up * 0.1f;
        Vector2 dir = new Vector2(direction, 0f);
        Debug.DrawRay(origin, dir * wallCheckDistance, Color.yellow);
        RaycastHit2D hit = Physics2D.Raycast(origin, dir, wallCheckDistance, groundLayer);
        return hit.collider != null;
    }

    bool CanJumpGap(out Vector2 landingPoint)
    {
        landingPoint = Vector2.zero;
        // Probe a potential landing zone ahead within maxJumpGap
        float probeX = transform.position.x + direction * maxJumpGap;
        Vector2 top = new Vector2(probeX, transform.position.y + 1f);
        Debug.DrawRay(top, Vector2.down * 4f, Color.cyan);
        RaycastHit2D hit = Physics2D.Raycast(top, Vector2.down, 4f, groundLayer);
        if (hit.collider == null) return false;

        float dy = hit.point.y - transform.position.y;
        if (dy <= maxJumpRise && dy >= -maxJumpDrop)
        {
            landingPoint = hit.point;
            return true;
        }
        return false;
    }

    void JumpAcross(Vector2 landingPoint)
    {
        // Apply an upward and slight forward velocity boost
        rb.linearVelocity = new Vector2(direction * (moveSpeed + jumpForwardBoost), jumpForce);
    }

    void TurnAround()
    {
        direction *= -1f;
    }

    // --- Platform polarity helpers ---
    void BuildPlatformColliderCaches()
    {
        whitePlatformColliders.Clear();
        blackPlatformColliders.Clear();

        // Use the newer, faster API (exclude inactive, no sorting)
        Collider2D[] allCols = Object.FindObjectsByType<Collider2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var col in allCols)
        {
            int layer = col.gameObject.layer;
            if (IsLayerInMask(layer, whitePlatformsMask))
                whitePlatformColliders.Add(col);
            if (IsLayerInMask(layer, blackPlatformsMask))
                blackPlatformColliders.Add(col);
        }
    }

    void ApplyOppositePlatformSettings()
    {
        if (playerJump == null || selfCollider == null) return;

        LayerMask playerMask = playerJump.groundLayer;
        bool playerOnWhite = MasksOverlap(playerMask, whitePlatformsMask) && !MasksOverlap(playerMask, blackPlatformsMask);
        bool playerOnBlack = MasksOverlap(playerMask, blackPlatformsMask) && !MasksOverlap(playerMask, whitePlatformsMask);

        LayerMask desiredEnemyGround = groundLayer;
        bool setPolarity = false;
        if (playerOnWhite)
        {
            desiredEnemyGround = blackPlatformsMask;
            setPolarity = true;
            // Enemy should ignore white platforms so it falls through them
            ToggleIgnoreForList(whitePlatformColliders, true);
            ToggleIgnoreForList(blackPlatformColliders, false);
        }
        else if (playerOnBlack)
        {
            desiredEnemyGround = whitePlatformsMask;
            setPolarity = true;
            // Enemy should ignore black platforms so it falls through them
            ToggleIgnoreForList(blackPlatformColliders, true);
            ToggleIgnoreForList(whitePlatformColliders, false);
        }

        if (setPolarity && desiredEnemyGround.value != lastAppliedEnemyGroundMask.value)
        {
            groundLayer = desiredEnemyGround;
            lastAppliedEnemyGroundMask = desiredEnemyGround;
        }
    }

    void ToggleIgnoreForList(System.Collections.Generic.List<Collider2D> list, bool ignore)
    {
        if (selfCollider == null || list == null) return;
        foreach (var col in list)
        {
            if (col == null) continue;
            if (!col.enabled) continue;
            if (col == selfCollider) continue;
            Physics2D.IgnoreCollision(selfCollider, col, ignore);
        }
    }

    bool IsLayerInMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }

    bool MasksOverlap(LayerMask a, LayerMask b)
    {
        return (a.value & b.value) != 0;
    }
}