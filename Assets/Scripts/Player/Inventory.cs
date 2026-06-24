using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ระบบกระเป๋าสำหรับจัดเก็บไอเท็ม
/// </summary>
public class Inventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    public int maxSlots = 20;
    
    private List<ItemSlot> items = new List<ItemSlot>();
    private Player cachedPlayer;
    private PlayerSupportItemController supportItemController;

    private void Awake()
    {
        cachedPlayer = GetComponent<Player>();
        supportItemController = GetComponent<PlayerSupportItemController>();
    }

    private Player GetPlayer()
    {
        if (cachedPlayer == null)
        {
            cachedPlayer = GetComponent<Player>();
        }

        return cachedPlayer;
    }

    private PlayerSupportItemController GetSupportController()
    {
        if (supportItemController == null)
        {
            supportItemController = GetComponent<PlayerSupportItemController>();
        }

        return supportItemController;
    }
    
    /// <summary>
    /// เพิ่มไอเท็มเข้ากระเป๋า
    /// </summary>
    public bool AddItem(Item item, int amount = 1)
    {
        if (item == null || amount <= 0)
        {
            return false;
        }

        PlayerSupportItemController controller = GetSupportController();
        if (controller != null && controller.TryStoreItemInPouch(item, amount))
        {
            Debug.Log($"Stored {amount} {item.itemName}(s) in dimensional pouch.");
            return true;
        }

        // ถ้าไอเท็มซ้อนกันได้ ให้ตรวจสอบว่ามีอยู่แล้วหรือไม่
        if (item.isStackable)
        {
            ItemSlot existingSlot = items.Find(slot => slot.item == item && slot.amount < item.maxStackSize);
            if (existingSlot != null)
            {
                // เพิ่มจำนวนในช่องเดิม
                int spaceLeft = item.maxStackSize - existingSlot.amount;
                int amountToAdd = Mathf.Min(amount, spaceLeft);
                existingSlot.amount += amountToAdd;
                
                Debug.Log($"Added {amountToAdd} {item.itemName}(s). Total: {existingSlot.amount}");
                
                // ถ้ายังเหลือไอเท็มที่ยังไม่ได้เพิ่ม
                if (amount > amountToAdd)
                {
                    return AddItem(item, amount - amountToAdd);
                }
                return true;
            }
        }
        
        // ถ้ากระเป๋าเต็ม
        if (items.Count >= maxSlots)
        {
            Debug.LogWarning("Inventory is full!");
            return false;
        }
        
        // สร้างช่องใหม่
        items.Add(new ItemSlot(item, amount));
        item.OnAddedToInventory(GetPlayer(), this);
        Debug.Log($"Added {amount} {item.itemName}(s) to inventory.");
        return true;
    }

    public bool CanAddItem(Item item, int amount = 1)
    {
        if (item == null || amount <= 0)
        {
            return false;
        }

        PlayerSupportItemController controller = GetSupportController();
        if (controller != null && controller.CanStoreItemInPouch(item))
        {
            return true;
        }

        if (item.isStackable)
        {
            ItemSlot existingSlot = items.Find(slot => slot.item == item && slot.amount < item.maxStackSize);
            if (existingSlot != null)
            {
                return true;
            }
        }

        return items.Count < maxSlots;
    }
    
    /// <summary>
    /// ลบไอเท็มออกจากกระเป๋า
    /// </summary>
    public bool RemoveItem(Item item, int amount = 1)
    {
        ItemSlot slot = items.Find(s => s.item == item);
        if (slot == null)
        {
            Debug.LogWarning($"{item.itemName} not found in inventory!");
            return false;
        }
        
        slot.amount -= amount;
        
        if (slot.amount <= 0)
        {
            items.Remove(slot);
            item.OnRemovedFromInventory(GetPlayer(), this);
            Debug.Log($"Removed all {item.itemName}(s) from inventory.");
        }
        else
        {
            Debug.Log($"Removed {amount} {item.itemName}(s). Remaining: {slot.amount}");
        }
        
        return true;
    }
    
    /// <summary>
    /// ใช้ไอเท็ม
    /// </summary>
    public void UseItem(Item item)
    {
        ItemSlot slot = items.Find(s => s.item == item);
        if (slot == null)
        {
            Debug.LogWarning($"{item.itemName} not found in inventory!");
            return;
        }
        
        Debug.Log($"🔧 กำลังใช้ {item.itemName} (Type: {item.itemType})");
        
        // ใช้ไอเท็ม
        Player player = GetPlayer();
        if (player == null || !item.CanUse(player))
        {
            return;
        }

        bool success = item.Use(player);
        if (!success)
        {
            return;
        }
        
        // ถ้าเป็นไอเท็มใช้แล้วหมด ให้ลบออก 1 ชิ้น
        if (item.ShouldConsumeAfterUse(player))
        {
            RemoveItem(item, 1);
            Debug.Log($"✅ ลบ {item.itemName} ออก 1 ชิ้น (เหลือ: {GetItemCount(item)})");
        }
    }
    
    /// <summary>
    /// ตรวจสอบว่ามีไอเท็มหรือไม่
    /// </summary>
    public bool HasItem(Item item)
    {
        return items.Exists(s => s.item == item);
    }
    
    /// <summary>
    /// ดึงจำนวนไอเท็ม
    /// </summary>
    public int GetItemCount(Item item)
    {
        ItemSlot slot = items.Find(s => s.item == item);
        return slot?.amount ?? 0;
    }
    
    /// <summary>
    /// ดึงรายการไอเท็มทั้งหมด
    /// </summary>
    public List<ItemSlot> GetItems()
    {
        return items;
    }
    
    /// <summary>
    /// ตรวจสอบว่า Inventory เต็มหรือไม่
    /// </summary>
    public bool IsFull()
    {
        return items.Count >= maxSlots;
    }
    
    /// <summary>
    /// ลบไอเท็มออกจาก Inventory (สำหรับ Shop)
    /// </summary>
    public bool RemoveItem(Item item)
    {
        ItemSlot slot = items.Find(s => s.item == item);
        if (slot != null)
        {
            RemoveItem(item, 1);
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// ล้าง Inventory (สำหรับ Load System)
    /// </summary>
    public void ClearInventory()
    {
        Player player = GetPlayer();
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null && items[i].item != null)
            {
                items[i].item.OnRemovedFromInventory(player, this);
            }
        }

        items.Clear();
        Debug.Log("🗑️ Inventory cleared");
    }
    
    /// <summary>
    /// แสดงรายการไอเท็มใน Console (สำหรับทดสอบ)
    /// </summary>
    public void ShowInventory()
    {
        Debug.Log("════════════════════════════════");
        Debug.Log("📦 INVENTORY (กระเป๋า)");
        Debug.Log("════════════════════════════════");
        
        if (items.Count == 0)
        {
            Debug.Log("(กระเป๋าว่างเปล่า - ยังไม่มีไอเท็ม)");
        }
        else
        {
            foreach (ItemSlot slot in items)
            {
                Debug.Log($"• {slot.item.itemName} x{slot.amount}");
            }
        }
        
        Debug.Log($"════════════════════════════════");
        Debug.Log($"📊 ใช้ไปแล้ว: {items.Count}/{maxSlots} ช่อง");
        Debug.Log("════════════════════════════════");
    }
}

/// <summary>
/// ช่องเก็บไอเท็ม (มีไอเท็ม + จำนวน)
/// </summary>
[System.Serializable]
public class ItemSlot
{
    public Item item;
    public int amount;
    
    public ItemSlot(Item item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
}
