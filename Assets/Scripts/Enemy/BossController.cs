using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Boss combat controller with chase/ranged attack behavior and fight lifecycle events.
/// Animation calls are guarded so only existing Animator parameters are used.
/// </summary>
public class BossController : MonoBehaviour
{
    public enum BossPhase
    {
        Dormant,
        Phase1,
        Phase2,
        Phase3,
        Dead
    }

    public event Action<BossController> OnFightStarted;
    public event Action<float, float> OnHealthChanged;
    public event Action<BossController> OnDefeated;

    [Header("Boss Info")]
    [SerializeField] private string bossDisplayName = "Grave Warden";
    [SerializeField] private int maxHealth = 500;

    [Header("Activation")]
    [SerializeField] private bool autoStartWhenPlayerInRange = false;
    [SerializeField] private float activationRange = 8f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float stopDistance = 1.8f;

    [Header("Combat")]
    [FormerlySerializedAs("meleeDamage")]
    [SerializeField] private int projectileDamage = 20;
    [FormerlySerializedAs("meleeRange")]
    [SerializeField] private float attackRange = 8f;
    [FormerlySerializedAs("meleeCooldown")]
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private GameObject projectilePrefab;
    [FormerlySerializedAs("attackPoint")]
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private float projectileSpawnForwardOffset = 0.6f;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float projectileLifetime = 3f;
    [SerializeField] private float attackWindup = 0.35f;
    [SerializeField] private float attackRecovery = 0.45f;
    [SerializeField] private float minimumAttackInterval = 1.6f;
    [SerializeField] private bool fallbackToDirectDamageIfNoProjectile = false;
    [SerializeField] private bool dealDamageAtAttackRelease = true;
    [SerializeField] private float attackReleaseDamageRange = 1.1f;
    [SerializeField] private float attackReleaseVerticalTolerance = 1.5f;
    [SerializeField] private float attackReleaseDamageCooldown = 0.25f;
    [SerializeField] private float damageReceiveCooldown = 0.08f;
    [SerializeField] private int contactDamage = 10;
    [SerializeField] private float contactDamageCooldown = 0.6f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer = ~0;
    [SerializeField] private float groundCheckDistance = 0.2f;

    [Header("Leap Attack")]
    [SerializeField] private bool enableLeapAttack = true;
    [SerializeField] private int leapDamage = 25;
    [SerializeField] private float leapMinRange = 2.5f;
    [SerializeField] private float leapMaxRange = 7f;
    [SerializeField] private float leapCooldown = 4f;
    [SerializeField] private float leapHorizontalForce = 6f;
    [SerializeField] private float leapVerticalForce = 7f;
    [SerializeField] private float minAirTimeBeforeLandingCheck = 0.2f;

    [Header("Death")]
    [SerializeField] private bool despawnOnDeath = true;
    [SerializeField] private float despawnDelay = 2f;

    [Header("Phases")]
    [SerializeField] private float phase2HealthPercent = 0.65f;
    [SerializeField] private float phase3HealthPercent = 0.30f;
    [SerializeField] private float phaseTransitionPause = 0.5f;
    [SerializeField] private float phase2SpeedMultiplier = 1.2f;
    [SerializeField] private float phase3SpeedMultiplier = 1.35f;
    [SerializeField] private float phase2CooldownMultiplier = 0.9f;
    [SerializeField] private float phase3CooldownMultiplier = 0.75f;

    [Header("Arena Gates")]
    [SerializeField] private GameObject[] gatesToEnableWhenFightStarts;
    [SerializeField] private GameObject[] gatesToDisableWhenDefeated;

    [Header("Optional Integrations")]
    [SerializeField] private EnemyDrop rewardDrop;
    [SerializeField] private bool switchToBossBgmOnStart = true;
    [SerializeField] private bool switchBackToGameplayBgmOnDefeat = true;

    [Header("Hit Feedback")]
    [SerializeField] private bool enableHitFlash = true;
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float hitFlashDuration = 0.08f;
    [SerializeField] private GameObject hitVfxPrefab;
    [SerializeField] private float hitVfxLifetime = 0.5f;

    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;

    private int currentHealth;
    private bool fightStarted;
    private bool isDead;
    private bool inPhaseTransition;
    private bool isLeaping;
    private bool isAttacking;
    private bool leapDamageApplied;
    private bool warnedMissingProjectile;
    private float nextAttackTime;
    private float nextLeapTime;
    private float leapStartedTime;
    private float nextContactDamageTime;
    private float nextAttackReleaseDamageTime;
    private float nextDamageReceiveTime;
    private bool isInHitStun = false;

    private Rigidbody2D rb;
    private Collider2D bossCollider;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Transform player;
    private PlayerHealth playerHealth;
    private Color originalSpriteColor = Color.white;
    private Coroutine hitFlashCoroutine;

    public BossPhase CurrentPhase { get; private set; } = BossPhase.Dormant;
    public string BossDisplayName => bossDisplayName;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool FightStarted => fightStarted;

    public bool IsInHitStun => isInHitStun;

    public bool IsDead => isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bossCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (spriteRenderer != null)
        {
            originalSpriteColor = spriteRenderer.color;
        }

        currentHealth = Mathf.Max(1, maxHealth);

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        if (rewardDrop == null)
        {
            rewardDrop = GetComponent<EnemyDrop>();
        }
    }

    private void Start()
    {
        ResolvePlayerReferences();
        BroadcastHealthChanged();
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        ResolvePlayerReferences();

        if (!fightStarted)
        {
            if (autoStartWhenPlayerInRange && player != null)
            {
                float distanceToPlayer = Vector2.Distance(transform.position, player.position);
                if (distanceToPlayer <= activationRange)
                {
                    StartBossFight();
                }
            }

            return;
        }

        if (inPhaseTransition)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            return;
        }

        if (isAttacking)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }

            UpdateAnimator();
            return;
        }

        if (player == null || playerHealth == null || playerHealth.IsDead())
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if (enableLeapAttack && CanStartLeap(distance))
        {
            StartLeapAttack();
            UpdateAnimator();
            return;
        }

        if (isLeaping)
        {
            if (Time.time >= leapStartedTime + minAirTimeBeforeLandingCheck && IsGrounded())
            {
                isLeaping = false;
            }

            UpdateAnimator();
            return;
        }

        if (distance > stopDistance)
        {
            MoveTowardPlayer();
        }
        else
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            PerformRangedAttack();
        }

        UpdateAnimator();
    }

    public void StartBossFight()
    {
        if (fightStarted || isDead)
        {
            return;
        }

        fightStarted = true;
        CurrentPhase = BossPhase.Phase1;

        ToggleGates(gatesToEnableWhenFightStarts, true);

        if (switchToBossBgmOnStart && AudioManager.Instance != null && AudioManager.Instance.bossBGM != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.Instance.bossBGM);
        }

        OnFightStarted?.Invoke(this);
        BroadcastHealthChanged();

        Debug.Log($"Boss fight started: {bossDisplayName}");
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        if (Time.time < nextDamageReceiveTime)
        {
            return;
        }

        if (!fightStarted)
        {
            StartBossFight();
        }

        int appliedDamage = Mathf.Max(0, damage);
        if (appliedDamage == 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - appliedDamage);
        nextDamageReceiveTime = Time.time + damageReceiveCooldown;
        BroadcastHealthChanged();

        ShowHitFeedback();

        TriggerFirstExistingAnimatorTrigger("GetHit", "Hit", "Hurt");
        EvaluatePhaseByHealth();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        CameraShake.ShakeMedium();
    }

    private void MoveTowardPlayer()
    {
        if (rb == null || player == null)
        {
            return;
        }

        float direction = Mathf.Sign(player.position.x - transform.position.x);
        float speedMultiplier = GetCurrentPhaseSpeedMultiplier();
        rb.linearVelocity = new Vector2(direction * moveSpeed * speedMultiplier, rb.linearVelocity.y);

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0f;
        }
    }

    private float GetFacingDirectionX()
    {
        if (spriteRenderer != null)
        {
            return spriteRenderer.flipX ? -1f : 1f;
        }

        if (player != null)
        {
            return Mathf.Sign(player.position.x - transform.position.x);
        }

        return 1f;
    }

    private void PerformRangedAttack()
    {
        if (playerHealth == null || playerHealth.IsDead())
        {
            return;
        }

        if (isAttacking)
        {
            return;
        }

        StartCoroutine(RangedAttackRoutine());
    }

    private System.Collections.IEnumerator RangedAttackRoutine()
    {
        isAttacking = true;

        float cooldownMultiplier = GetCurrentPhaseCooldownMultiplier();
        float effectiveAttackInterval = Mathf.Max(minimumAttackInterval, attackCooldown * cooldownMultiplier);
        nextAttackTime = Time.time + effectiveAttackInterval;

        TriggerFirstExistingAnimatorTrigger("Attack");

        yield return new WaitForSeconds(Mathf.Max(0f, attackWindup));

        if (isDead)
        {
            isAttacking = false;
            yield break;
        }

        TryDealAttackReleaseDamage();

        if (projectilePrefab == null)
        {
            if (fallbackToDirectDamageIfNoProjectile && playerHealth != null && player != null && Vector2.Distance(transform.position, player.position) <= attackRange)
            {
                playerHealth.TakeDamage(projectileDamage);
            }

            if (!warnedMissingProjectile)
            {
                warnedMissingProjectile = true;
                Debug.LogWarning("BossController: projectilePrefab is missing. Assign a projectile prefab to make ranged attack visible.", this);
            }

            yield return new WaitForSeconds(Mathf.Max(0f, attackRecovery));
            isAttacking = false;
            yield break;
        }

        float facingDir = GetFacingDirectionX();
        Vector3 spawnPos = projectileSpawnPoint != null
            ? projectileSpawnPoint.position
            : transform.position + new Vector3(facingDir * projectileSpawnForwardOffset, 0.1f, 0f);
        GameObject projectileObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        if (projectileObj == null)
        {
            yield return new WaitForSeconds(Mathf.Max(0f, attackRecovery));
            isAttacking = false;
            yield break;
        }

        Vector2 aimDirection;
        if (player != null)
        {
            aimDirection = (player.position - spawnPos);
        }
        else
        {
            aimDirection = new Vector2(facingDir, 0f);
        }

        if (aimDirection.sqrMagnitude <= 0.0001f)
        {
            aimDirection = Vector2.right;
        }

        BossEnergyBall energyBall = projectileObj.GetComponent<BossEnergyBall>();
        if (energyBall != null)
        {
            energyBall.Initialize(aimDirection, projectileDamage, projectileSpeed, projectileLifetime, bossCollider);
        }
        else
        {
            Rigidbody2D projectileRb = projectileObj.GetComponent<Rigidbody2D>();
            if (projectileRb != null)
            {
                projectileRb.linearVelocity = aimDirection.normalized * projectileSpeed;
            }

            Destroy(projectileObj, projectileLifetime);
        }

        CameraShake.ShakeStrong();

        yield return new WaitForSeconds(Mathf.Max(0f, attackRecovery));
        isAttacking = false;
    }

    private void TryDealAttackReleaseDamage()
    {
        if (!dealDamageAtAttackRelease)
        {
            return;
        }

        if (Time.time < nextAttackReleaseDamageTime)
        {
            return;
        }

        if (playerHealth == null || playerHealth.IsDead() || player == null)
        {
            return;
        }

        float horizontalDistance = Mathf.Abs(player.position.x - transform.position.x);
        float verticalDistance = Mathf.Abs(player.position.y - transform.position.y);

        if (horizontalDistance > Mathf.Max(0.1f, attackRange * Mathf.Max(0.1f, attackReleaseDamageRange)))
        {
            return;
        }

        if (verticalDistance > Mathf.Max(0.1f, attackReleaseVerticalTolerance))
        {
            return;
        }

        playerHealth.TakeDamage(projectileDamage);
        nextAttackReleaseDamageTime = Time.time + Mathf.Max(0.05f, attackReleaseDamageCooldown);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryApplyContactDamage(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryApplyLeapDamage(collision.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryApplyContactDamage(other.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryApplyLeapDamage(other.gameObject);
    }

    private void TryApplyContactDamage(GameObject target)
    {
        if (!fightStarted || isDead || Time.time < nextContactDamageTime)
        {
            return;
        }

        PlayerHealth targetHealth = ResolvePlayerHealth(target);
        if (targetHealth == null)
        {
            return;
        }

        targetHealth.TakeDamage(contactDamage);
        nextContactDamageTime = Time.time + contactDamageCooldown;
    }

    private void TryApplyLeapDamage(GameObject target)
    {
        if (!isLeaping || leapDamageApplied || isDead)
        {
            return;
        }

        PlayerHealth targetHealth = ResolvePlayerHealth(target);
        if (targetHealth == null)
        {
            return;
        }

        targetHealth.TakeDamage(leapDamage);
        leapDamageApplied = true;
    }

    private void EvaluatePhaseByHealth()
    {
        if (isDead || !fightStarted)
        {
            return;
        }

        float hpPercent = (float)currentHealth / Mathf.Max(1, maxHealth);

        if (CurrentPhase == BossPhase.Phase1 && hpPercent <= phase2HealthPercent)
        {
            SetPhase(BossPhase.Phase2);
            return;
        }

        if (CurrentPhase == BossPhase.Phase2 && hpPercent <= phase3HealthPercent)
        {
            SetPhase(BossPhase.Phase3);
        }
    }

    private void SetPhase(BossPhase newPhase)
    {
        if (CurrentPhase == newPhase || isDead)
        {
            return;
        }

        CurrentPhase = newPhase;
        StartCoroutine(PhaseTransitionRoutine());

        Debug.Log($"Boss phase changed to {CurrentPhase}");
    }

    private System.Collections.IEnumerator PhaseTransitionRoutine()
    {
        inPhaseTransition = true;
        yield return new WaitForSeconds(phaseTransitionPause);
        inPhaseTransition = false;
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        CurrentPhase = BossPhase.Dead;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (bossCollider != null)
        {
            bossCollider.enabled = false;
        }

        TriggerFirstExistingAnimatorTrigger("Death", "Die");
        SetAnimatorBoolIfExists("IsDead", true);

        if (rewardDrop != null)
        {
            rewardDrop.DropRewards();
        }

        ToggleGates(gatesToEnableWhenFightStarts, false);
        ToggleGates(gatesToDisableWhenDefeated, false);

        if (switchBackToGameplayBgmOnDefeat && AudioManager.Instance != null && AudioManager.Instance.gameplayBGM != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.Instance.gameplayBGM);
        }

        OnDefeated?.Invoke(this);
        Debug.Log($"Boss defeated: {bossDisplayName}");

        if (despawnOnDeath)
        {
            StartCoroutine(DespawnAfterDeathRoutine());
        }
    }

    private bool CanStartLeap(float distanceToPlayer)
    {
        if (!fightStarted || isDead || inPhaseTransition || isLeaping)
        {
            return false;
        }

        if (rb == null || player == null || playerHealth == null || playerHealth.IsDead())
        {
            return false;
        }

        if (Time.time < nextLeapTime)
        {
            return false;
        }

        if (!IsGrounded())
        {
            return false;
        }

        return distanceToPlayer >= leapMinRange && distanceToPlayer <= leapMaxRange;
    }

    private void StartLeapAttack()
    {
        if (rb == null || player == null)
        {
            return;
        }

        isLeaping = true;
        leapDamageApplied = false;
        leapStartedTime = Time.time;
        nextLeapTime = Time.time + leapCooldown;

        // Evasive leap: jump away from player, not toward.
        float direction = Mathf.Sign(transform.position.x - player.position.x);
        if (Mathf.Approximately(direction, 0f))
        {
            direction = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;
        }

        rb.linearVelocity = new Vector2(direction * leapHorizontalForce, leapVerticalForce);

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0f;
        }

        TriggerFirstExistingAnimatorTrigger("Jump");
    }

    private System.Collections.IEnumerator DespawnAfterDeathRoutine()
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, despawnDelay));

        if (animator != null)
        {
            animator.enabled = false;
        }

        gameObject.SetActive(false);
    }

    private void ShowHitFeedback()
    {
        if (enableHitFlash && spriteRenderer != null)
        {
            if (hitFlashCoroutine != null)
            {
                StopCoroutine(hitFlashCoroutine);
            }

            hitFlashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        if (hitVfxPrefab != null)
        {
            Vector3 spawnPos = transform.position;
            if (player != null)
            {
                Vector3 toPlayer = (player.position - transform.position);
                if (toPlayer.sqrMagnitude > 0.0001f)
                {
                    spawnPos += toPlayer.normalized * 0.25f;
                }
            }

            GameObject vfx = Instantiate(hitVfxPrefab, spawnPos, Quaternion.identity);
            if (vfx != null)
            {
                Destroy(vfx, Mathf.Max(0.05f, hitVfxLifetime));
            }
        }
    }

    private System.Collections.IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(Mathf.Max(0.01f, hitFlashDuration));

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalSpriteColor;
        }

        hitFlashCoroutine = null;
    }

    private void UpdateAnimator()
    {
        if (animator == null || rb == null)
        {
            return;
        }

        float absVelocityX = Mathf.Abs(rb.linearVelocity.x);
        bool isMoving = absVelocityX > 0.05f;
        bool grounded = IsGrounded();
        bool isFalling = !grounded && rb.linearVelocity.y < -0.05f;
        bool isJumping = !grounded && rb.linearVelocity.y > 0.05f;

        SetAnimatorBoolIfExists("IsMoving", isMoving);
        SetAnimatorBoolIfExists("IsRunning", isMoving);
        SetAnimatorBoolIfExists("Run", isMoving);
        SetAnimatorBoolIfExists("IsWalking", isMoving);
        SetAnimatorBoolIfExists("Walk", isMoving);
        SetAnimatorBoolIfExists("IsJumping", isJumping);
        SetAnimatorBoolIfExists("Jump", isJumping);
        SetAnimatorBoolIfExists("IsFalling", isFalling);
        SetAnimatorBoolIfExists("Fall", isFalling);
        SetAnimatorBoolIfExists("IsDead", isDead);
        SetAnimatorFloatIfExists("Speed", absVelocityX);
    }

    private void TriggerFirstExistingAnimatorTrigger(params string[] triggerNames)
    {
        if (animator == null || triggerNames == null)
        {
            return;
        }

        for (int j = 0; j < triggerNames.Length; j++)
        {
            string triggerName = triggerNames[j];
            for (int i = 0; i < animator.parameters.Length; i++)
            {
                AnimatorControllerParameter parameter = animator.parameters[i];
                if (parameter.name == triggerName && parameter.type == AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger(triggerName);
                    return;
                }
            }
        }
    }

    private void SetAnimatorBoolIfExists(string boolName, bool value)
    {
        if (animator == null)
        {
            return;
        }

        for (int i = 0; i < animator.parameters.Length; i++)
        {
            AnimatorControllerParameter parameter = animator.parameters[i];
            if (parameter.name == boolName && parameter.type == AnimatorControllerParameterType.Bool)
            {
                animator.SetBool(boolName, value);
                return;
            }
        }
    }

    private void SetAnimatorFloatIfExists(string floatName, float value)
    {
        if (animator == null)
        {
            return;
        }

        for (int i = 0; i < animator.parameters.Length; i++)
        {
            AnimatorControllerParameter parameter = animator.parameters[i];
            if (parameter.name == floatName && parameter.type == AnimatorControllerParameterType.Float)
            {
                animator.SetFloat(floatName, value);
                return;
            }
        }
    }

    private bool IsGrounded()
    {
        if (bossCollider == null)
        {
            return false;
        }

        Bounds bounds = bossCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.02f);
        float rayDistance = Mathf.Max(0.05f, groundCheckDistance);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayDistance, groundLayer);
        return hit.collider != null;
    }

    private float GetCurrentPhaseSpeedMultiplier()
    {
        if (CurrentPhase == BossPhase.Phase3)
        {
            return phase3SpeedMultiplier;
        }

        if (CurrentPhase == BossPhase.Phase2)
        {
            return phase2SpeedMultiplier;
        }

        return 1f;
    }

    private float GetCurrentPhaseCooldownMultiplier()
    {
        if (CurrentPhase == BossPhase.Phase3)
        {
            return Mathf.Max(0.1f, phase3CooldownMultiplier);
        }

        if (CurrentPhase == BossPhase.Phase2)
        {
            return Mathf.Max(0.1f, phase2CooldownMultiplier);
        }

        return 1f;
    }

    private void ResolvePlayerReferences()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null)
            {
                player = playerHealth.transform;
            }
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                if (playerHealth == null)
                {
                    playerHealth = ResolvePlayerHealth(playerObj);
                }
            }
        }
    }

    private PlayerHealth ResolvePlayerHealth(GameObject target)
    {
        if (target == null)
        {
            return null;
        }

        PlayerHealth found = target.GetComponent<PlayerHealth>();
        if (found == null)
        {
            found = target.GetComponentInParent<PlayerHealth>();
        }
        if (found == null)
        {
            found = target.GetComponentInChildren<PlayerHealth>();
        }

        return found;
    }

    private void BroadcastHealthChanged()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void ToggleGates(GameObject[] gates, bool active)
    {
        if (gates == null)
        {
            return;
        }

        for (int i = 0; i < gates.Length; i++)
        {
            if (gates[i] != null)
            {
                gates[i].SetActive(active);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.cyan;
        float facingDir = Application.isPlaying ? GetFacingDirectionX() : 1f;
        Vector3 spawnPos = projectileSpawnPoint != null
            ? projectileSpawnPoint.position
            : transform.position + new Vector3(facingDir * projectileSpawnForwardOffset, 0.1f, 0f);
        Gizmos.DrawWireSphere(spawnPos, 0.15f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRange);

        if (enableLeapAttack)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, leapMinRange);

            Gizmos.color = new Color(0f, 0.7f, 1f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, leapMaxRange);
        }
    }
}
