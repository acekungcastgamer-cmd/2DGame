using UnityEngine;

/// <summary>
/// ไอเท็มที่ใช้ได้ เช่น ยารักษา, Mana Potion, บัฟ
/// </summary>
[CreateAssetMenu(fileName = "New Consumable", menuName = "Inventory/Consumable Item")]
public class ConsumableItem : Item
{
    [Header("Consumable Effects")]
    public int healthRestore = 0;
    public float speedBoost = 0f;
    public float boostDuration = 0f;
    
    public override bool Use(Player player)
    {
        base.Use(player);
        bool appliedAnyEffect = false;
        
        // ฟื้นฟูเลือด
        if (healthRestore > 0)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healthRestore);
                Debug.Log($"{itemName} restored {healthRestore} HP!");
                appliedAnyEffect = true;
            }
        }
        
        // เพิ่มความเร็ว (ชั่วคราว)
        if (speedBoost > 0f)
        {
            player.StartCoroutine(ApplySpeedBoost(player));
            appliedAnyEffect = true;
        }

        return appliedAnyEffect;
    }
    
    private System.Collections.IEnumerator ApplySpeedBoost(Player player)
    {
        float originalSpeed = player.speed;
        player.speed += speedBoost;
        
        Debug.Log($"{itemName} increased speed by {speedBoost} for {boostDuration} seconds!");
        
        yield return new UnityEngine.WaitForSecondsRealtime(boostDuration); // ใช้ Realtime แทน
        
        player.speed = originalSpeed;
        Debug.Log($"Speed boost from {itemName} expired.");
    }
}
