using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Component สำหรับให้ศัตรูดรอปของเมื่อตาย
/// ใช้ร่วมกับ DropTable ScriptableObject
/// </summary>
public class EnemyDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    [Tooltip("ตารางดรอปของศัตรูตัวนี้")]
    [SerializeField] private DropTable dropTable;

    [Tooltip("ดรอปของแบบอัตโนมัติเมื่อศัตรูตาย")]
    [SerializeField] private bool autoDropOnDeath = true;

    [Header(" Drop Position")]
    [Tooltip("Offset ตำแหน่งที่ดรอป (จากศูนย์กลางศัตรู)")]
    [SerializeField] private Vector2 dropOffset = Vector2.zero;

    [Tooltip("การกระจายของดรอป")]
    [SerializeField] private float dropSpreadRadius = 0.5f;

    [Header("Drop Prefabs")]
    [Tooltip("Prefab สำหรับแสดงเงินที่ดรอป")]
    [SerializeField] private GameObject goldDropPrefab;

    [Tooltip("Prefab สำหรับแสดงไอเท็มที่ดรอป")]
    [SerializeField] private GameObject itemDropPrefab;

    [Header("Auto Collect")]
    [Tooltip("เก็บเงินอัตโนมัติทันทีโดยไม่สร้าง object")]
    [SerializeField] private bool autoCollectGold = false;

    [Tooltip("เก็บไอเท็มอัตโนมัติทันทีโดยไม่สร้าง object")]
    [SerializeField] private bool autoCollectItems = false;

    private Enemy enemyComponent;
    private bool hasWarnedMissingGoldPrefab = false;
    private bool hasWarnedMissingItemPrefab = false;

    private void Awake()
    {
        enemyComponent = GetComponent<Enemy>();
    }

    private void Start()
    {
        if (autoDropOnDeath && enemyComponent != null)
        {
            // Subscribe to enemy death event
            // หมายเหตุ: ต้องแน่ใจว่า Enemy.cs มี OnDeath event
            enemyComponent.OnDeath += HandleEnemyDeath;
        }
    }

    private void OnDestroy()
    {
        if (enemyComponent != null)
        {
            enemyComponent.OnDeath -= HandleEnemyDeath;
        }
    }

    /// <summary>
    /// เมื่อศัตรูตาย ให้ดรอปของ
    /// </summary>
    private void HandleEnemyDeath()
    {
        DropRewards();
    }

    /// <summary>
    /// สุ่มและดรอปรางวัล
    /// </summary>
    public void DropRewards()
    {
        if (dropTable == null)
        {
            Debug.LogWarning($"{gameObject.name}: ไม่มี Drop Table!");
            return;
        }

        // สุ่มรางวัล
        List<DropReward> rewards = dropTable.RollDrops();

        if (rewards.Count == 0)
        {
            Debug.Log($"{gameObject.name}: ไม่มีของดรอป");
            return;
        }

        Debug.Log($"{gameObject.name}: ดรอป {rewards.Count} รางวัล");

        // ดรอปรางวัลแต่ละอัน
        foreach (var reward in rewards)
        {
            SpawnReward(reward);
        }
    }

    /// <summary>
    /// สร้างรางวัลในเกม
    /// </summary>
    private void SpawnReward(DropReward reward)
    {
        Vector3 dropPosition = (Vector3)((Vector2)transform.position + dropOffset);
        
        // เพิ่มการกระจายแบบสุ่ม
        if (dropSpreadRadius > 0)
        {
            Vector2 randomOffset = Random.insideUnitCircle * dropSpreadRadius;
            dropPosition += (Vector3)randomOffset;
        }

        if (reward.rewardType == DropReward.RewardType.Gold)
        {
            int goldAmount = reward.GetRandomGoldAmount();
            
            if (autoCollectGold)
            {
                // เก็บเงินทันที
                if (CurrencyManager.Instance != null)
                {
                    CurrencyManager.Instance.AddGold(goldAmount);
                    
                    if (NotificationManager.Instance != null)
                    {
                        NotificationManager.Instance.ShowGoldGained(goldAmount);
                    }
                }
            }
            else
            {
                // สร้าง object เงินให้เก็บ
                SpawnGoldDrop(dropPosition, goldAmount);
            }
        }
        else if (reward.rewardType == DropReward.RewardType.Item)
        {
            if (reward.item == null)
            {
                Debug.LogWarning("Item reward แต่ไม่มี item!");
                return;
            }

            if (autoCollectItems)
            {
                // เพิ่มไอเท็มเข้า inventory ทันที
                Inventory playerInventory = FindFirstObjectByType<Inventory>();
                if (playerInventory != null)
                {
                    for (int i = 0; i < reward.itemAmount; i++)
                    {
                        playerInventory.AddItem(reward.item);
                    }

                    if (NotificationManager.Instance != null)
                    {
                        NotificationManager.Instance.ShowItemReceived(reward.item.itemName, reward.itemAmount);
                    }
                }
            }
            else
            {
                // สร้าง object ไอเท็มให้เก็บ
                SpawnItemDrop(dropPosition, reward.item, reward.itemAmount);
            }
        }
    }

    /// <summary>
    /// สร้าง object เงินที่ดรอป
    /// </summary>
    private void SpawnGoldDrop(Vector3 position, int amount)
    {
        if (goldDropPrefab != null)
        {
            GameObject goldDrop = Instantiate(goldDropPrefab, position, Quaternion.identity);
            
            // ตั้งค่าจำนวนเงิน (ถ้า prefab มี component GoldPickup)
            GoldPickup pickup = goldDrop.GetComponent<GoldPickup>();
            if (pickup != null)
            {
                pickup.goldAmount = amount;
            }
        }
        else
        {
            if (!hasWarnedMissingGoldPrefab)
            {
                Debug.LogWarning("ไม่มี Gold Drop Prefab! เก็บเงินแบบอัตโนมัติแทน");
                hasWarnedMissingGoldPrefab = true;
            }
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.AddGold(amount);
            }
        }
    }

    /// <summary>
    /// สร้าง object ไอเท็มที่ดรอป
    /// </summary>
    private void SpawnItemDrop(Vector3 position, Item item, int amount)
    {
        if (itemDropPrefab != null)
        {
            GameObject itemDrop = Instantiate(itemDropPrefab, position, Quaternion.identity);
            
            // ตั้งค่าไอเท็ม (ใช้ ItemPickup ที่มีอยู่แล้ว)
            ItemPickup pickup = itemDrop.GetComponent<ItemPickup>();
            if (pickup != null)
            {
                pickup.item = item;
                // Note: ItemPickup ปัจจุบันอาจไม่รองรับ amount
                // อาจต้องปรับปรุง ItemPickup.cs
            }
        }
        else
        {
            if (!hasWarnedMissingItemPrefab)
            {
                Debug.LogWarning("ไม่มี Item Drop Prefab!");
                hasWarnedMissingItemPrefab = true;
            }
        }
    }

    // Gizmos สำหรับแสดง drop area
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 dropPos = (Vector3)((Vector2)transform.position + dropOffset);
        Gizmos.DrawWireSphere(dropPos, dropSpreadRadius);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(dropPos, 0.1f);
    }
}
