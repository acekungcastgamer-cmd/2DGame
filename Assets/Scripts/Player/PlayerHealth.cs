using UnityEngine;
using System.Collections;
using System;

public class PlayerHealth : MonoBehaviour
{
    // Event ที่เรียกเมื่อผู้เล่นตาย
    public event Action OnPlayerDeath;

    [Header("Health")]
    public int maxHealth = 100;
    public float invincibilityDuration = 1f; // ช่วงเวลาไม่โดนดาเมจซ้ำ
    
    [Header("Knockback")]
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;
    
    [Header("Visual Feedback")]
    public Color damageColor = Color.red;
    public float flashDuration = 0.1f;
    
    private int currentHealth;
    private bool isInvincible = false;
    private bool isDead = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Rigidbody2D rb;
    private Player playerScript;
    private Animator animator;
    private PlayerSupportItemController supportItemController;
    
    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        playerScript = GetComponent<Player>();
        animator = GetComponent<Animator>();
        supportItemController = GetComponent<PlayerSupportItemController>();
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        
        Debug.Log($"Player Health initialized: {currentHealth}/{maxHealth}");
    }
    
    /// <summary>
    /// ดึงค่า HP ปัจจุบัน (สำหรับ Save System)
    /// </summary>
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
    
    /// <summary>
    /// ตรวจสอบว่าตายหรือไม่ (สำหรับ Save System)
    /// </summary>
    public bool IsDead()
    {
        return isDead;
    }
    
    /// <summary>
    /// ตั้งค่า HP (สำหรับ Load System)
    /// </summary>
    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
        
        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }
        
        Debug.Log($"❤️ Health set to: {currentHealth}/{maxHealth}");
    }

    public void TakeDamage(int damage)
    {
        // ถ้าตายแล้วไม่รับดาเมจ
        if (isDead)
        {
            return;
        }
        
        // ช่วงเวลา invincible ไม่โดนดาเมจ
        if (isInvincible)
        {
            Debug.Log("Player is invincible - damage blocked!");
            return;
        }
        
        // ถ้ากำลัง Dash ไม่โดนดาเมจ
        if (playerScript != null && playerScript.isDashing)
        {
            Debug.Log("🏃 Player is dashing - damage blocked!");
            return;
        }

        if (supportItemController == null)
        {
            supportItemController = GetComponent<PlayerSupportItemController>();
        }

        if (supportItemController != null && supportItemController.TryConsumeDamageBlock())
        {
            Debug.Log("🛡️ Support item blocked incoming damage.");
            return;
        }
        
        currentHealth -= damage;
        Debug.Log($"💔 Player took {damage} damage! Health: {currentHealth}/{maxHealth}");
        
        // เล่นเสียงโดนดาเมจ
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDamageSFX();
        
        // Camera Shake
        CameraShake.ShakeMedium();
        
        // เล่น animation โดนดาเมจ
        if (animator != null && currentHealth > 0)
        {
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Hurt");
            StartCoroutine(ResetHurtAnimation());
        }
        
        // Visual feedback
        if (spriteRenderer != null)
        {
            StartCoroutine(DamageFlash());
        }
        
        // Knockback (ถ้ามี Rigidbody2D)
        if (rb != null)
        {
            StartCoroutine(ApplyKnockback());
        }
        
        // เปิด invincibility
        StartCoroutine(InvincibilityFrames());
        
        // Check ตาย
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    IEnumerator ResetHurtAnimation()
    {
        // รอให้ animation Hurt เล่นจบ (ปรับค่านี้ให้ตรงกับความยาว animation Hurt จริง)
        yield return new WaitForSeconds(0.4f);

        if (animator == null || isDead) yield break;

        // ถ้า animator ยังอยู่ใน state Hurt ให้ force กลับ Idle
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.IsName("Hurt") || state.IsTag("Hurt"))
        {
            animator.ResetTrigger("Hurt");
            animator.CrossFade("Idle", 0.1f);
        }
    }

    IEnumerator DamageFlash()
    {
        if (spriteRenderer == null) yield break;
        
        // กะพริบสีแดง
        for (int i = 0; i < 3; i++)
        {
            spriteRenderer.color = damageColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(flashDuration);
        }
    }
    
    IEnumerator ApplyKnockback()
    {
        if (playerScript != null)
        {
            playerScript.isKnockedBack = true;
        }
        
        // หาทิศทางศัตรู (ถ้าศัตรูอยู่ซ้ายให้ผลักไปขวา)
        Vector2 knockbackDirection = transform.position.x < 0 ? Vector2.right : Vector2.left;
        
        // ผลักขึ้นและไปข้างนิดนึง
        Vector2 knockback = new Vector2(knockbackDirection.x * knockbackForce, knockbackForce * 0.5f);
        rb.linearVelocity = knockback;
        
        yield return new WaitForSeconds(knockbackDuration);
        
        if (playerScript != null)
        {
            playerScript.isKnockedBack = false;
        }
    }
    
    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        Debug.Log("Invincibility started");
        
        // กะพริบโปร่งใส
        if (spriteRenderer != null)
        {
            float elapsed = 0f;
            while (elapsed < invincibilityDuration)
            {
                Color c = spriteRenderer.color;
                c.a = 0.5f;
                spriteRenderer.color = c;
                yield return new WaitForSeconds(0.1f);
                
                c.a = 1f;
                spriteRenderer.color = c;
                yield return new WaitForSeconds(0.1f);
                
                elapsed += 0.2f;
            }
            
            // คืนค่าสีปกติ
            Color finalColor = originalColor;
            finalColor.a = 1f;
            spriteRenderer.color = finalColor;
        }
        else
        {
            yield return new WaitForSeconds(invincibilityDuration);
        }
        
        isInvincible = false;
        Debug.Log("Invincibility ended");
    }

    public int GetHealth()
    {
        return currentHealth;
    }
    
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log($"💚 Player healed {amount}! Health: {currentHealth}/{maxHealth}");
        
        // เล่นเสียงฟื้นเลือด
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHealSFX();
    }

    void Die()
{
    if (isDead) return;
    
    isDead = true;
    Debug.Log("💀 Player Died!");
    
    // เรียก Event OnPlayerDeath
    OnPlayerDeath?.Invoke();

    // บันทึกสถิติการเสียชีวิต
    GameStatsTracker.ExistingInstance?.RegisterDeath();
    
    // เล่นเสียงตาย
    if (AudioManager.Instance != null)
        AudioManager.Instance.PlayDeathSFX();
    
    // Camera Shake แรง
    CameraShake.ShakeStrong();
    
    // ปิดการควบคุม
    if (playerScript != null)
    {
        playerScript.enabled = false;
    }
    
    // หยุดการเคลื่อนที่
    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
    
    // เล่น animation ตาย
    if (animator != null)
    {
        animator.SetBool("IsDead", true);
        animator.SetTrigger("Die");
    }
    
    // แสดง Game Over Screen
    if (GameOverManager.Instance != null)
    {
        Invoke("ShowGameOverScreen", 2f); // รอ 2 วิ ให้เห็น animation ตาย
    }
    else
    {
        // Fallback: Respawn แบบเดิม
        Invoke("RespawnAtCheckpoint", 2f);
    }
}

void ShowGameOverScreen()
{
    if (GameOverManager.Instance != null)
    {
        GameOverManager.Instance.ShowGameOver();
    }
}
    
    public void RespawnAtCheckpoint()
    {
        // เปิดการควบคุมกลับ
        isDead = false;

        PlayerDeathDrop deathDrop = GetComponent<PlayerDeathDrop>();
        if (deathDrop != null)
        {
            deathDrop.NotifyRespawn();
        }
        
        if (playerScript != null)
        {
            playerScript.enabled = true;
        }
        
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.zero; // หยุดการเคลื่อนที่ทั้งหมด
        }
        
        // Reset Animator state กลับไปสู่ท่า Idle
        if (animator != null)
        {
            SetAnimatorBoolIfExists("IsDead", false);
            SetAnimatorBoolIfExists("IsDashing", false);
            SetAnimatorBoolIfExists("IsWalking", false);
            SetAnimatorBoolIfExists("IsJumping", false);
            SetAnimatorBoolIfExists("IsFalling", false);
            animator.Rebind(); // Reset animator ทั้งหมด

            int idleHash = Animator.StringToHash("Idle");
            if (animator.HasState(0, idleHash))
            {
                animator.Play(idleHash, 0, 0f); // เล่นท่า Idle ทันที
            }
        }
        
        // ใช้ระบบ Respawn ของ GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RespawnAtCheckpoint();
            Debug.Log("🔄 Player respawned!");
        }
        else
        {
            // ถ้าไม่มี GameManager ให้ reload scene แทน
            RestartLevel();
        }
    }
    
    void RestartLevel()
    {
        // Reload scene ปัจจุบัน
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    private void SetAnimatorBoolIfExists(string parameterName, bool value)
    {
        if (animator == null)
            return;

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Bool && p.name == parameterName)
            {
                animator.SetBool(parameterName, value);
                return;
            }
        }
    }
    
}
