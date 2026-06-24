using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Block ที่จะเปิดทางให้เดินผ่านได้เมื่อศัตรูที่กำหนดไว้ตายครบทุกตัว
/// รองรับทั้ง Enemy Component และ BossController
/// </summary>
public class EnemyGatedBlock : MonoBehaviour
{
    [System.Serializable]
    public class EnemyEntry
    {
        [Tooltip("ใส่ได้ทั้ง GameObject หรือ Component โดยตรง")]
        public GameObject enemyObject;       // แบบที่ 1: ลาก GameObject ใส่
        public Enemy enemyComponent;         // แบบที่ 2: ลาก Enemy Component ใส่
        public BossController bossComponent; // แบบที่ 3: ลาก BossController ใส่
    }

    [Header("Enemy List")]
    [Tooltip("ใส่ศัตรูที่ต้องตายก่อนจะเดินผ่านได้")]
    public List<EnemyEntry> enemies = new List<EnemyEntry>();

    [Header("Block Settings")]
    [Tooltip("true = ทุกตัวต้องตาย, false = ตาย 1 ตัวก็ผ่านได้")]
    public bool requireAllDead = true;
    public float checkInterval = 0.5f;

    [Header("Open Position")]
    [Tooltip("เปิดใช้การขยับตำแหน่งเมื่อศัตรูตายหมด")]
    public bool moveOnOpen = true;
    [Tooltip("ระยะขยับจากตำแหน่งเดิม เช่น (0,-3) = เลื่อนลง 3 unit")]
    public Vector2 openPositionOffset = new Vector2(0f, -3f);
    [Tooltip("ความเร็วในการเคลื่อนที่")]
    public float moveSpeed = 3f;
    [Tooltip("Smooth (true) หรือ Linear (false)")]
    public bool smoothMove = true;

    [Header("Visual")]
    [Tooltip("ซ่อน Sprite เมื่อเปิด (ถ้าใช้ moveOnOpen แนะนำให้ปิด)")]
    public bool disableOnOpen = false;
    [Tooltip("เล่น Trigger 'Open' ใน Animator")]
    public bool playOpenAnimation = true;
    [Tooltip("ปิด Collider เมื่อเปิด")]
    public bool disableColliderOnOpen = true;

    [Header("Effects")]
    public GameObject openEffectPrefab;
    [Tooltip("Offset ตำแหน่ง Effect จากตัว Block (0,0 = กลาง Block)")]
    public Vector2 effectPositionOffset = new Vector2(0f, 0f);
    public AudioClip openSound;

    [Header("Debug")]
    public bool showDebugGizmos = true;

    // Components
    private Collider2D blockCollider;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private AudioSource audioSource;

    private bool isOpen = false;
    private Vector3 closedPosition;
    private Vector3 openPosition;

    // เก็บ 2 list แยกกัน
    private List<Enemy> resolvedEnemies           = new List<Enemy>();
    private List<BossController> resolvedBosses   = new List<BossController>();

    // จำนวนรวมทั้งหมด
    private int totalTargetCount => resolvedEnemies.Count + resolvedBosses.Count;

    void Start()
    {
        blockCollider  = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator       = GetComponent<Animator>();
        audioSource    = GetComponent<AudioSource>();

        closedPosition = transform.position;
        openPosition   = closedPosition + (Vector3)openPositionOffset;

        ResolveEnemyReferences();
        StartCoroutine(CheckEnemiesRoutine());
    }

    void ResolveEnemyReferences()
    {
        resolvedEnemies.Clear();
        resolvedBosses.Clear();

        foreach (var entry in enemies)
        {
            // ── แบบที่ 3: BossController โดยตรง ──
            if (entry.bossComponent != null)
            {
                resolvedBosses.Add(entry.bossComponent);
                continue;
            }

            // ── แบบที่ 2: Enemy Component โดยตรง ──
            if (entry.enemyComponent != null)
            {
                resolvedEnemies.Add(entry.enemyComponent);
                continue;
            }

            // ── แบบที่ 1: GameObject → หา Component อัตโนมัติ ──
            if (entry.enemyObject != null)
            {
                // ลอง BossController ก่อน
                BossController boss = entry.enemyObject.GetComponent<BossController>();
                if (boss != null)
                {
                    resolvedBosses.Add(boss);
                    continue;
                }

                // ลอง Enemy
                Enemy enemy = entry.enemyObject.GetComponent<Enemy>();
                if (enemy == null)
                    enemy = entry.enemyObject.GetComponentInChildren<Enemy>();

                if (enemy != null)
                {
                    resolvedEnemies.Add(enemy);
                    continue;
                }

                Debug.LogWarning($"⚠️ {gameObject.name}: ไม่พบ Enemy หรือ BossController ใน {entry.enemyObject.name}");
            }
        }

        Debug.Log($"🔒 {gameObject.name}: ศัตรูทั่วไป {resolvedEnemies.Count} ตัว | บอส {resolvedBosses.Count} ตัว");
    }

    IEnumerator CheckEnemiesRoutine()
    {
        while (!isOpen)
        {
            yield return new WaitForSeconds(checkInterval);
            CheckAndOpenBlock();
        }
    }

    void CheckAndOpenBlock()
    {
        if (isOpen) return;

        if (totalTargetCount == 0)
        {
            Debug.LogWarning($"⚠️ {gameObject.name}: ไม่มีศัตรูในรายการ Block จะเปิดทันที");
            OpenBlock();
            return;
        }

        int deadCount = CountDeadTargets();
        bool shouldOpen = requireAllDead
            ? deadCount >= totalTargetCount
            : deadCount >= 1;

        if (shouldOpen) OpenBlock();
    }

    int CountDeadTargets()
    {
        int dead = 0;
        foreach (var e in resolvedEnemies)
            if (IsEnemyDead(e)) dead++;
        foreach (var b in resolvedBosses)
            if (IsBossDead(b)) dead++;
        return dead;
    }

    bool IsEnemyDead(Enemy enemy)
    {
        if (enemy == null)                        return true;
        if (!enemy.gameObject.activeInHierarchy)  return true;
        if (enemy.IsDead)                         return true;
        if (enemy.CurrentHp <= 0)                 return true;

        EnemyAIG ai = enemy.GetComponent<EnemyAIG>();
        if (ai != null && ai.currentState == EnemyState.Dead) return true;

        return false;
    }

    bool IsBossDead(BossController boss)
    {
        if (boss == null)                        return true;
        if (!boss.gameObject.activeInHierarchy)  return true;
        if (boss.IsDead)                         return true;
        if (boss.CurrentPhase == BossController.BossPhase.Dead) return true;

        return false;
    }

    void OpenBlock()
    {
        if (isOpen) return;
        isOpen = true;

        Debug.Log($"✅ {gameObject.name}: ศัตรูตายครบ! เปิดทางแล้ว");

        if (disableColliderOnOpen && blockCollider != null)
            blockCollider.enabled = false;

        if (openEffectPrefab != null)
        {
            Vector3 effectPos = transform.position + (Vector3)effectPositionOffset;
            Instantiate(openEffectPrefab, effectPos, Quaternion.identity);
        }

        if (openSound != null)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(openSound);
            else
                AudioSource.PlayClipAtPoint(openSound, transform.position);
        }

        if (playOpenAnimation && animator != null)
            animator.SetTrigger("Open");

        if (moveOnOpen)
            StartCoroutine(MoveToOpenPosition());
        else if (disableOnOpen)
            StartCoroutine(HideAfterDelay(playOpenAnimation ? 1f : 0f));
    }

    IEnumerator MoveToOpenPosition()
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        float totalDist  = Vector3.Distance(startPos, openPosition);

        if (totalDist < 0.01f) yield break;

        while (Vector3.Distance(transform.position, openPosition) > 0.01f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed * moveSpeed / totalDist);

            transform.position = smoothMove
                ? Vector3.Lerp(startPos, openPosition, Mathf.SmoothStep(0f, 1f, t))
                : Vector3.MoveTowards(transform.position, openPosition, moveSpeed * Time.deltaTime);

            yield return null;
        }

        transform.position = openPosition;
        Debug.Log($"📍 {gameObject.name}: เลื่อนไป {openPosition} แล้ว");

        if (disableOnOpen && spriteRenderer != null)
            spriteRenderer.enabled = false;
    }

    IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
    }

    public void ForceOpen() => OpenBlock();
    public bool IsOpen => isOpen;

    // ─── Gizmos ───────────────────────────────────────────

    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos) return;

        Vector3 basePos    = Application.isPlaying ? closedPosition : transform.position;
        Vector3 targetOpen = basePos + (Vector3)openPositionOffset;
        Vector3 effectPos  = transform.position + (Vector3)effectPositionOffset;

        // ── Open Position (สีฟ้า) ──
        if (moveOnOpen)
        {
            Collider2D col = GetComponent<Collider2D>();
            Vector3 size = col != null ? col.bounds.size : Vector3.one;

            Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.4f);
            Gizmos.DrawWireCube(targetOpen, size);
            Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.8f);
            Gizmos.DrawLine(basePos, targetOpen);
            Gizmos.DrawWireSphere(targetOpen, 0.2f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.3f, 0.8f, 1f);
            UnityEditor.Handles.Label(targetOpen + Vector3.right * 0.3f, "Open Pos");
#endif
        }

        // ── Effect Position (สีเหลือง) ──
        if (openEffectPrefab != null)
        {
            Gizmos.color = new Color(1f, 0.9f, 0f, 0.9f);
            Gizmos.DrawWireSphere(effectPos, 0.25f);

            if (effectPositionOffset != Vector2.zero)
            {
                Gizmos.color = new Color(1f, 0.9f, 0f, 0.5f);
                Gizmos.DrawLine(transform.position, effectPos);
            }

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 0.85f, 0f);
            UnityEditor.Handles.Label(effectPos + Vector3.up * 0.35f, "✨ Effect Pos");
#endif
        }

        // ── เส้นเชื่อมศัตรู ──
        foreach (var entry in enemies)
        {
            GameObject target = null;
            string label = "";
            bool dead = false;

            // หา target และเช็คว่าตายหรือยัง
            if (entry.bossComponent != null)
            {
                target = entry.bossComponent.gameObject;
                dead   = entry.bossComponent.IsDead ||
                         entry.bossComponent.CurrentPhase == BossController.BossPhase.Dead;
                label  = "👑 Boss";
            }
            else if (entry.enemyComponent != null)
            {
                target = entry.enemyComponent.gameObject;
                dead   = entry.enemyComponent.IsDead || entry.enemyComponent.CurrentHp <= 0;
                label  = "Enemy";
            }
            else if (entry.enemyObject != null)
            {
                target = entry.enemyObject;
                BossController b = target.GetComponent<BossController>();
                Enemy e          = target.GetComponent<Enemy>();
                if (b != null) { dead = b.IsDead; label = "👑 Boss"; }
                else if (e != null) { dead = e.IsDead; label = "Enemy"; }
            }

            if (target == null) continue;

            // สีเขียว = ตาย, แดง = มีชีวิต, ม่วง = Boss มีชีวิต
            bool isBoss = label.Contains("Boss");
            Gizmos.color = dead ? Color.green : (isBoss ? new Color(0.8f, 0.2f, 1f) : Color.red);
            Gizmos.DrawLine(transform.position, target.transform.position);
            Gizmos.DrawWireSphere(target.transform.position, isBoss ? 0.6f : 0.4f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = dead ? Color.green : (isBoss ? new Color(0.8f, 0.2f, 1f) : Color.red);
            UnityEditor.Handles.Label(target.transform.position + Vector3.up * 0.6f,
                $"{label}: {(dead ? "Dead ✅" : "Alive ❌")}");
#endif
        }

        // ── กรอบ Block ──
        Gizmos.color = isOpen ? Color.green : Color.red;
        Collider2D blockCol = GetComponent<Collider2D>();
        if (blockCol != null)
            Gizmos.DrawWireCube(transform.position, blockCol.bounds.size);

#if UNITY_EDITOR
        int dead2 = Application.isPlaying ? CountDeadTargets() : 0;
        int total = Application.isPlaying ? totalTargetCount : enemies.Count;
        string status = isOpen
            ? "OPEN ✅"
            : $"LOCKED 🔒 ({dead2}/{total} dead)";
        UnityEditor.Handles.Label(transform.position + Vector3.up * 1.5f, status);
#endif
    }
}