using UnityEngine;

/// <summary>
/// Component สำหรับ object เงินที่สามารถเก็บได้
/// ใช้กับ prefab ของเหรียญที่ดรอปจากศัตรูหรือผู้เล่น
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class GoldPickup : MonoBehaviour
{
    [Header("Gold Settings")]
    [Tooltip("จำนวนเงินที่มีใน object นี้")]
    public int goldAmount = 10;

    [Header("Pickup Settings")]
    [Tooltip("ระยะที่ผู้เล่นสามารถเก็บได้อัตโนมัติ")]
    [SerializeField] private float pickupRadius = 1.5f;

    [Tooltip("เก็บอัตโนมัติเมื่อเข้าใกล้")]
    [SerializeField] private bool autoPickup = true;

    [Tooltip("ปุ่มสำหรับเก็บเมื่อไม่ใช้ auto pickup")]
    [SerializeField] private KeyCode pickupKey = KeyCode.E;

    [Header("Magnet Effect")]
    [Tooltip("ดูดเงินเข้าหาผู้เล่นเมื่ออยู่ในระยะ")]
    [SerializeField] private bool enableMagnet = true;

    [SerializeField] private float magnetSpeed = 5f;
    [SerializeField] private float magnetRadius = 3f;

    [Header("Visual Settings")]
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float floatAmplitude = 0.2f;
    [SerializeField] private bool rotateOverTime = true;
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Lifetime")]
    [Tooltip("ระยะเวลาก่อนหายไป (0 = ไม่หาย)")]
    [SerializeField] private float lifetime = 30f;

    [Tooltip("เวลาเริ่ม blink ก่อนหาย")]
    [SerializeField] private float blinkStartTime = 5f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private float volume = 1f;

    private Transform player;
    private Vector3 startPosition;
    private float spawnTime;
    private SpriteRenderer spriteRenderer;
    private bool isBeingCollected = false;
    private bool playerInRange = false;

    private void Start()
    {
        startPosition = transform.position;
        spawnTime = Time.time;
        spriteRenderer = GetComponent<SpriteRenderer>();

        //ตั้งค่า Collider เป็น Trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        // หา player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (isBeingCollected) return;

        // Manual pickup ด้วยปุ่ม E
        if (!autoPickup && player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            playerInRange = distanceToPlayer <= pickupRadius;

            if (playerInRange && Input.GetKeyDown(pickupKey))
            {
                CollectGold();
                return;
            }
        }

        // Float animation
        if (floatAmplitude > 0)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        // Rotate
        if (rotateOverTime)
        {
            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        }

        // Magnet effect
        if (enableMagnet && player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            
            if (distanceToPlayer <= magnetRadius)
            {
                // ดูดเข้าหาผู้เล่น
                Vector2 direction = (player.position - transform.position).normalized;
                transform.position += (Vector3)direction * magnetSpeed * Time.deltaTime;
            }
        }

        // Lifetime & Blink
        if (lifetime > 0)
        {
            float timeAlive = Time.time - spawnTime;
            
            if (timeAlive >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            // Blink effect
            if (timeAlive >= (lifetime - blinkStartTime) && spriteRenderer != null)
            {
                float blinkSpeed = 5f;
                spriteRenderer.enabled = Mathf.Sin(Time.time * blinkSpeed) > 0;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isBeingCollected) return;

        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            if (autoPickup)
            {
                CollectGold();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    /// <summary>
    /// เก็บเงิน
    /// </summary>
    public void CollectGold()
    {
        if (isBeingCollected) return;

        isBeingCollected = true;

        // เพิ่มเงินให้ผู้เล่น
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.AddGold(goldAmount);
        }

        // แสดง notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowGoldGained(goldAmount);
        }

        // เล่นเสียง (ถ้ามี AudioManager)
        // AudioManager.Instance?.PlaySFX("coin_pickup");

        // ทำลาย object

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);
        }
        
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        // แสดง pickup radius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);

        // แสดง magnet radius
        if (enableMagnet)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, magnetRadius);
        }
    }
}
