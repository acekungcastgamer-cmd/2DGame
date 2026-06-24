using UnityEngine;

/// <summary>
/// Trigger สำหรับเปิดร้านค้า
/// วางไว้ที่ NPC หรือวัตถุที่ต้องการให้เป็นร้านค้า
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ShopTrigger : MonoBehaviour
{
    [Header("Shop Settings")]
    [SerializeField] private ShopData shopData;

    [Tooltip("วิธีเปิดร้าน: Auto (เข้าใกล้) หรือ Manual (กดปุ่ม)")]
    [SerializeField] private bool autoOpen = false;

    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private float promptOffset = 1f;

    private bool playerNearby = false;
    private Transform playerTransform;

    private void Start()
    {
        // ตั้งค่า Collider เป็น Trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        // ซ่อน prompt
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        // อัพเดทตำแหน่ง prompt
        if (interactPrompt != null && playerNearby && playerTransform != null)
        {
            Vector3 promptPosition = transform.position + Vector3.up * promptOffset;
            interactPrompt.transform.position = promptPosition;
        }

        // รอการกดปุ่ม
        if (playerNearby && !autoOpen && Input.GetKeyDown(interactKey))
        {
            OpenShop();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNearby = true;
            playerTransform = collision.transform;

            // แสดง prompt
            if (interactPrompt != null && !autoOpen)
            {
                interactPrompt.SetActive(true);
            }

            // เปิดร้านอัตโนมัติ
            if (autoOpen)
            {
                OpenShop();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNearby = false;
            playerTransform = null;

            // ซ่อน prompt
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            // ปิดร้านถ้าเปิดอยู่
            if (autoOpen && ShopManager.Instance != null)
            {
                ShopManager.Instance.CloseShop();
            }
        }
    }

    /// <summary>
    /// เปิดร้านค้า
    /// </summary>
    private void OpenShop()
    {
        if (shopData == null)
        {
            Debug.LogWarning("ไม่มี Shop Data!");
            return;
        }

        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.OpenShop(shopData);
            Debug.Log($"เปิดร้าน: {shopData.shopName}");
        }
        else
        {
            Debug.LogWarning("ไม่พบ ShopManager!");
        }
    }

    private void OnDrawGizmosSelected()
    {
        // แสดงพื้นที่ trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, col.bounds.size);
        }
    }
}
