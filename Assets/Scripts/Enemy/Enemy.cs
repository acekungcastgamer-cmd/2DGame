using UnityEngine;
using System;

/// <summary>
/// Enemy Health และ Damage System
/// ทำงานร่วมกับ EnemyAI สำหรับ AI behavior
/// </summary>
public class Enemy : MonoBehaviour
{
    // Event ที่เรียกเมื่อศัตรูตาย
    public event Action OnDeath;

    [Header("Stats")]
    public int maxHealth = 50;
    public int damage = 10;
    public int soulReward = 1;
    public bool respawnOnLoad = true; // Respawn เมื่อ Load เกม
    
    [Header("Attack Cooldown")]
    public float attackCooldown = 1f;
    private bool canDamagePlayer = true;
    private float damageTimer = 0f;

    [Header("Hit Reaction")]
    public bool enableHitReaction = true;
    public float hitStunDuration = 0.12f;
    public float hitKnockbackForceX = 2.5f;
    public float hitKnockbackForceY = 0.8f;
    public bool forceStopVerticalDriftAfterHit = true;
    public float attackLockAfterHitDuration = 0.25f;
    
    [Header("References")]
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private EnemyAI enemyAI;
    private EnemyAIG enemyAIG;
    
    [Header("Runtime State")]
    private int health;
    private Vector3 startPosition;
    private bool isDead = false;
    private bool isInHitStun = false;
    private float attackBlockedUntil = 0f;
    private Coroutine hitStunCoroutine;

    public bool IsInHitStun => isInHitStun;

    public bool IsDead => isDead;
public int CurrentHp => health;

    public bool CanAttackPlayer()
    {
        return !isDead && !isInHitStun && Time.time >= attackBlockedUntil;
    }

    void Start()
    {
        // บันทึกตำแหน่งเริ่มต้น
        startPosition = transform.position;
        
        // Get components
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        enemyAI = GetComponent<EnemyAI>();
        enemyAIG = GetComponent<EnemyAIG>();
        
        // เริ่มต้น health
        health = maxHealth;
        
        // ป้องกันให้ศัตรูไม่หมุน
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        
        // ตั้งค่า Layer (ถ้ายังไม่ได้ตั้ง)
        if (gameObject.layer == 0) // Default layer
        {
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (enemyLayer != -1)
            {
                gameObject.layer = enemyLayer;
                Debug.Log("Enemy layer set automatically");
            }
        }
    }

    void Update()
    {
        // อัปเดต damage timer
        if (!canDamagePlayer)
        {
            damageTimer -= Time.deltaTime;
            if (damageTimer <= 0)
            {
                canDamagePlayer = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void TryDamagePlayer(GameObject target)
    {
        if (!canDamagePlayer || !CanAttackPlayer())
        {
            return;
        }

        // รองรับกรณี PlayerHealth อยู่ที่ Parent หรือ Child
        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = target.GetComponentInParent<PlayerHealth>();
        }
        if (playerHealth == null)
        {
            playerHealth = target.GetComponentInChildren<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            TriggerIfExists("Attack");
            StartCoroutine(ResetAttackAnimation(0.3f));
            playerHealth.TakeDamage(damage);
            Debug.Log($"⚔️ Enemy damaged Player for {damage}! Player Health: {playerHealth.GetHealth()}");

            canDamagePlayer = false;
            damageTimer = attackCooldown;
        }
        // ลบ Debug.Log ที่ spam console
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
            return;

        health -= damageAmount;
        Debug.Log("Enemy Health: " + health);

        // Camera Shake เบา
        CameraShake.ShakeLight();

        TriggerIfExists("Hit");
        StartCoroutine(ResetHitAnimation(0.3f));

        if (enableHitReaction)
        {
            ApplyHitReaction();
        }
        
        if (health <= 0)
        {
            Die();
        }
    }

    private void ApplyHitReaction()
    {
        if (rb == null)
            return;

        attackBlockedUntil = Mathf.Max(attackBlockedUntil, Time.time + hitStunDuration + attackLockAfterHitDuration);

        if (hitStunCoroutine != null)
        {
            StopCoroutine(hitStunCoroutine);
        }

        // กระเด็นออกจากฝั่งผู้เล่น (ถ้าหาไม่เจอ ใช้ทิศที่หันหน้าอยู่)
        float knockDirX = spriteRenderer != null && spriteRenderer.flipX ? 1f : -1f;
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            knockDirX = Mathf.Sign(transform.position.x - player.transform.position.x);
            if (Mathf.Approximately(knockDirX, 0f))
            {
                knockDirX = spriteRenderer != null && spriteRenderer.flipX ? 1f : -1f;
            }
        }

        hitStunCoroutine = StartCoroutine(HitStunRoutine(knockDirX));
    }

    private System.Collections.IEnumerator HitStunRoutine(float knockDirX)
    {
        isInHitStun = true;

        if (enemyAI != null)
            enemyAI.enabled = false;

        if (enemyAIG != null)
            enemyAIG.enabled = false;

        // ถ้าไม่มีแรงโน้มถ่วง ให้ตัดแรงกระเด้งแกน Y กันศัตรูลอยขึ้นเรื่อย ๆ
        float appliedKnockbackY = rb.gravityScale > 0.01f ? hitKnockbackForceY : 0f;
        rb.linearVelocity = new Vector2(knockDirX * hitKnockbackForceX, appliedKnockbackY);

        yield return new WaitForSeconds(hitStunDuration);

        if (forceStopVerticalDriftAfterHit && rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        }

        if (!isDead)
        {
            if (enemyAI != null)
                enemyAI.enabled = true;

            if (enemyAIG != null)
                enemyAIG.enabled = true;
        }

        isInHitStun = false;
        hitStunCoroutine = null;
    }

    void Die()
    {
        isDead = true;

        if (hitStunCoroutine != null)
        {
            StopCoroutine(hitStunCoroutine);
            hitStunCoroutine = null;
        }

        // เรียก Event OnDeath
        OnDeath?.Invoke();

        // บันทึกสถิติการกำจัดมอนสเตอร์
        GameStatsTracker.ExistingInstance?.RegisterKill();

        PlayerSupportItemController supportItemController = FindFirstObjectByType<PlayerSupportItemController>();
        if (supportItemController != null)
        {
            supportItemController.TryAwardSoulsFromEnemy(this);
        }
        
        // Camera Shake กลาง
        CameraShake.ShakeMedium();
        
        // แจ้ง EnemyAI ว่าตายแล้ว
        if (enemyAI != null)
        {
            enemyAI.OnDeath();
        }
        
        TriggerIfExists("Die");

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        // ซ่อนแทนการลบ (เพื่อให้ respawn ได้)
        if (respawnOnLoad)
        {
            Invoke("HideEnemy", 2f);
        }
        else
        {
            // ถ้าไม่ต้องการ respawn ให้ลบ
            Destroy(gameObject, 2f);
        }
        
        Debug.Log($"💀 {gameObject.name} defeated!");
    }
    
    void HideEnemy()
    {
        gameObject.SetActive(false);
    }
    
    /// <summary>
    /// Respawn enemy (เรียกโดย GameManager)
    /// </summary>
    public void Respawn()
    {
        if (!respawnOnLoad) return;
        
        // กลับไปตำแหน่งเริ่มต้น
        transform.position = startPosition;
        
        // รีเซ็ตสถานะ
        isDead = false;
        isInHitStun = false;
        attackBlockedUntil = 0f;
        health = maxHealth;
        canDamagePlayer = true;
        damageTimer = 0f;
        
        // เปิด components กลับ
        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
        }
        
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
        }
        
        // รีเซ็ต EnemyAI
        if (enemyAI != null)
        {
            enemyAI.enabled = true;
            enemyAI.currentState = EnemyState.Patrol;
        }

        if (enemyAIG != null)
        {
            enemyAIG.enabled = true;
            enemyAIG.currentState = EnemyState.Patrol;
        }
        
        // แสดง GameObject
        gameObject.SetActive(true);
        
        Debug.Log($"♻️ {gameObject.name} respawned!");
    }

    private void TriggerIfExists(string triggerName)
    {
        if (animator == null) return;

        foreach (var param in animator.parameters)
        {
            if (param.name == triggerName && param.type == AnimatorControllerParameterType.Trigger)
            {
                animator.SetTrigger(triggerName);
                return;
            }
        }
    }

    private void SetBoolIfExists(string boolName, bool value)
    {
        if (animator == null) return;

        foreach (var param in animator.parameters)
        {
            if (param.name == boolName && param.type == AnimatorControllerParameterType.Bool)
            {
                animator.SetBool(boolName, value);
                return;
            }
        }
    }

    private System.Collections.IEnumerator ResetAttackAnimation(float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayIdleIfExists();
    }

    private System.Collections.IEnumerator ResetHitAnimation(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (health > 0)
        {
            PlayIdleIfExists();
        }
    }

    private void PlayIdleIfExists()
    {
        if (animator == null)
            return;

        int idleHash = Animator.StringToHash("Idle");
        if (animator.HasState(0, idleHash))
        {
            animator.Play(idleHash, 0, 0f);
            return;
        }

        int altIdleHash = Animator.StringToHash("Dog_Idle");
        if (animator.HasState(0, altIdleHash))
        {
            animator.Play(altIdleHash, 0, 0f);
        }
    }
}
