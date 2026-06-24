using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 12f;
    public float groundCheckDistance = 0.5f;

    [Header("Dash/Dodge")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    public KeyCode dashKey = KeyCode.LeftShift;
    
    [Header("Stamina System")]
    public float maxStamina = 100f;
    public float dashStaminaCost = 25f;
    public float staminaRegenRate = 20f; // Stamina ต่อวินาที
    
    [Header("Combat")]
    public int attackDamage = 10;
    public float attackRange = 1.5f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyLayer;
    public Transform attackPoint;
    public bool logAttackMissWarnings = false;
    
    [Header("Jump Attack")]
    public float jumpAttackDamage = 15f; // ดาเมจมากกว่าปกติ
    public float jumpAttackCooldown = 0.8f;
    
    [Header("Wall Slide")]
    public LayerMask wallLayer; // ตั้งเป็น "Wall" Layer
    public float wallSlideSpeed = 2f; // ความเร็วตกขณะเกาะกำแพง
    public float wallJumpForce = 10f; // แรงกระโดดออกจากกำแพง
    public float wallJumpDirection = 1f; // ทิศทางกระโดดออก (แนวนอน)
    public float wallCheckDistance = 0.6f; // ระยะตรวจจับกำแพง
    public float wallContactGraceTime = 0.08f; // กันสถานะเกาะกำแพงกระพริบ
    public float wallSlideMinFallSpeed = 0.2f; // ต้องตกเร็วพอถึงจะเริ่มเกาะกำแพง
    public float wallSlideAttachVelocityThreshold = 0.15f; // เริ่มเกาะได้ตั้งแต่ช่วงใกล้จุดสูงสุดของการกระโดด
    public float groundedGraceTime = 0.08f; // กันสถานะหลุดพื้น 1-2 เฟรม
    public float wallSideSwitchThreshold = 0.08f; // กันสลับซ้าย-ขวารัวในช่องแคบ
    public float wallJumpReattachDelay = 0.12f; // กันเด้งกลับเกาะผนังทันทีหลัง Wall Jump
    public float wallJumpInputLockDuration = 0.12f; // ล็อกการหัน/บังคับแนวนอนชั่วคราวหลัง Wall Jump
    public float wallDetachInputLockDuration = 0.12f; // ล็อกแนวนอนชั่วคราวหลังหลุด Wall Slide
    public float wallSlideHorizontalDamping = 28f; // ยิ่งมากยิ่งหยุดแกน X เร็วขึ้นตอนเกาะกำแพง
    public float wallSlideSnapSpeed = 20f; // ความเร็ว lerp ตอนจัดตำแหน่งให้แนบผนัง
    
    [Header("Inventory")]
    public KeyCode inventoryKey = KeyCode.I;
    
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Inventory inventory;
    private Collider2D playerCollider;
    private bool isGrounded = false;
    private float inputX = 0f;
    
    // Combat variables
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    
    // Jump Attack variables
    private bool isJumpAttacking = false;
    private float lastJumpAttackTime = -999f;
    
    // Wall Slide variables
    private bool isWallSliding = false;
    private bool isTouchingWall = false;
    private float wallContactTimer = 0f;
    private int currentWallSide = 0; // -1 = ผนังซ้าย, 1 = ผนังขวา
    private int lastStableWallSide = 0; // ฝั่งกำแพงล่าสุดที่จับได้แบบไม่กำกวม
    private float groundedTimer = 0f;
    private float wallJumpLockTimer = 0f;
    private float wallJumpInputLockTimer = 0f;
    private float wallDetachInputLockTimer = 0f;
    
    // Dash variables (isDashing ถูกย้ายไปด้านบนแล้ว)
    private float dashTimer = 0f;
    private float lastDashTime = -999f;
    private Vector2 dashDirection;
    
    // Stamina variables
    public float currentStamina; // Public เพื่อให้ UI เข้าถึงได้
    private int supportAttackBonus = 0;
    private float supportStaminaRegenMultiplier = 1f;
    
    // Knockback control (ถูก PlayerHealth ควบคุม)
    [HideInInspector] public bool isKnockedBack = false;
    [HideInInspector] public bool isDashing = false; // Public เพื่อให้ PlayerHealth เข้าถึงได้

    [HideInInspector] public bool canMove = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();
        
        // เริ่มต้น Stamina เต็ม
        currentStamina = maxStamina;
        inventory = GetComponent<Inventory>();
        
        // ถ้าไม่มี Inventory component ให้เพิ่มอัตโนมัติ
        if (inventory == null)
        {
            inventory = gameObject.AddComponent<Inventory>();
            Debug.Log("Inventory component added to Player");
        }
        
        // ป้องกันให้ตัวละครไม่หมุน
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        // ฟื้น Stamina เมื่อไม่ได้ Dash
        if (!isDashing && currentStamina < maxStamina)
        {
            currentStamina += GetCurrentStaminaRegenRate() * Time.deltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina);
        }

        // ── เพิ่มตรงนี้ ──────────────────────────────────────
        if (!canMove)
        {
            // หยุด velocity แนวนอน แต่ยังให้ gravity ทำงาน
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            UpdateAnimator(); // ให้ animation Idle ทำงานต่อ
            return;
        }
        // ─────────────────────────────────────────────────────

        if (wallJumpLockTimer > 0f)
        {
            wallJumpLockTimer -= Time.deltaTime;
        }

        if (wallJumpInputLockTimer > 0f)
        {
            wallJumpInputLockTimer -= Time.deltaTime;
        }

        if (wallDetachInputLockTimer > 0f)
        {
            wallDetachInputLockTimer -= Time.deltaTime;
        }
        
        // ตรวจสอบการกด Dash (Shift) - ห้าม Dash ตอนโจมตีหรือโดน knockback และต้องมี Stamina พอ
        if (Input.GetKeyDown(dashKey) && !isDashing && !isAttacking && !isKnockedBack)
        {
            if (Time.time >= lastDashTime + dashCooldown && currentStamina >= dashStaminaCost)
            {
                StartDash();
            }
            else if (currentStamina < dashStaminaCost)
            {
                Debug.Log("⚠️ Stamina ไม่พอ! ต้องมีอย่างน้อย " + dashStaminaCost);
            }
        }
        
        // ถ้ากำลัง Dash อยู่
        if (isDashing)
        {
            dashTimer += Time.deltaTime;
            rb.linearVelocity = dashDirection * dashSpeed;
            
            if (dashTimer >= dashDuration)
            {
                EndDash();
            }
            
            // อัปเดต Animator ขณะ Dash
            UpdateAnimator();
            return; // ไม่ทำอย่างอื่นตอน Dash
        }
        
        // ห้ามเคลื่อนที่ตอนโจมตี, โดน knockback, หรือเกาะกำแพง
        if (!isAttacking && !isKnockedBack && !isWallSliding)
        {
            // ใช้ Input Manager แบบเก่า (ไม่มีปัญหา API Updater)
            float rawHorizontalInput = Input.GetAxisRaw("Horizontal");
            inputX = rawHorizontalInput;

            // ล็อก A/D เฉพาะตอนเกาะกำแพงจริง หรือช่วงล็อกหลังหลุดกำแพง
            // (ไม่ล็อกทันทีตอนเพิ่งแตะกำแพง เพื่อลดอาการชงักก่อนเข้า Wall Slide)
            if (!isGrounded && (isWallSliding || wallDetachInputLockTimer > 0f))
            {
                inputX = 0f;
                rawHorizontalInput = 0f;

                float dampedX = Mathf.MoveTowards(rb.linearVelocity.x, 0f, wallSlideHorizontalDamping * Time.deltaTime);
                rb.linearVelocity = new Vector2(dampedX, rb.linearVelocity.y);
            }

            // หลัง Wall Jump ล็อกการคุมแกน X/การหันหน้าชั่วคราว เพื่อกันเด้งกลับด้านจากปุ่มค้าง
            if (wallJumpInputLockTimer > 0f)
            {
                if (Mathf.Abs(rb.linearVelocity.x) > 0.05f)
                    inputX = Mathf.Sign(rb.linearVelocity.x);
                else
                    inputX = 0f;
            }
            else
            {
                rb.linearVelocity = new Vector2(inputX * speed, rb.linearVelocity.y);
            }

            // เดินปกติให้หันตามปุ่มที่กด แม้กำลังชนกำแพง (ยกเว้นช่วงล็อกจาก Wall Jump ตอนยังลอยอยู่)
            bool canUpdateFacingFromInput = wallJumpInputLockTimer <= 0f || isGrounded;
            if (canUpdateFacingFromInput)
            {
                if (rawHorizontalInput < 0)
                    spriteRenderer.flipX = true;
                else if (rawHorizontalInput > 0)
                    spriteRenderer.flipX = false;
            }
        }
        else if ((isAttacking || isWallSliding) && !isKnockedBack)
        {
            // หยุดเคลื่อนที่แนวนอนตอนโจมตีหรือเกาะกำแพง (แต่ไม่หยุดตอน knockback)
            inputX = 0; // Reset input เพื่อไม่ให้ animation สับสน
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        // ถ้า isKnockedBack = true ให้ PlayerHealth ควบคุม velocity

        // ตรวจสอบการอยู่บนพื้น
        CheckGrounded();
        
        // ตรวจสอบการสัมผัสกำแพง (Wall Slide)
        CheckWallSlide();

        bool canUseCombatInput = !InventoryUI.IsAnyInventoryOpen && !SimpleWorldMapUI.IsMapOpen && Time.timeScale > 0f;

        // ระบบโจมตี - กด J หรือ Mouse0 (ห้ามโจมตีตอนโดน knockback)
        if ((Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0)) && canUseCombatInput && !isAttacking && !isKnockedBack)
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                Attack();
            }
        }
        
        // Jump Attack - กดโจมตีขณะอยู่ในอากาศ (ไม่ใช่ Wall Slide)
        if ((Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0)) && canUseCombatInput && !isGrounded && !isJumpAttacking && !isWallSliding && !isKnockedBack)
        {
            if (Time.time >= lastJumpAttackTime + jumpAttackCooldown)
            {
                JumpAttack();
            }
        }

        // อัปเดต Animator
        UpdateAnimator();

        // กระโดดเฉพาะตอนอยู่บนพื้น (ห้ามกระโดดตอนโดน knockback)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isAttacking && !isKnockedBack)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            
            // เล่นเสียง Jump
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayJumpSFX();
            
            // Tutorial: บันทึกว่ากระโดดแล้ว
            if (TutorialManager.Instance != null)
                TutorialManager.Instance.MarkActionCompleted("HasJumped");
        }
        
        // Wall Jump - กด Space ขณะเกาะกำแพง
        if (Input.GetKeyDown(KeyCode.Space) && isWallSliding)
        {
            WallJump();
        }
        
        // UI จะจัดการเปิด/ปิดกระเป๋าเอง (ดูที่ InventoryUI.cs)
    }

    void UpdateAnimator()
    {
        // ป้องกัน error ถ้าไม่มี Animator
        if (animator == null) return;
        
        // ถ้ากำลัง Dash หรือ Jump Attack ไม่ต้องทำอะไร
        if (isDashing || isJumpAttacking)
        {
            return; // ไม่ต้องอัปเดต animation อื่น
        }
        
        // Wall Slide มี priority สูง
        if (isWallSliding)
        {
            Debug.Log($"🎬 UpdateAnimator: isWallSliding = TRUE, velocity.y = {rb.linearVelocity.y}");
            animator.SetBool("IsWallSliding", true);
            animator.SetBool("IsJumping", false);
            animator.SetBool("IsFalling", false);
            animator.SetBool("IsMoving", false);
            return;
        }
        else
        {
            animator.SetBool("IsWallSliding", false);
        }
        
        // อัปเดต animation ปกติ
        
        // อัปเดต animation แม้ตอนโจมตี (เพื่อให้กลับ Idle ได้)
        if (isGrounded)
        {
            // อยู่บนพื้น
            animator.SetBool("IsMoving", !isAttacking && inputX != 0);
            animator.SetBool("IsJumping", false);
            animator.SetBool("IsFalling", false);
        }
        else
        {
            // ลอยตัว
            animator.SetBool("IsMoving", false);
            
            if (rb.linearVelocity.y > 0)
            {
                // กำลังกระโดด/ขึ้น
                animator.SetBool("IsJumping", true);
                animator.SetBool("IsFalling", false);
            }
            else if (rb.linearVelocity.y < 0)
            {
                // กำลังตก/ลง
                animator.SetBool("IsJumping", false);
                animator.SetBool("IsFalling", true);
            }
        }
    }

    void Attack()
    {
        // เล่นเสียง Attack
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayAttackSFX();
        
        // Camera Shake เบา
        CameraShake.ShakeLight();
        
        // Tutorial: บันทึกว่าโจมตีแล้ว
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.MarkActionCompleted("HasAttacked");
            
        isAttacking = true;
        lastAttackTime = Time.time;
        
        Debug.Log("=== ATTACK TRIGGERED ===");
        
        // เล่น Attack Animation (ใช้ Bool แทน Trigger เพื่อควบคุมง่าย)
        if (animator != null)
        {
            // ลองใช้ Bool "IsAttacking" ก่อน
            bool hasIsAttacking = false;
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "IsAttacking" && param.type == AnimatorControllerParameterType.Bool)
                {
                    animator.SetBool("IsAttacking", true);
                    hasIsAttacking = true;
                    Debug.Log("Set IsAttacking = true");
                    break;
                }
            }
            
            // ถ้าไม่มี Bool ให้ลอง Trigger
            if (!hasIsAttacking)
            {
                foreach (AnimatorControllerParameter param in animator.parameters)
                {
                    if (param.name == "Attack" && param.type == AnimatorControllerParameterType.Trigger)
                    {
                        animator.SetTrigger("Attack");
                        Debug.Log("Attack trigger activated");
                        break;
                    }
                }
            }
        }
        else
        {
            Debug.LogWarning("No Animator component found on Player");
        }
        
        // เรียก method เพื่อสร้าง damage
        Invoke("DealDamage", 0.2f);
        Invoke("AttackComplete", 0.4f); // ลดเวลาเหลือ 0.4 วิ
    }

    void DealDamage()
    {
        Debug.Log("--- DealDamage called ---");
        
        // หาทิศทางการโจมตี
        Vector2 attackPosition = attackPoint != null ? attackPoint.position : transform.position;
        Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        
        Debug.Log($"Attack Position: {attackPosition}, Direction: {direction}, Range: {attackRange}");
        
        // วาด Gizmo เพื่อ debug (จะเห็นใน Scene View)
        Debug.DrawRay(attackPosition, direction * attackRange, Color.red, 2f);
        
        // หา collider เฉพาะด้านหน้าในรูปแบบ Box
        // เพิ่มความสูง hitbox เพื่อให้ตีโดนวัตถุเตี้ย ๆ บนพื้น (เช่นกล่อง/แตกได้) ได้เสถียรขึ้น
        float boxHeight = playerCollider != null ? playerCollider.bounds.size.y * 0.75f : 1f;
        Vector2 boxSize = new Vector2(attackRange, boxHeight);
        Vector2 boxOffset = direction * (attackRange * 0.55f); // ขยับไปข้างหน้า
        float centerY = playerCollider != null ? playerCollider.bounds.center.y : attackPosition.y;
        Vector2 boxCenter = new Vector2(attackPosition.x, centerY) + boxOffset;
        Collider2D[] allHits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f);
        Debug.Log($"AttackBox Center: {boxCenter}, Size: {boxSize}, Found {allHits.Length} colliders");

        // วาด Gizmo ใน Game View (แสดง hitbox จริง)
        #if UNITY_EDITOR
        Debug.DrawLine(boxCenter + new Vector2(-boxSize.x/2, -boxSize.y/2), boxCenter + new Vector2(boxSize.x/2, -boxSize.y/2), Color.magenta, 0.5f);
        Debug.DrawLine(boxCenter + new Vector2(boxSize.x/2, -boxSize.y/2), boxCenter + new Vector2(boxSize.x/2, boxSize.y/2), Color.magenta, 0.5f);
        Debug.DrawLine(boxCenter + new Vector2(boxSize.x/2, boxSize.y/2), boxCenter + new Vector2(-boxSize.x/2, boxSize.y/2), Color.magenta, 0.5f);
        Debug.DrawLine(boxCenter + new Vector2(-boxSize.x/2, boxSize.y/2), boxCenter + new Vector2(-boxSize.x/2, -boxSize.y/2), Color.magenta, 0.5f);
        #endif
        
        int hitCount = 0;
        foreach (Collider2D col in allHits)
        {
            // ข้าม player เอง
            if (col.gameObject == gameObject) continue;
            
            Debug.Log($"Checking: {col.gameObject.name} (Layer: {LayerMask.LayerToName(col.gameObject.layer)})");
            
            // รองรับ collider อยู่คนละชั้นกับ script (parent/child)
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy == null) enemy = col.GetComponentInParent<Enemy>();
            if (enemy == null) enemy = col.GetComponentInChildren<Enemy>();

            if (enemy != null)
            {
                int currentAttackDamage = GetCurrentAttackDamage();
                enemy.TakeDamage(currentAttackDamage);
                hitCount++;
                Debug.Log($"✓ HIT ENEMY: {col.gameObject.name} - Damage: {currentAttackDamage}");
                continue;
            }

            BreakableObject breakable = col.GetComponent<BreakableObject>();
            if (breakable == null) breakable = col.GetComponentInParent<BreakableObject>();
            if (breakable == null) breakable = col.GetComponentInChildren<BreakableObject>();

            if (breakable != null)
            {
                int currentAttackDamage = GetCurrentAttackDamage();
                breakable.TakeDamage(currentAttackDamage);
                hitCount++;
                Debug.Log($"✓ HIT BREAKABLE: {col.gameObject.name} - Damage: {currentAttackDamage}");
                continue;
            }

            BossController boss = col.GetComponent<BossController>();
            if (boss == null) boss = col.GetComponentInParent<BossController>();
            if (boss == null) boss = col.GetComponentInChildren<BossController>();

            if (boss != null)
            {
                int currentAttackDamage = GetCurrentAttackDamage();
                boss.TakeDamage(currentAttackDamage);
                hitCount++;
                Debug.Log($"✓ HIT BOSS: {col.gameObject.name} - Damage: {currentAttackDamage}");
            }
            else
            {
                // ส่ง message ไปที่ object (สำหรับ object ที่มี method TakeDamage แต่ไม่ใช่ Enemy class)
                col.SendMessage("TakeDamage", GetCurrentAttackDamage(), SendMessageOptions.DontRequireReceiver);
            }
        }
        
        if (hitCount == 0 && logAttackMissWarnings)
        {
            Debug.LogWarning("No valid damage target hit. Check attack range and target colliders.");
        }
    }

    void AttackComplete()
    {
        isAttacking = false;
        Debug.Log("Attack complete - Resetting animator");
        
        // Force reset animator state กลับไป Idle
        if (animator != null)
        {
            // ปิด IsAttacking
            if (HasAnimatorBool("IsAttacking"))
                animator.SetBool("IsAttacking", false);
            
            // Reset attack trigger (ถ้ามี)
            if (HasAnimatorTrigger("Attack"))
                animator.ResetTrigger("Attack");
            
            // Force กลับ Idle
            if (HasAnimatorBool("IsMoving")) animator.SetBool("IsMoving", false);
            if (HasAnimatorBool("IsJumping")) animator.SetBool("IsJumping", false);
            if (HasAnimatorBool("IsFalling")) animator.SetBool("IsFalling", false);
            
            // Try different idle state names
            try
            {
                animator.Play("Idle", 0, 0f);
            }
            catch
            {
                try
                {
                    animator.Play("Player_Idle", 0, 0f);
                }
                catch
                {
                    Debug.LogWarning("Could not find Idle animation state - check Animator Controller");
                }
            }
        }
    }

    bool HasAnimatorTrigger(string triggerName)
    {
        if (animator == null) return false;
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == triggerName && param.type == AnimatorControllerParameterType.Trigger)
                return true;
        }
        return false;
    }

    bool HasAnimatorBool(string boolName)
    {
        if (animator == null) return false;
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == boolName && param.type == AnimatorControllerParameterType.Bool)
                return true;
        }
        return false;
    }

    void CheckGrounded()
    {
        // ส่ง Raycast ลงเพื่อตรวจสอบพื้น
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundCheckDistance
        );

        // ถ้าชนอะไรที่ไม่ใช่ตัวเอง ให้ถือว่าอยู่บนพื้น
        if (hit.collider != null && hit.collider.gameObject != gameObject)
        {
            groundedTimer = groundedGraceTime;
        }
        else
        {
            groundedTimer -= Time.deltaTime;
        }

        isGrounded = groundedTimer > 0f;

    }
    
    /// <summary>
    /// เริ่ม Dash
    /// </summary>
    void StartDash()
    {
        // เล่นเสียง Dash
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDashSFX();
        
        // Tutorial: บันทึกว่า Dash แล้ว
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.MarkActionCompleted("HasDashed");
            
        isDashing = true;
        dashTimer = 0f;
        lastDashTime = Time.time;
        
        // ใช้ Stamina
        currentStamina -= dashStaminaCost;
        currentStamina = Mathf.Max(currentStamina, 0f);
        
        Debug.Log($"🏃 Dash Started! isDashing={isDashing}, Stamina={currentStamina:F0}");
        
        // เล่น Dash Animation (เหมือนท่าโจมตี)
        if (animator != null)
        {
            // ลอง SetTrigger ก่อน (ถ้ามี Dash Trigger)
            bool hasDashTrigger = false;
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "Dash" && param.type == AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger("Dash");
                    Debug.Log("⚡ Dash trigger activated!");
                    hasDashTrigger = true;
                    break;
                }
            }
            
            // ถ้าไม่มี Trigger ให้ใช้ Bool IsDashing
            if (!hasDashTrigger)
            {
                animator.SetBool("IsDashing", true);
                Debug.Log("⚡ IsDashing bool set to true");
            }
        }
        else
        {
            Debug.LogWarning("No Animator found on Player");
        }
        
        // กำหนดทิศทาง Dash
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        // ถ้าไม่กดปุ่มทิศทาง ให้ Dash ไปทางที่หันหน้าอยู่
        if (horizontal == 0 && vertical == 0)
        {
            horizontal = spriteRenderer.flipX ? -1 : 1;
        }
        
        dashDirection = new Vector2(horizontal, vertical).normalized;
        
        // ถ้า dashDirection เป็น zero (ไม่ควรเกิด) ให้ Dash ไปขวา
        if (dashDirection == Vector2.zero)
        {
            dashDirection = Vector2.right;
        }
        
        Debug.Log($"🏃 Dash started! Direction: {dashDirection}");
    }
    
    /// <summary>
    /// สิ้นสุด Dash
    /// </summary>
    void EndDash()
    {
        isDashing = false;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.5f, rb.linearVelocity.y); // ลดความเร็วลงนิดหน่อย
        
        Debug.Log($"🛑 Dash Ended! isDashing={isDashing}");
        
        // รีเซ็ต Animation - บังคับกลับ Idle
        if (animator != null)
        {
            animator.SetBool("IsDashing", false);
            
            // บังคับเล่น Idle ทันทีเพื่อหยุด Dash animation
            try
            {
                animator.Play("Idle", 0, 0f);
                Debug.Log("✅ Forced back to Idle animation");
            }
            catch
            {
                Debug.Log("✅ Animator: IsDashing set to false");
            }
        }
    }
    
    /// <summary>
    /// ตรวจสอบว่า Dash พร้อมใช้หรือยัง (สำหรับ UI)
    /// </summary>
    public bool IsDashReady()
    {
        return Time.time >= lastDashTime + dashCooldown;
    }
    
    /// <summary>
    /// ดึง Cooldown ที่เหลือ (สำหรับ UI)
    /// </summary>
    public float GetDashCooldownRemaining()
    {
        float remaining = dashCooldown - (Time.time - lastDashTime);
        return Mathf.Max(0, remaining);
    }

    public int GetCurrentAttackDamage()
    {
        return Mathf.Max(0, attackDamage + supportAttackBonus);
    }

    public float GetCurrentJumpAttackDamage()
    {
        return Mathf.Max(0f, jumpAttackDamage + supportAttackBonus);
    }

    public float GetCurrentStaminaRegenRate()
    {
        return Mathf.Max(0f, staminaRegenRate * supportStaminaRegenMultiplier);
    }

    public void SetSupportAttackBonus(int bonus)
    {
        supportAttackBonus = Mathf.Max(0, bonus);
    }

    public void SetSupportStaminaRegenMultiplier(float multiplier)
    {
        supportStaminaRegenMultiplier = Mathf.Max(1f, multiplier);
    }
    
    /// <summary>
    /// กระโดดตี
    /// </summary>
    void JumpAttack()
    {
        isJumpAttacking = true;
        lastJumpAttackTime = Time.time;
        
        Debug.Log("🗡️ Jump Attack!");
        
        // เล่น Animation
        if (animator != null)
        {
            animator.SetBool("IsJumpAttacking", true);
            
            // ลอง Trigger (Optional)
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "JumpAttack" && param.type == AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger("JumpAttack");
                    break;
                }
            }
        }
        
        // เล่นเสียง
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayAttackSFX();
        
        // Tutorial: บันทึกว่าใช้ Jump Attack แล้ว
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.MarkActionCompleted("HasJumpAttacked");
        
        // ทำดาเมจ
        Invoke("DealJumpAttackDamage", 0.1f);
        Invoke("JumpAttackComplete", 0.5f);
    }
    
    void DealJumpAttackDamage()
    {
        Debug.Log("--- Jump Attack Damage ---");
        
        Vector2 attackPosition = attackPoint != null ? attackPoint.position : transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPosition, attackRange);
        
        int enemiesHit = 0;
        foreach (Collider2D col in hits)
        {
            if (col.gameObject == gameObject) continue;
            
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                float currentJumpAttackDamage = GetCurrentJumpAttackDamage();
                enemy.TakeDamage((int)currentJumpAttackDamage);
                enemiesHit++;
                Debug.Log($"✓ Jump Attack HIT: {col.gameObject.name} - Damage: {currentJumpAttackDamage}");
            }
            else
            {
                col.SendMessage("TakeDamage", (int)GetCurrentJumpAttackDamage(), SendMessageOptions.DontRequireReceiver);
            }
        }
        
        if (enemiesHit == 0)
        {
            Debug.LogWarning("Jump Attack: No enemies hit!");
        }
    }
    
    void JumpAttackComplete()
    {
        isJumpAttacking = false;
        Debug.Log("Jump Attack complete");
        
        if (animator != null)
        {
            animator.SetBool("IsJumpAttacking", false);
        }
    }
    
    /// <summary>
    /// ตรวจสอบและจัดการ Wall Slide
    /// </summary>
    void CheckWallSlide()
    {
        // ตรวจจับกำแพงทั้งซ้าย/ขวาแบบไม่ขึ้นกับทิศที่หัน
        RaycastHit2D leftHit;
        RaycastHit2D rightHit;
        bool touchingBothWalls = false;

        if (playerCollider != null)
        {
            Bounds bounds = playerCollider.bounds;
            float skin = 0.02f;
            Vector2 leftOrigin = new Vector2(bounds.min.x + skin, bounds.center.y);
            Vector2 rightOrigin = new Vector2(bounds.max.x - skin, bounds.center.y);
            float castDistance = Mathf.Max(0.01f, wallCheckDistance + skin);

            leftHit = Physics2D.Raycast(leftOrigin, Vector2.left, castDistance, wallLayer);
            rightHit = Physics2D.Raycast(rightOrigin, Vector2.right, castDistance, wallLayer);
        }
        else
        {
            leftHit = Physics2D.Raycast(transform.position, Vector2.left, wallCheckDistance, wallLayer);
            rightHit = Physics2D.Raycast(transform.position, Vector2.right, wallCheckDistance, wallLayer);
        }

        bool touchLeft = leftHit.collider != null;
        bool touchRight = rightHit.collider != null;
        bool hasWallContact = touchLeft || touchRight;
        touchingBothWalls = touchLeft && touchRight;

        if (hasWallContact && wallJumpLockTimer <= 0f)
        {
            wallContactTimer = wallContactGraceTime;

            if (touchingBothWalls)
            {
                // ถ้าแตะทั้งสองฝั่ง ให้ยึดฝั่งเดิมไว้ก่อน เพื่อลดการสลับผนังรัวในช่องแคบ
                float tightSpaceInput = Input.GetAxisRaw("Horizontal");
                if (Mathf.Abs(tightSpaceInput) > 0.01f)
                {
                    currentWallSide = tightSpaceInput > 0f ? 1 : -1;
                }
                else if (currentWallSide == 0)
                {
                    currentWallSide = lastStableWallSide != 0
                        ? lastStableWallSide
                        : (spriteRenderer != null && spriteRenderer.flipX ? -1 : 1);
                }

                if (currentWallSide == -1)
                {
                    if (rightHit.distance + wallSideSwitchThreshold < leftHit.distance)
                    {
                        currentWallSide = 1;
                    }
                }
                else if (currentWallSide == 1)
                {
                    if (leftHit.distance + wallSideSwitchThreshold < rightHit.distance)
                    {
                        currentWallSide = -1;
                    }
                }
                else
                {
                    // กรณีเพิ่งเริ่มแตะกำแพง เลือกผนังที่ใกล้กว่า
                    currentWallSide = leftHit.distance <= rightHit.distance ? -1 : 1;
                }
            }
            else
            {
                currentWallSide = touchRight ? 1 : -1;
                lastStableWallSide = currentWallSide;
            }
        }
        else
        {
            wallContactTimer -= Time.deltaTime;
            if (wallContactTimer <= 0f)
            {
                currentWallSide = 0;
            }
        }

        isTouchingWall = wallContactTimer > 0f;
        RaycastHit2D wallHit = currentWallSide == 1 ? rightHit : leftHit;
        
        // Debug: แสดงค่าทุกตัว (เฉพาะตอนไม่อยู่บนพื้น)
        if (!isGrounded && Time.frameCount % 30 == 0) // แสดงทุกๆ 30 frames
        {
            Debug.Log($"🔍 Wall Check: Touch={isTouchingWall}, Vel.y={rb.linearVelocity.y:F2}, Grounded={isGrounded}, Dash={isDashing}, JumpAtk={isJumpAttacking}, WallLayer={wallLayer.value}");
            if (wallHit.collider != null)
            {
                Debug.Log($"✅ Hit wall: {wallHit.collider.gameObject.name}, Layer: {LayerMask.LayerToName(wallHit.collider.gameObject.layer)}");
            }
        }
        
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");
        bool canAttachByVerticalSpeed = rb.linearVelocity.y <= wallSlideAttachVelocityThreshold;
        bool movingTowardWall = (currentWallSide == 1 && horizontalInput > 0f) || (currentWallSide == -1 && horizontalInput < 0f);
        bool neutralInput = Mathf.Abs(horizontalInput) < 0.01f;
        bool verticalOnlyInput = neutralInput && verticalInput > 0.01f;
        bool allowNeutralAttach = neutralInput;
        // ถ้าเกาะอยู่แล้ว ไม่สนใจ A/D (ป้องกัน A/D หลุดจากกำแพง)
        bool canAttachToWall = isWallSliding || movingTowardWall || allowNeutralAttach;

        // ในช่องแคบที่แตะ 2 ผนังพร้อมกัน: ต้องมี input แนวนอนเลือกฝั่งชัดเจนเท่านั้น
        if (touchingBothWalls && !isWallSliding)
        {
            bool hasHorizontalChoice = Mathf.Abs(horizontalInput) > 0.01f;
            canAttachToWall = hasHorizontalChoice && movingTowardWall;

            // ถ้ากด W อย่างเดียวในช่องแคบ ไม่ให้เกาะเพื่อลดอาการเลือกฝั่งผิด
            if (verticalOnlyInput)
            {
                canAttachToWall = false;
            }
        }

        // เงื่อนไข Wall Slide:
        // 1. กำลังสัมผัสกำแพง
        // 2. กำลังตกเร็วพอ (กันเดินชนกำแพงแล้วติด)
        // 3. ไม่อยู่บนพื้น
        // 4. ไม่กำลัง Dash หรือ Jump Attack
        // 5. กดเข้าหาผนังหรือไม่กดทิศทาง
        if (isTouchingWall && canAttachByVerticalSpeed && !isGrounded && !isDashing && !isJumpAttacking && canAttachToWall)
        {
            // ตอนเกาะกำแพงให้หันตามฝั่งกำแพงแบบชัดเจน
            if (spriteRenderer != null && currentWallSide != 0)
            {
                spriteRenderer.flipX = currentWallSide < 0;
            }

            if (!isWallSliding)
            {
                // เริ่ม Wall Slide
                isWallSliding = true;
                
                if (animator != null)
                {
                    // ตรวจสอบว่ามี Parameter "IsWallSliding" หรือไม่
                    bool hasParameter = false;
                    foreach (AnimatorControllerParameter param in animator.parameters)
                    {
                        if (param.name == "IsWallSliding")
                        {
                            hasParameter = true;
                            break;
                        }
                    }
                    
                    if (hasParameter)
                    {
                        animator.SetBool("IsWallSliding", true);
                        Debug.Log("✅ Set IsWallSliding = true (Parameter exists)");
                    }
                    else
                    {
                        Debug.LogError("❌ Animator Parameter 'IsWallSliding' NOT FOUND! Please add it in Animator Controller.");
                    }
                }
                
                Debug.Log("🧗 Wall Slide Start");
                
                // Tutorial: บันทึกว่าใช้ Wall Slide แล้ว
                if (TutorialManager.Instance != null)
                    TutorialManager.Instance.MarkActionCompleted("HasWallSlided");
            }
            
            // ชะลอความเร็วตกและหน่วงแกน X แบบนุ่มนวล
            float smoothX = Mathf.MoveTowards(rb.linearVelocity.x, 0f, wallSlideHorizontalDamping * Time.deltaTime);
            float smoothY = Mathf.MoveTowards(rb.linearVelocity.y, -wallSlideSpeed, wallSlideHorizontalDamping * Time.deltaTime);
            rb.linearVelocity = new Vector2(smoothX, smoothY);

            // จัดตำแหน่งให้แนบผนังจริง ลดอาการมีช่องว่างระหว่างตัวกับกำแพง
            if (playerCollider != null && wallHit.collider != null && !touchingBothWalls)
            {
                float halfWidth = playerCollider.bounds.extents.x;
                float skinWidth = 0.01f;
                float targetX = currentWallSide == 1
                    ? wallHit.point.x - halfWidth - skinWidth
                    : wallHit.point.x + halfWidth + skinWidth;

                float blend = 1f - Mathf.Exp(-wallSlideSnapSpeed * Time.deltaTime);
                float smoothSnapX = Mathf.Lerp(rb.position.x, targetX, blend);
                rb.position = new Vector2(smoothSnapX, rb.position.y);
            }
        }
        else
        {
            if (isWallSliding)
            {
                // หยุด Wall Slide
                isWallSliding = false;
                wallDetachInputLockTimer = wallDetachInputLockDuration;
                
                if (animator != null)
                    animator.SetBool("IsWallSliding", false);
                
                Debug.Log("🧗 Wall Slide End");
            }
        }
    }
    
    /// <summary>
    /// กระโดดออกจากกำแพง
    /// </summary>
    void WallJump()
    {
        isWallSliding = false;
        wallJumpLockTimer = wallJumpReattachDelay;
        wallJumpInputLockTimer = wallJumpInputLockDuration;
        wallContactTimer = 0f;
        isTouchingWall = false;
        
        if (animator != null)
            animator.SetBool("IsWallSliding", false);
        
        // กระโดดไปทางตรงข้ามกับกำแพงที่เกาะอยู่
        int wallSideForJump = currentWallSide != 0 ? currentWallSide : lastStableWallSide;
        int jumpAwayDirection = wallSideForJump != 0 ? -wallSideForJump : (spriteRenderer.flipX ? 1 : -1);
        float jumpDirectionX = jumpAwayDirection * wallJumpDirection;
        rb.linearVelocity = new Vector2(jumpDirectionX * speed, wallJumpForce);
        currentWallSide = 0;
        
        // หันหน้าตามทิศที่กระโดดจริง (กันหันผิดด้าน)
        if (jumpDirectionX < 0)
            spriteRenderer.flipX = true;
        else if (jumpDirectionX > 0)
            spriteRenderer.flipX = false;
        
        // เล่นเสียง Jump
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayJumpSFX();
        
        // Tutorial: บันทึกว่าใช้ Wall Jump แล้ว
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.MarkActionCompleted("HasWallJumped");
        
        Debug.Log($"🧗💨 Wall Jump! Direction: {(spriteRenderer.flipX ? "Left" : "Right")}");
    }
    
    // วาด Attack Range ใน Scene View
    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        
        // วงกลมแสดง attack range
        Vector2 attackPosition = attackPoint != null ? attackPoint.position : transform.position;
        
        Gizmos.color = isAttacking ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(attackPosition, attackRange);
        
        // เส้นแสดงทิศทางโจมตี
        Vector2 direction = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(attackPosition, attackPosition + direction * attackRange);
        
        // เส้นแสดง Wall Check Distance
        Gizmos.color = isTouchingWall ? Color.green : Color.blue;
        Vector2 wallCheckDir = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;

        if (playerCollider != null)
        {
            Bounds bounds = playerCollider.bounds;
            Vector2 castOrigin = bounds.center;
            Vector2 castSize = new Vector2(0.08f, bounds.size.y * 0.85f);
            Vector2 castCenter = castOrigin + wallCheckDir * (wallCheckDistance * 0.5f + bounds.extents.x);
            Gizmos.DrawWireCube(castCenter, castSize);
            Gizmos.DrawLine(castOrigin, castOrigin + wallCheckDir * (wallCheckDistance + bounds.extents.x));
        }
        else
        {
            Gizmos.DrawLine(transform.position, (Vector2)transform.position + wallCheckDir * wallCheckDistance);
        }
    }

    
}
