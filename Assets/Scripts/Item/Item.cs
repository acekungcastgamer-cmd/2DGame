using UnityEngine;

/// <summary>
/// คลาสพื้นฐานสำหรับไอเท็มทุกประเภท (ScriptableObject)
/// </summary>
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    [Header("Item Info")]
    public string itemName = "New Item";
    public Sprite icon = null;
    [TextArea(3, 5)]
    public string description = "Item description";
    
    [Header("Item Properties")]
    public ItemType itemType = ItemType.Misc;
    public bool isStackable = true;
    public int maxStackSize = 99;
    public bool storeInDimensionalPouchWhenAvailable = false;
    
    /// <summary>
    /// เรียกใช้ไอเท็ม (สามารถ override ได้ในคลาสลูก)
    /// </summary>
    public virtual bool Use(Player player)
    {
        Debug.Log($"Using {itemName}");
        return true;
    }

    public virtual bool CanUse(Player player)
    {
        return true;
    }

    public virtual bool ShouldConsumeAfterUse(Player player)
    {
        return itemType == ItemType.Consumable;
    }

    public virtual void OnAddedToInventory(Player player, Inventory inventory)
    {
    }

    public virtual void OnRemovedFromInventory(Player player, Inventory inventory)
    {
    }
}

/// <summary>
/// ประเภทของไอเท็ม
/// </summary>
public enum ItemType
{
    Consumable,  // ไอเท็มที่ใช้ได้ เช่น ยารักษา
    Weapon,      // อาวุธ
    Armor,       // ชุดเกราะ
    QuestItem,   // ไอเท็มสำหรับเควส
    Misc         // ไอเท็มทั่วไป
}
