using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ข้อมูลของรางวัลที่จะดรอป (เงิน หรือ ไอเท็ม)
/// </summary>
[System.Serializable]
public class DropReward
{
    public enum RewardType
    {
        Gold,   // เงิน
        Item    // ไอเท็ม
    }

    [Header("Reward Type")]
    public RewardType rewardType = RewardType.Gold;

    [Header("Gold Reward")]
    [Tooltip("จำนวนเงินขั้นต่ำที่ดรอป")]
    public int minGold = 1;
    [Tooltip("จำนวนเงินสูงสุดที่ดรอป")]
    public int maxGold = 10;

    [Header("Item Reward")]
    [Tooltip("ไอเท็มที่จะดรอป (สำหรับ Item Reward)")]
    public Item item;
    [Tooltip("จำนวนไอเท็มที่ดรอป")]
    public int itemAmount = 1;

    [Header("Drop Chance")]
    [Tooltip("โอกาสดรอป (0-100%)")]
    [Range(0f, 100f)]
    public float dropChance = 100f;

    /// <summary>
    /// สุ่มว่าจะดรอปหรือไม่
    /// </summary>
    public bool ShouldDrop()
    {
        return Random.Range(0f, 100f) <= dropChance;
    }

    /// <summary>
    /// สุ่มจำนวนเงินที่จะดรอป
    /// </summary>
    public int GetRandomGoldAmount()
    {
        return Random.Range(minGold, maxGold + 1);
    }
}

/// <summary>
/// ตารางดรอปของรางวัล (Drop Table) แบบ ScriptableObject
/// ใช้สำหรับกำหนดว่าศัตรูหรือ Object จะดรอปอะไรบ้าง
/// </summary>
[CreateAssetMenu(fileName = "New Drop Table", menuName = "Game Systems/Drop Table")]
public class DropTable : ScriptableObject
{
    [Header("Drop Table Info")]
    [TextArea(2, 4)]
    public string description = "อธิบายตารางดรอปนี้";

    [Header("Rewards")]
    [Tooltip("รายการรางวัลที่อาจดรอป")]
    public List<DropReward> rewards = new List<DropReward>();

    [Header("Drop Settings")]
    [Tooltip("จำนวนรางวัลสูงสุดที่จะดรอปในครั้งเดียว (0 = ไม่จำกัด)")]
    public int maxDropsPerRoll = 0;

    [Tooltip("ดรอปทุกรางวัลที่ผ่านเปอร์เซ็นต์ หรือ สุ่มเลือกตามจำนวน maxDropsPerRoll")]
    public bool dropAllQualified = false;

    /// <summary>
    /// สุ่มและดรอปรางวัล
    /// </summary>
    public List<DropReward> RollDrops()
    {
        List<DropReward> droppedRewards = new List<DropReward>();

        if (rewards == null || rewards.Count == 0)
        {
            return droppedRewards;
        }

        if (dropAllQualified)
        {
            // ดรอปทุกรางวัลที่ผ่านเปอร์เซ็นต์
            foreach (var reward in rewards)
            {
                if (reward.ShouldDrop())
                {
                    droppedRewards.Add(reward);
                }
            }
        }
        else
        {
            // สุ่มตามจำนวน maxDropsPerRoll
            List<DropReward> qualifiedRewards = new List<DropReward>();
            
            foreach (var reward in rewards)
            {
                if (reward.ShouldDrop())
                {
                    qualifiedRewards.Add(reward);
                }
            }

            // สุ่มเลือกจากรางวัลที่ผ่าน
            int dropCount = maxDropsPerRoll > 0 ? Mathf.Min(maxDropsPerRoll, qualifiedRewards.Count) : qualifiedRewards.Count;
            
            for (int i = 0; i < dropCount; i++)
            {
                if (qualifiedRewards.Count > 0)
                {
                    int randomIndex = Random.Range(0, qualifiedRewards.Count);
                    droppedRewards.Add(qualifiedRewards[randomIndex]);
                    qualifiedRewards.RemoveAt(randomIndex);
                }
            }
        }

        return droppedRewards;
    }

    /// <summary>
    /// แสดงข้อมูลสำหรับ Debug
    /// </summary>
    public void PrintDropTable()
    {
        Debug.Log($"=== Drop Table: {name} ===");
        Debug.Log($"Description: {description}");
        Debug.Log($"Total Rewards: {rewards.Count}");
        
        for (int i = 0; i < rewards.Count; i++)
        {
            var reward = rewards[i];
            if (reward.rewardType == DropReward.RewardType.Gold)
            {
                Debug.Log($"  [{i}] Gold: {reward.minGold}-{reward.maxGold} ({reward.dropChance}%)");
            }
            else
            {
                string itemName = reward.item != null ? reward.item.itemName : "None";
                Debug.Log($"  [{i}] Item: {itemName} x{reward.itemAmount} ({reward.dropChance}%)");
            }
        }
    }
}
