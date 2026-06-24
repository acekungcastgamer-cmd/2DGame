using UnityEngine;

/// <summary>
/// Enemy AI ด้วย Finite State Machine (FSM)
/// รองรับ States: Idle, Patrol, Chase, Attack, Dead
/// </summary>
public class EnemyAI : MonoBehaviour
{
    [Header("States")]
    public EnemyState currentState = EnemyState.Patrol;
    
    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float patrolDistance = 5f;
    
    [Header("Patrol Settings")]
    [Tooltip("ทิศทางเริ่มต้นการเดิน Patrol (true = ขวา, false = ซ้าย)")]
    public bool startMovingRight = true;
    [Tooltip("Sprite หันไปทางขวาตั้งแต่ต้นหรือไม่ (true = หันขวา, false = หันซ้าย)")]
    public bool spriteFacingRight = true;
    
    private Vector3 patrolStartPos;
    private Vector3 patrolEndPos;
    private bool movingRight = true;
    private int lastNonZeroMoveDirection = 1;
    
    [Header("Detection")]
    public float detectionRange = 8f;
    public float attackRange = 1.5f;
    public float attackVerticalTolerance = 2f;
    [Tooltip("ระยะตายตัวแกน X ระหว่างศัตรูกับผู้เล่นที่ไม่ต้องสลับทิศ (ลดอาการพริบซ้าย-ขวา)")]
    public float chaseDirectionDeadZone = 0.15f;
    public LayerMask playerLayer;
    public Transform detectionPoint; // จุดตรวจจับ (หน้าศัตรู)
    
    [Header("Attack")]
    public float attackCooldown = 1.5f;
    public int attackDamage = 10;
    private float lastAttackTime = -999f;
    
    [Header("Idle")]
    public float idleTime = 2f;
    private float idleTimer = 0f;
    
    [Header("References")]
    private Rigidbody2D rb;
    private Collider2D enemyCollider;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Transform player;
    private PlayerHealth playerHealth;
    private Enemy enemyHealth;
    
    [Header("Debug")]
    public bool showDebugGizmos = true;

    [Header("Patrol Settings")]
    public bool pauseAtPatrolPoints = true;   // เปิด/ปิดการหยุด
    public float patrolPauseTime = 1.5f;      // หยุดกี่วินาที

    private float patrolPauseTimer = 0f;
    private bool isPausingAtPoint = false;
    
    void Start()
    {
        EnemyAIG legacyAi = GetComponent<EnemyAIG>();
        if (legacyAi != null && legacyAi.enabled)
        {
            legacyAi.enabled = false;
            Debug.LogWarning($"⚠️ {gameObject.name}: Disabled EnemyAIG because EnemyAI is active to avoid conflicting movement.");
        }

        // Get components
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        enemyHealth = GetComponent<Enemy>();

        ValidateAndAutoFixCombatSettings();
        
        // ตั้งค่าทิศทางเริ่มต้น
        movingRight = startMovingRight;
        lastNonZeroMoveDirection = movingRight ? 1 : -1;
        
        // Setup patrol points
        patrolStartPos = transform.position;
        patrolEndPos = patrolStartPos + Vector3.right * patrolDistance;
        
        // Find player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = ResolvePlayerHealth(playerObj);
        }
        
        // Auto-create detection point if not set
        if (detectionPoint == null)
        {
            GameObject detectionObj = new GameObject("DetectionPoint");
            detectionObj.transform.SetParent(transform);
            detectionObj.transform.localPosition = Vector3.zero;
            detectionPoint = detectionObj.transform;
        }
        
        // Freeze rotation
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
    
    void Update()
    {
        // ถ้าตายแล้วไม่ทำอะไร
        if (currentState == EnemyState.Dead)
            return;
        
        // State Machine
        switch (currentState)
        {
            case EnemyState.Idle:
                IdleState();
                break;
            case EnemyState.Patrol:
                PatrolState();
                break;
            case EnemyState.Chase:
                ChaseState();
                break;
            case EnemyState.Attack:
                AttackState();
                break;
        }
        
        // Update Animator
        UpdateAnimator();
    }
    
    #region States
    
    void IdleState()
    {
        // หยุดการเคลื่อนที่
        if (rb != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        
        // นับเวลา
        idleTimer += Time.deltaTime;
        
        // ตรวจจับ Player
        if (DetectPlayer())
        {
            ChangeState(EnemyState.Chase);
            return;
        }
        
        // พอครบเวลา Idle แล้วไป Patrol
        if (idleTimer >= idleTime)
        {
            idleTimer = 0f;
            ChangeState(EnemyState.Patrol);
        }
    }
    
    void PatrolState()
    {
        // ถ้ากำลังหยุดพักอยู่
        if (isPausingAtPoint)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            patrolPauseTimer -= Time.deltaTime;

            if (patrolPauseTimer <= 0f)
            {
                isPausingAtPoint = false;   // หมดเวลา → เดินต่อ
                movingRight = !movingRight; // กลับทิศ
            }
            return;
        }

        // เดินปกติ
        float direction = movingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * patrolSpeed, rb.linearVelocity.y);

        if (spriteRenderer != null)
            spriteRenderer.flipX = spriteFacingRight ? !movingRight : movingRight;

        // ถึงขอบเขต → เริ่มหยุด
        bool reachedEnd   = movingRight  && transform.position.x >= patrolEndPos.x;
        bool reachedStart = !movingRight && transform.position.x <= patrolStartPos.x;

        if (reachedEnd || reachedStart)
        {
            if (pauseAtPatrolPoints)
            {
                isPausingAtPoint = true;
                patrolPauseTimer = patrolPauseTime; // เริ่มจับเวลา
            }
            else
            {
                movingRight = !movingRight; // ไม่หยุด กลับทิศเลย
            }
        }

        if (DetectPlayer())
            ChangeState(EnemyState.Chase);
    }
    
    void ChaseState()
    {
        if (player == null)
        {
            if (playerHealth != null)
            {
                player = playerHealth.transform;
            }
            else
            {
                PlayerHealth foundHealth = FindFirstObjectByType<PlayerHealth>();
                if (foundHealth != null)
                {
                    playerHealth = foundHealth;
                    player = foundHealth.transform;
                }
                else
                {
                    ChangeState(EnemyState.Patrol);
                    return;
                }
            }
        }
        
        Vector3 playerPos = playerHealth != null ? playerHealth.transform.position : player.position;
        float distanceToPlayer = Vector2.Distance(transform.position, playerPos);
        
        // ถ้าใกล้พอ → โจมตี
        if (IsTargetInAttackRange(playerPos))
        {
            ChangeState(EnemyState.Attack);
            return;
        }
        
        // ถ้าไกลเกินไป → กลับไป Patrol
        if (distanceToPlayer > detectionRange * 1.5f)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }
        
        // ไล่ตาม Player (มี dead zone กันสลับซ้าย-ขวารัวเมื่อยืนตรงแกนเดียวกัน)
        float deltaX = playerPos.x - transform.position.x;
        float direction = 0f;
        if (Mathf.Abs(deltaX) > chaseDirectionDeadZone)
        {
            direction = Mathf.Sign(deltaX);
            lastNonZeroMoveDirection = direction > 0f ? 1 : -1;
        }

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(direction * chaseSpeed, rb.linearVelocity.y);
        }
        
        // Flip Sprite (คำนวณตามทิศทาง sprite ที่แท้จริง)
        if (spriteRenderer != null)
        {
            int faceDirection = direction != 0f ? (direction > 0f ? 1 : -1) : lastNonZeroMoveDirection;
            bool shouldFaceRight = faceDirection > 0;
            spriteRenderer.flipX = spriteFacingRight ? !shouldFaceRight : shouldFaceRight;
        }
    }
    
    void AttackState()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null)
            {
                player = playerHealth.transform;
            }
        }

        if (playerHealth == null && player == null)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }

        if (player == null && playerHealth != null)
        {
            player = playerHealth.transform;
        }
        
        // หยุดเคลื่อนที่
        if (rb != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        // ถ้าอยู่ในช่วงชะงัก/ล็อกโจมตี ให้ยืนค้างรอ
        if (enemyHealth != null && !enemyHealth.CanAttackPlayer())
        {
            return;
        }
        
        Vector3 playerPos = playerHealth != null ? playerHealth.transform.position : player.position;
        float distanceToPlayer = Vector2.Distance(transform.position, playerPos);
        
        // ถ้า Player หนีไป → ไล่ต่อ
        if (!IsTargetInExtendedAttackRange(playerPos))
        {
            ChangeState(EnemyState.Chase);
            return;
        }
        
        // โจมตี (มี Cooldown)
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            PerformAttack();
            lastAttackTime = Time.time;
        }
    }
    
    #endregion
    
    #region Actions
    
    void PerformAttack()
    {
        if (enemyHealth != null && !enemyHealth.CanAttackPlayer())
        {
            return;
        }

        Debug.Log($"⚔️ {gameObject.name} attacks!");

        int finalDamage = GetFinalAttackDamage();
        if (finalDamage <= 0)
        {
            Debug.LogWarning($"⚠️ {gameObject.name} has 0 damage. Set EnemyAI.attackDamage or Enemy.damage in Inspector.");
            return;
        }
        
        // เล่น Attack Animation
        if (animator != null)
        {
            // ลองหา Attack parameter
            foreach (var param in animator.parameters)
            {
                if (param.name == "Attack" && param.type == UnityEngine.AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger("Attack");
                    break;
                }
            }
        }
        
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null)
            {
                player = playerHealth.transform;
            }
        }

        if (playerHealth != null)
        {
            if (IsTargetInAttackRange(playerHealth.transform.position))
            {
                playerHealth.TakeDamage(finalDamage);
                Debug.Log($"💥 Hit Player for {finalDamage} damage! (direct)");
                return;
            }
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (Collider2D hit in hits)
        {
            PlayerHealth targetHealth = ResolvePlayerHealth(hit.gameObject);
            if (targetHealth != null)
            {
                player = targetHealth.transform;
                playerHealth = targetHealth;
                playerHealth.TakeDamage(finalDamage);
                Debug.Log($"💥 Hit Player for {finalDamage} damage!");
                return;
            }
        }

        if (playerHealth != null)
        {
            if (IsTargetInAttackRange(playerHealth.transform.position))
            {
                playerHealth.TakeDamage(finalDamage);
                Debug.Log($"💥 Hit Player for {finalDamage} damage! (cached)");
            }
        }
        else
        {
            Debug.LogWarning($"⚠️ {gameObject.name}: PlayerHealth not found. Make sure Player has PlayerHealth component enabled.");
        }
    }
    
    bool DetectPlayer()
    {
        if (detectionPoint == null)
            return false;
        
        // ใช้ OverlapCircle ตรวจจับ
        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, detectionRange);
        
        foreach (Collider2D hit in hits)
        {
            PlayerHealth targetHealth = ResolvePlayerHealth(hit.gameObject);
            if (targetHealth != null)
            {
                player = targetHealth.transform;
                playerHealth = targetHealth;
                return true;
            }
        }

        if (playerHealth == null)
        {
            PlayerHealth foundHealth = FindFirstObjectByType<PlayerHealth>();
            if (foundHealth != null)
            {
                playerHealth = foundHealth;
                player = foundHealth.transform;
                return Vector2.Distance(detectionPoint.position, foundHealth.transform.position) <= detectionRange;
            }
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                playerHealth = ResolvePlayerHealth(playerObj);
            }
        }
        
        return false;
    }

    PlayerHealth ResolvePlayerHealth(GameObject target)
    {
        if (target == null)
            return null;

        PlayerHealth foundHealth = target.GetComponent<PlayerHealth>();
        if (foundHealth == null)
            foundHealth = target.GetComponentInParent<PlayerHealth>();
        if (foundHealth == null)
            foundHealth = target.GetComponentInChildren<PlayerHealth>();

        return foundHealth;
    }

    void ValidateAndAutoFixCombatSettings()
    {
        if (chaseDirectionDeadZone < 0f)
        {
            chaseDirectionDeadZone = 0f;
        }

        if (attackRange <= 0f)
        {
            attackRange = 1.5f;
            Debug.LogWarning($"⚠️ {gameObject.name}: attackRange <= 0. Auto set to 1.5");
        }

        if (attackVerticalTolerance <= 0f)
        {
            attackVerticalTolerance = 2f;
            Debug.LogWarning($"⚠️ {gameObject.name}: attackVerticalTolerance <= 0. Auto set to 2");
        }

        if (attackDamage <= 0 && enemyHealth != null && enemyHealth.damage > 0)
        {
            attackDamage = enemyHealth.damage;
            Debug.LogWarning($"⚠️ {gameObject.name}: attackDamage was <= 0. Auto using Enemy.damage = {attackDamage}");
        }
    }

    int GetFinalAttackDamage()
    {
        if (attackDamage > 0)
            return attackDamage;

        if (enemyHealth != null && enemyHealth.damage > 0)
            return enemyHealth.damage;

        return 0;
    }

    bool IsTargetInAttackRange(Vector3 targetPosition)
    {
        if (enemyCollider != null && playerHealth != null)
        {
            Collider2D targetCollider = playerHealth.GetComponent<Collider2D>();
            if (targetCollider != null)
            {
                return IsWithinBoundsDistance(targetCollider, attackRange, attackVerticalTolerance);
            }
        }

        float horizontalDistance = Mathf.Abs(targetPosition.x - transform.position.x);
        float verticalDistance = Mathf.Abs(targetPosition.y - transform.position.y);
        return horizontalDistance <= attackRange && verticalDistance <= attackVerticalTolerance;
    }

    bool IsTargetInExtendedAttackRange(Vector3 targetPosition)
    {
        if (enemyCollider != null && playerHealth != null)
        {
            Collider2D targetCollider = playerHealth.GetComponent<Collider2D>();
            if (targetCollider != null)
            {
                return IsWithinBoundsDistance(targetCollider, attackRange * 1.5f, attackVerticalTolerance * 1.5f);
            }
        }

        float horizontalDistance = Mathf.Abs(targetPosition.x - transform.position.x);
        float verticalDistance = Mathf.Abs(targetPosition.y - transform.position.y);
        return horizontalDistance <= attackRange * 1.5f && verticalDistance <= attackVerticalTolerance * 1.5f;
    }

    bool IsWithinBoundsDistance(Collider2D targetCollider, float horizontalTolerance, float verticalTolerance)
    {
        Bounds enemyBounds = enemyCollider.bounds;
        Bounds targetBounds = targetCollider.bounds;

        float horizontalGap = Mathf.Max(0f, Mathf.Abs(targetBounds.center.x - enemyBounds.center.x) - (enemyBounds.extents.x + targetBounds.extents.x));
        float verticalGap = Mathf.Max(0f, Mathf.Abs(targetBounds.center.y - enemyBounds.center.y) - (enemyBounds.extents.y + targetBounds.extents.y));

        return horizontalGap <= horizontalTolerance && verticalGap <= verticalTolerance;
    }
    
    public void OnDeath()
    {
        ChangeState(EnemyState.Dead);
        
        // หยุดการเคลื่อนที่
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
        
        // ปิด Collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
        
        Debug.Log($"💀 {gameObject.name} died!");
    }
    
    #endregion
    
    #region Helpers
    
    void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;
    
        Debug.Log($"🔄 {gameObject.name}: {currentState} → {newState}");
    
        // ─── Exit State ───
        switch (currentState)
        {
            case EnemyState.Idle:
                idleTimer = 0f;
                break;
    
            case EnemyState.Patrol:
                // หยุด Pause เมื่อออกจาก Patrol
                isPausingAtPoint = false;
                patrolPauseTimer = 0f;
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                break;
    
            case EnemyState.Chase:
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                break;
    
            case EnemyState.Attack:
                break;
        }
    
        currentState = newState;
    
        // ─── Enter State ───
        switch (newState)
        {
            case EnemyState.Idle:
                idleTimer = 0f;
                rb.linearVelocity = Vector2.zero;
                break;
    
            case EnemyState.Patrol:
                // กลับมา Patrol → เริ่มหยุดสั้นๆ ก่อนเดิน
                if (pauseAtPatrolPoints)
                {
                    isPausingAtPoint = true;
                    patrolPauseTimer = patrolPauseTime * 0.5f; // หยุดครึ่งเดียวตอนเริ่ม
                }
                break;
    
            case EnemyState.Chase:
                // ล้าง pause ทันทีเมื่อเจอ Player
                isPausingAtPoint = false;
                patrolPauseTimer = 0f;
                break;
    
            case EnemyState.Attack:
                rb.linearVelocity = Vector2.zero;
                break;
    
            case EnemyState.Dead:
                rb.linearVelocity = Vector2.zero;
                isPausingAtPoint = false;
                break;
        }
    }
    
    void UpdateAnimator()
    {
        if (animator == null)
            return;
        
        // Update animation parameters
        bool isMoving = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        
        foreach (var param in animator.parameters)
        {
            if (param.name == "IsMoving" && param.type == UnityEngine.AnimatorControllerParameterType.Bool)
            {
                animator.SetBool("IsMoving", isMoving);
            }
            else if (param.name == "IsDead" && param.type == UnityEngine.AnimatorControllerParameterType.Bool)
            {
                animator.SetBool("IsDead", currentState == EnemyState.Dead);
            }
        }
    }
    
    #endregion
    
    #region Debug
    
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos)
            return;
        
        // Patrol range (สีเขียว)
        Gizmos.color = Color.green;
        Vector3 start = Application.isPlaying ? patrolStartPos : transform.position;
        Vector3 end = Application.isPlaying ? patrolEndPos : transform.position + Vector3.right * patrolDistance;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(start, 0.3f);
        Gizmos.DrawWireSphere(end, 0.3f);
        
        // Detection range (สีเหลือง)
        Gizmos.color = Color.yellow;
        Vector3 detectionPos = detectionPoint != null ? detectionPoint.position : transform.position;
        Gizmos.DrawWireSphere(detectionPos, detectionRange);
        
        // Attack range (สีแดง)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        // Current state label
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, $"State: {currentState}");
        #endif
    }
    
    #endregion
}

/// <summary>
/// Enemy States สำหรับ FSM
/// </summary>
public enum EnemyState
{
    Idle,       // นิ่งอยู่กับที่
    Patrol,     // เดินไปมา
    Chase,      // ไล่ตาม Player
    Attack,     // โจมตี Player
    Dead        // ตายแล้ว
}
