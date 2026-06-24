using UnityEngine;
using System;

/// <summary>
/// ระบบจัดการเงินของผู้เล่น (Gold/Coins)
/// รองรับการเพิ่ม/ลด/ตรวจสอบเงิน พร้อม Event Callback
/// </summary>
public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [Header("Currency Settings")]
    [SerializeField] private int currentGold = 0;
    [SerializeField] private int maxGold = 999999;

    [Header("Starting Gold")]
    [Tooltip("จำนวนเงินเริ่มต้นเมื่อเริ่มเกมใหม่")]
    [SerializeField] private int startingGold = 100;

    // Events
    public event Action<int> OnGoldChanged;  // เมื่อเงินเปลี่ยน (ส่งจำนวนเงินใหม่)
    public event Action<int> OnGoldAdded;    // เมื่อได้รับเงิน (ส่งจำนวนที่ได้)
    public event Action<int> OnGoldSpent;    // เมื่อใช้เงิน (ส่งจำนวนที่ใช้)

    public int CurrentGold => currentGold;
    public int MaxGold => maxGold;

    private void Awake()
    {
        // Singleton Pattern
        if (Instance == null)
        {
            Instance = this;

            // DontDestroyOnLoad works only on root objects, so detach if needed.
            if (transform.parent != null)
            {
                transform.SetParent(null, true);
            }

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogWarning($"CurrencyManager duplicate detected on '{gameObject.name}'. Removing duplicate component.");
            Destroy(this);
            return;
        }
    }

    private void Start()
    {
        // โหลดเงินจาก SaveSystem ถ้ามี
        LoadGold();
    }

    /// <summary>
    /// เพิ่มเงิน
    /// </summary>
    public bool AddGold(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("ไม่สามารถเพิ่มเงินติดลบหรือ 0 ได้!");
            return false;
        }

        int newAmount = Mathf.Min(currentGold + amount, maxGold);
        int actualAdded = newAmount - currentGold;

        if (actualAdded > 0)
        {
            currentGold = newAmount;
            OnGoldAdded?.Invoke(actualAdded);
            OnGoldChanged?.Invoke(currentGold);

            Debug.Log($"ได้รับ {actualAdded} Gold (รวม: {currentGold})");
            return true;
        }

        Debug.LogWarning("เงินเต็มแล้ว!");
        return false;
    }

    /// <summary>
    /// ลดเงิน (ใช้จ่าย)
    /// </summary>
    public bool SpendGold(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("ไม่สามารถใช้จ่ายเงินติดลบหรือ 0 ได้!");
            return false;
        }

        if (currentGold >= amount)
        {
            currentGold -= amount;
            OnGoldSpent?.Invoke(amount);
            OnGoldChanged?.Invoke(currentGold);

            Debug.Log($"ใช้จ่าย {amount} Gold (เหลือ: {currentGold})");
            return true;
        }

        Debug.LogWarning($"เงินไม่พอ! ต้องการ {amount} แต่มี {currentGold}");
        return false;
    }

    /// <summary>
    /// ตรวจสอบว่ามีเงินพอหรือไม่
    /// </summary>
    public bool HasEnoughGold(int amount)
    {
        return currentGold >= amount;
    }

    /// <summary>
    /// ตั้งค่าเงินโดยตรง (ใช้เฉพาะเมื่อโหลด Save)
    /// </summary>
    public void SetGold(int amount)
    {
        currentGold = Mathf.Clamp(amount, 0, maxGold);
        OnGoldChanged?.Invoke(currentGold);
    }

    /// <summary>
    /// รีเซ็ตเงินเป็นค่าเริ่มต้น
    /// </summary>
    public void ResetGold()
    {
        currentGold = startingGold;
        OnGoldChanged?.Invoke(currentGold);
        Debug.Log($"รีเซ็ตเงินเป็น {startingGold} Gold");
    }

    /// <summary>
    /// โหลดเงินจาก SaveSystem
    /// </summary>
    private void LoadGold()
    {
        // ตรวจสอบว่ามีไฟล์ Save หรือไม่
        if (SaveSystem.HasSaveFile())
        {
            GameData data = SaveSystem.LoadGame();
            if (data != null)
            {
                SetGold(data.gold);
                Debug.Log($"โหลดเงิน: {data.gold} Gold");
                return;
            }
        }

        // ถ้าไม่มี Save ให้ใช้ค่าเริ่มต้น
        ResetGold();
    }

    /// <summary>
    /// บันทึกเงิน (เรียกจาก GameManager)
    /// </summary>
    public void SaveGold()
    {
        // SaveSystem static class จะเรียกจาก GameManager
        // ที่นี่แค่ log
        Debug.Log($"บันทึกเงิน: {currentGold} Gold");
    }

    // สำหรับ Debug
    private void OnGUI()
    {
        if (Debug.isDebugBuild)
        {
            GUI.Label(new Rect(10, 10, 200, 20), $"Gold: {currentGold} / {maxGold}");
        }
    }
}
