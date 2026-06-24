using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// เก็บข้อมูลทั้งหมดที่ต้องการ Save
/// </summary>
[System.Serializable]
public class GameData
{
    // ข้อมูล Player
    public Vector3Data playerPosition;
    public int playerHealth;
    public int playerMaxHealth;
    public float playerStamina;
    public float playerMaxStamina;
    
    // ข้อมูล Inventory
    public List<ItemSlotData> inventoryItems;
    
    // ข้อมูลเงิน
    public int gold;
    public int souls;
    public int damageBlockCharges;
    public List<ItemSlotData> dimensionalPouchItems;
    
    // ข้อมูลอื่นๆ
    public string lastCheckpointName;
    public Vector3Data lastCheckpointPosition;
    public DateTime saveTime;
    public int playTimeSeconds;
    public List<string> destroyedObjectIds;
    
    public GameData()
    {
        // ค่าเริ่มต้น
        playerPosition = new Vector3Data(0, 0, 0);
        playerHealth = 100;
        playerMaxHealth = 100;
        playerStamina = 100f;
        playerMaxStamina = 100f;
        inventoryItems = new List<ItemSlotData>();
        gold = 0;
        souls = 0;
        damageBlockCharges = 0;
        dimensionalPouchItems = new List<ItemSlotData>();
        lastCheckpointName = "";
        lastCheckpointPosition = new Vector3Data(0, 0, 0);
        saveTime = DateTime.Now;
        playTimeSeconds = 0;
        destroyedObjectIds = new List<string>();
    }
}

/// <summary>
/// Vector3 ไม่สามารถ Serialize ได้โดยตรง ต้องแปลงเป็น struct
/// </summary>
[System.Serializable]
public struct Vector3Data
{
    public float x;
    public float y;
    public float z;
    
    public Vector3Data(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }
    
    public Vector3Data(Vector3 vector)
    {
        this.x = vector.x;
        this.y = vector.y;
        this.z = vector.z;
    }
    
    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
}

/// <summary>
/// ข้อมูล Item ใน Inventory
/// </summary>
[System.Serializable]
public class ItemSlotData
{
    public string itemName;
    public int quantity;
    
    public ItemSlotData(string itemName, int quantity)
    {
        this.itemName = itemName;
        this.quantity = quantity;
    }
}
