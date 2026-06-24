using UnityEngine;
using System;

/// <summary>
/// Component สำหรับ object เงินที่ผู้เล่นดรอปเมื่อตาย
/// แตกต่างจาก GoldPickup ตรงที่มี visual พิเศษและ event
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class PlayerDeathDropPickup : MonoBehaviour
{
    [Header("Gold Settings")]
    public int goldAmount = 0;

    [Header("Pickup Settings")]
    [SerializeField] private bool requireInteractKey = true;
    [SerializeField] private KeyCode pickupKey = KeyCode.E;
    [SerializeField] private float pickupRadius = 1.5f;

    [Header("Visual Settings")]
    [SerializeField] private Color glowColor = new Color(1f, 0f, 0f, 0.5f);
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseIntensity = 0.3f;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;

    // Event
    public event Action OnCollected;

    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;
    private bool isCollected = false;
    private Transform player;
    private bool playerInRange = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;

        // ตั้งค่า Collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (isCollected) return;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (requireInteractKey && player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            playerInRange = distanceToPlayer <= pickupRadius;

            if (playerInRange && Input.GetKeyDown(pickupKey))
            {
                CollectGold();
                return;
            }
        }

        // Pulse effect
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseIntensity;
        transform.localScale = originalScale * pulse;

        // Glow effect
        if (spriteRenderer != null)
        {
            Color currentColor = spriteRenderer.color;
            float alpha = 0.7f + Mathf.Sin(Time.time * pulseSpeed * 2f) * 0.3f;
            spriteRenderer.color = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            if (!requireInteractKey)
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

    private void CollectGold()
    {
        if (isCollected) return;
        isCollected = true;

        // เพิ่มเงินให้ผู้เล่น
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.AddGold(goldAmount);
        }

        // เรียก event
        OnCollected?.Invoke();

        // เล่นเสียง
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }

        // Particle effect (ถ้ามี)
        // Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);

        // ทำลาย object
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        // วงกลมสีแดงเตือน
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}
