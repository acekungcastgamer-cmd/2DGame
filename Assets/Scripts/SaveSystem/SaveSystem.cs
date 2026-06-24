using UnityEngine;
using System.IO;
using System;

/// <summary>
/// ระบบ Save/Load เกม ใช้ JsonUtility
/// </summary>
public static class SaveSystem
{
    private static string saveDirectory = Application.persistentDataPath + "/Saves/";
    private static string saveFileName = "savegame.json";
    
    /// <summary>
    /// บันทึกเกม
    /// </summary>
    public static void SaveGame(GameData data)
    {
        try
        {
            // สร้างโฟลเดอร์ถ้ายังไม่มี
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
            
            // อัปเดตเวลาบันทึก
            data.saveTime = DateTime.Now;
            
            // แปลงเป็น JSON
            string json = JsonUtility.ToJson(data, true);
            
            // เขียนไฟล์
            string fullPath = saveDirectory + saveFileName;
            File.WriteAllText(fullPath, json);
            
            Debug.Log($"💾 Game Saved! Path: {fullPath}");
            Debug.Log($"Saved: HP={data.playerHealth}, Position={data.playerPosition.ToVector3()}, Items={data.inventoryItems.Count}");
        }
        catch (Exception e)
        {
            Debug.LogError($"❌ Failed to save game: {e.Message}");
        }
    }
    
    /// <summary>
    /// โหลดเกม
    /// </summary>
    public static GameData LoadGame()
    {
        try
        {
            string fullPath = saveDirectory + saveFileName;
            
            if (!File.Exists(fullPath))
            {
                Debug.LogWarning("⚠️ No save file found. Creating new game data.");
                return new GameData(); // สร้างข้อมูลใหม่
            }
            
            // อ่านไฟล์
            string json = File.ReadAllText(fullPath);
            
            // แปลงจาก JSON
            GameData data = JsonUtility.FromJson<GameData>(json);
            
            Debug.Log($"📂 Game Loaded! Path: {fullPath}");
            Debug.Log($"Loaded: HP={data.playerHealth}, Position={data.playerPosition.ToVector3()}, Items={data.inventoryItems.Count}");
            
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"❌ Failed to load game: {e.Message}");
            return new GameData(); // คืนค่าข้อมูลใหม่ถ้า load ไม่ได้
        }
    }
    
    /// <summary>
    /// ตรวจสอบว่ามีไฟล์ save หรือไม่
    /// </summary>
    public static bool HasSaveFile()
    {
        string fullPath = saveDirectory + saveFileName;
        return File.Exists(fullPath);
    }
    
    /// <summary>
    /// ลบไฟล์ save
    /// </summary>
    public static void DeleteSaveFile()
    {
        try
        {
            string fullPath = saveDirectory + saveFileName;
            
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                Debug.Log("🗑️ Save file deleted!");
            }
            else
            {
                Debug.LogWarning("⚠️ No save file to delete.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"❌ Failed to delete save file: {e.Message}");
        }
    }
    
    /// <summary>
    /// ดึงข้อมูลเวลาบันทึกล่าสุด
    /// </summary>
    public static DateTime GetLastSaveTime()
    {
        try
        {
            string fullPath = saveDirectory + saveFileName;
            
            if (File.Exists(fullPath))
            {
                return File.GetLastWriteTime(fullPath);
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"❌ Failed to get save time: {e.Message}");
        }
        
        return DateTime.MinValue;
    }
}
