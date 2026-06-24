using UnityEngine;

/// <summary>
/// ทิศทางที่ผู้เล่นจะออกมาหลัง teleport
/// </summary>
public enum ExitDirection
{
    KeepOriginal,  // คงทิศทางเดิม
    ForceLeft,     // บังคับให้ออกทางซ้าย
    ForceRight     // บังคับให้ออกทางขวา
}

/// <summary>
/// ระบบ Teleport Zone ที่ทำให้ผู้เล่นสามารถทะลุกำแพงไปยังตำแหน่งอื่นได้
/// เหมาะสำหรับการสร้างทางลัด หรือทางผ่านที่เชื่อมต่อระหว่างพื้นที่ต่างๆ
/// </summary>
public class TeleportZone : MonoBehaviour
{
    [Header("Teleport Settings")]
    [Tooltip("ตำแหน่งปลายทางที่ผู้เล่นจะถูก teleport ไป")]
    public Transform destination;

    [Tooltip("ระยะห่าง (offset) จากตำแหน่งปลายทาง")]
    public Vector2 destinationOffset = Vector2.zero;

    [Header("Direction Settings")]
    [Tooltip("รักษาทิศทางการเคลื่อนที่ของผู้เล่นหลัง teleport")]
    public bool preserveVelocity = true;

    [Tooltip("กลับทิศทางการเคลื่อนที่ (เช่น ถ้าเดินไปทางขวา จะเดินทางซ้ายหลัง teleport)")]
    public bool reverseDirection = false;

    [Tooltip("บังคับทิศทางที่ผู้เล่นจะออกมา: KeepOriginal (ตามเดิม), ForceLeft (บังคับออกทางซ้าย), ForceRight (บังคับออกทางขวา)")]
    public ExitDirection exitDirection = ExitDirection.KeepOriginal;

    [Tooltip("ความเร็วขั้นต่ำเมื่อบังคับทิศทาง (ใช้เมื่อ Exit Direction = ForceLeft หรือ ForceRight)")]
    public float minExitSpeed = 5f;

    [Header("Visual Settings")]
    [Tooltip("แสดง Effect เมื่อ teleport")]
    public GameObject teleportEffect;

    [Tooltip("เล่นเสียงเมื่อ teleport")]
    public AudioClip teleportSound;

    [Header("Cooldown Settings")]
    [Tooltip("เวลารอก่อนที่จะสามารถ teleport ซ้ำได้ (วินาที)")]
    public float cooldownTime = 0.5f;

    private float lastTeleportTime = -10f;
    private AudioSource audioSource;

    private void Start()
    {
        // ตรวจสอบว่ามี destination หรือไม่
        if (destination == null)
        {
            Debug.LogWarning($"TeleportZone '{gameObject.name}' ไม่มี destination! กรุณากำหนด destination ใน Inspector");
        }

        // สร้าง AudioSource ถ้ามี teleport sound
        if (teleportSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.clip = teleportSound;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ตรวจสอบว่าเป็น Player หรือไม่
        if (collision.CompareTag("Player") && destination != null)
        {
            // ตรวจสอบ cooldown
            if (Time.time - lastTeleportTime < cooldownTime)
            {
                return;
            }

            TeleportPlayer(collision.gameObject);
        }
    }

    private void TeleportPlayer(GameObject player)
    {
        // คำนวณตำแหน่งปลายทาง
        Vector3 targetPosition = destination.position + (Vector3)destinationOffset;

        // แสดง Effect ที่จุดเริ่มต้น
        if (teleportEffect != null)
        {
            Instantiate(teleportEffect, player.transform.position, Quaternion.identity);
        }

        // จัดการ Velocity ถ้ามี Rigidbody2D
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null && preserveVelocity)
        {
            Vector2 velocity = rb.linearVelocity;

            // จัดการทิศทางตาม exitDirection
            switch (exitDirection)
            {
                case ExitDirection.ForceLeft:
                    // บังคับให้เคลื่อนที่ไปทางซ้าย (ความเร็วติดลบ)
                    float speedLeft = Mathf.Abs(velocity.x);
                    // ถ้าความเร็วต่ำเกินไป ให้ใช้ความเร็วขั้นต่ำ
                    if (speedLeft < minExitSpeed)
                    {
                        speedLeft = minExitSpeed;
                    }
                    velocity.x = -speedLeft;
                    break;
                    
                case ExitDirection.ForceRight:
                    // บังคับให้เคลื่อนที่ไปทางขวา (ความเร็วบวก)
                    float speedRight = Mathf.Abs(velocity.x);
                    // ถ้าความเร็วต่ำเกินไป ให้ใช้ความเร็วขั้นต่ำ
                    if (speedRight < minExitSpeed)
                    {
                        speedRight = minExitSpeed;
                    }
                    velocity.x = speedRight;
                    break;
                    
                case ExitDirection.KeepOriginal:
                    // คงทิศทางเดิม
                    if (reverseDirection)
                    {
                        velocity.x = -velocity.x;
                    }
                    break;
            }

            // Teleport
            player.transform.position = targetPosition;

            // คืนค่า velocity
            rb.linearVelocity = velocity;
        }
        else
        {
            // Teleport แบบธรรมดา
            player.transform.position = targetPosition;
        }

        // แสดง Effect ที่จุดปลายทาง
        if (teleportEffect != null)
        {
            Instantiate(teleportEffect, targetPosition, Quaternion.identity);
        }

        // เล่นเสียง
        if (audioSource != null && teleportSound != null)
        {
            audioSource.Play();
        }

        // อัพเดท cooldown time
        lastTeleportTime = Time.time;

        Debug.Log($"Teleported player from {transform.position} to {targetPosition}, Exit Direction: {exitDirection}, Final Velocity: {(rb != null ? rb.linearVelocity.ToString() : "No RB")}");
    }

    private void OnDrawGizmosSelected()
    {
        if (destination != null)
        {
            // วาดเส้นเชื่อมระหว่าง teleport zone กับ destination
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, destination.position + (Vector3)destinationOffset);

            // วาดวงกลมที่ destination
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(destination.position + (Vector3)destinationOffset, 0.5f);

            // วาดวงกลมที่ teleport zone
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
        }
    }
}
