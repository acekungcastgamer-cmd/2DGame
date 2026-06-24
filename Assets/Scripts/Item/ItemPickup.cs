using UnityEngine;

/// <summary>
/// ไอเท็มที่วางอยู่ในโลก สามารถเก็บได้
/// ใส่ script นี้ลงใน GameObject ที่ต้องการให้เป็นไอเท็ม
/// </summary>
public class ItemPickup : MonoBehaviour
{
    [Header("Item Data")]
    public Item item;
    public int amount = 1;
    
    [Header("Pickup Settings")]
    public float pickupRange = 2f;
    public KeyCode pickupKey = KeyCode.E;
    public bool autoPickup = false;
    
    [Header("Visual")]
    public GameObject pickupPrompt; // UI ที่แสดงเมื่ออยู่ใกล้ไอเท็ม (optional)
    
    private Transform player;
    private bool isInRange = false;
    
    void Start()
    {
        // ซ่อน prompt ตอนเริ่ม
        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(false);
        }
        
        // หาผู้เล่น
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null)
        {
            Debug.LogWarning("ItemPickup: Player not found! Make sure Player has tag 'Player'");
        }
    }
    
    void Update()
    {
        if (player == null || item == null) return;
        
        // ตรวจสอบระยะห่างกับผู้เล่น
        float distance = Vector2.Distance(transform.position, player.position);
        isInRange = distance <= pickupRange;
        
        // แสดง/ซ่อน prompt
        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(isInRange);
        }
        
        // เก็บไอเท็มอัตโนมัติ
        if (autoPickup && isInRange)
        {
            PickupItem();
            return;
        }
        
        // กด E เพื่อเก็บ
        if (isInRange && Input.GetKeyDown(pickupKey))
        {
            PickupItem();
        }
    }
    
    /// <summary>
    /// เก็บไอเท็มเข้ากระเป๋า
    /// </summary>
    void PickupItem()
    {
        if (player == null) return;
        
        Inventory inventory = player.GetComponent<Inventory>();
        if (inventory == null)
        {
            Debug.LogWarning("Player doesn't have Inventory component!");
            return;
        }
        
        // พยายามเพิ่มไอเท็มเข้ากระเป๋า
        bool success = inventory.AddItem(item, amount);
        
        if (success)
        {
            // เล่นเสียงเก็บไอเท็ม
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayItemPickupSFX();
                
            Debug.Log($"Picked up {amount} {item.itemName}(s)");
            Destroy(gameObject); // ทำลายไอเท็มในโลก
        }
        else
        {
            Debug.Log("Cannot pickup item - inventory full!");
        }
    }
    
    /// <summary>
    /// แสดงระยะเก็บไอเท็มใน Scene Editor
    /// </summary>
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}
