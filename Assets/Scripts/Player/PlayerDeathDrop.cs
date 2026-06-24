using UnityEngine;

/// <summary>
/// ระบบดรอปเงินเมื่อผู้เล่นตาย (เหมือน Souls-like games)
/// ผู้เล่นจะดรอปเงินบางส่วน และสามารถไปเก็บคืนได้
/// </summary>
public class PlayerDeathDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    [Tooltip("เปอร์เซ็นต์ของเงินที่จะดรอปเมื่อตาย (0-100%)")]
    [Range(0f, 100f)]
    [SerializeField] private float dropPercentage = 50f;

    [Tooltip("จำนวนเงินขั้นต่ำที่จะดรอป (ถ้าน้อยกว่านี้จะไม่ดรอป)")]
    [SerializeField] private int minimumDropAmount = 10;

    [Header("Drop Location")]
    [Tooltip("Prefab ของเงินที่ดรอปเมื่อตาย")]
    [SerializeField] private GameObject deathDropPrefab;

    [Tooltip("จุดที่จะดรอปเงิน (null = ตำแหน่งผู้เล่นตอนตาย)")]
    [SerializeField] private Transform dropPoint;

    [Header("Fallback (Optional)")]
    [Tooltip("ถ้า prefab หายระหว่าง runtime จะลองโหลดจาก Resources path นี้")]
    [SerializeField] private string deathDropResourcesPath = "";

    [Tooltip("ถ้า marker หายระหว่าง runtime จะลองโหลดจาก Resources path นี้")]
    [SerializeField] private string deathMarkerResourcesPath = "";

    [Header("Recovery Settings")]
    [Tooltip("ผู้เล่นต้องไปเก็บเงินคืนด้วยตัวเอง หรือได้คืนอัตโนมัติ")]
    [SerializeField] private bool requireManualRecovery = true;

    [Tooltip("เก็บเงินคืนทั้งหมด หรือแค่ที่ดรอป")]
    [SerializeField] private bool recoverFullAmount = false;

    [Header("Visual Settings")]
    [Tooltip("แสดงเครื่องหมายบนแผนที่")]
    [SerializeField] private GameObject deathMarkerPrefab;

    private GameObject activeDeathDrop;
    private GameObject activeDeathMarker;
    private int droppedGoldAmount = 0;

    private PlayerHealth playerHealth;
    private bool hasDroppedForCurrentDeath = false;
    private GameObject cachedDeathDropPrefab;
    private GameObject cachedDeathMarkerPrefab;

    private void Awake()
    {
        cachedDeathDropPrefab = deathDropPrefab;
        cachedDeathMarkerPrefab = deathMarkerPrefab;
    }

    private void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        EnsurePrefabReferences();
    }

    private void Update()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
            return;
        }

        if (deathDropPrefab == null)
        {
            EnsurePrefabReferences();
        }

        bool isDeadNow = playerHealth.IsDead();

        // ยังไม่ตาย = เตรียมพร้อมดรอปสำหรับรอบตายถัดไป
        if (!isDeadNow)
        {
            hasDroppedForCurrentDeath = false;
            return;
        }

        // ตายอยู่และยังไม่ดรอปรอบนี้
        if (!hasDroppedForCurrentDeath)
        {
            HandlePlayerDeath();
        }
    }

    private void OnDestroy()
    {
        // ไม่มี event subscription ที่ต้องยกเลิก
    }

    /// <summary>
    /// เมื่อผู้เล่นตาย
    /// </summary>
    private void HandlePlayerDeath()
    {
        if (hasDroppedForCurrentDeath) return;

        hasDroppedForCurrentDeath = true;
        DropGold();
    }

    /// <summary>
    /// ดรอปเงินเมื่อตาย
    /// </summary>
    private void DropGold()
    {
        if (CurrencyManager.Instance == null)
        {
            Debug.LogWarning("ไม่พบ CurrencyManager!");
            return;
        }

        int currentGold = CurrencyManager.Instance.CurrentGold;

        if (currentGold < minimumDropAmount)
        {
            Debug.Log("เงินน้อยเกินไป ไม่ดรอป");
            return;
        }

        // คำนวณจำนวนเงินที่จะดรอป
        droppedGoldAmount = Mathf.RoundToInt(currentGold * (dropPercentage / 100f));

        if (droppedGoldAmount < minimumDropAmount)
        {
            droppedGoldAmount = minimumDropAmount;
        }

        // จำกัดไม่ให้เกินเงินที่มี
        droppedGoldAmount = Mathf.Min(droppedGoldAmount, currentGold);

        // หักเงินออกจากผู้เล่น
        CurrencyManager.Instance.SpendGold(droppedGoldAmount);

        Debug.Log($"ผู้เล่นตาย! ดรอปเงิน {droppedGoldAmount} Gold");

        if (requireManualRecovery)
        {
            // สร้าง object ให้เก็บคืน
            SpawnDeathDrop();
        }
        else
        {
            // คืนเงินอัตโนมัติเมื่อ respawn
            // (จะคืนใน Checkpoint/Respawn system)
        }
    }

    /// <summary>
    /// สร้าง object เงินที่ดรอป
    /// </summary>
    private void SpawnDeathDrop()
    {
        EnsurePrefabReferences();

        // ลบ death drop เก่า (ถ้ามี)
        if (activeDeathDrop != null)
        {
            Destroy(activeDeathDrop);
        }

        if (activeDeathMarker != null)
        {
            Destroy(activeDeathMarker);
        }

        // ตำแหน่งดรอป
        Vector3 dropPosition = dropPoint != null ? dropPoint.position : transform.position;

        if (deathDropPrefab != null)
        {
            // สร้าง death drop
            activeDeathDrop = Instantiate(deathDropPrefab, dropPosition, Quaternion.identity);

            // ตั้งค่าจำนวนเงิน
            PlayerDeathDropPickup pickup = activeDeathDrop.GetComponent<PlayerDeathDropPickup>();
            if (pickup != null)
            {
                pickup.goldAmount = droppedGoldAmount;
                pickup.OnCollected += HandleGoldRecovered;
            }
            else
            {
                // ถ้าไม่มี PlayerDeathDropPickup ให้ใช้ GoldPickup แทน
                GoldPickup goldPickup = activeDeathDrop.GetComponent<GoldPickup>();
                if (goldPickup != null)
                {
                    goldPickup.goldAmount = droppedGoldAmount;
                }
            }

            Debug.Log($"สร้าง Death Drop ที่ {dropPosition}");
        }

        // สร้างเครื่องหมายบนแผนที่ (ถ้ามี)
        if (deathMarkerPrefab != null)
        {
            activeDeathMarker = Instantiate(deathMarkerPrefab, dropPosition, Quaternion.identity);
        }
    }

    /// <summary>
    /// เมื่อเก็บเงินคืนสำเร็จ
    /// </summary>
    private void HandleGoldRecovered()
    {
        Debug.Log($"เก็บเงินคืนสำเร็จ! {droppedGoldAmount} Gold");

        // แสดง notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification("เก็บเงินคืนสำเร็จ!", NotificationManager.NotificationType.Success);
        }

        // ลบ marker
        if (activeDeathMarker != null)
        {
            Destroy(activeDeathMarker);
        }

        droppedGoldAmount = 0;
        activeDeathDrop = null;
    }

    /// <summary>
    /// คืนเงินให้ผู้เล่นโดยตรง (ใช้เมื่อ requireManualRecovery = false)
    /// </summary>
    public void RecoverGoldAutomatically()
    {
        if (droppedGoldAmount > 0 && CurrencyManager.Instance != null)
        {
            int amountToRecover = recoverFullAmount ? droppedGoldAmount : Mathf.RoundToInt(droppedGoldAmount * 0.5f);
            
            CurrencyManager.Instance.AddGold(amountToRecover);

            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowNotification($"คืนเงิน {amountToRecover} Gold", NotificationManager.NotificationType.Gold);
            }

            droppedGoldAmount = 0;
        }
    }

    /// <summary>
    /// ลบเงินที่ดรอปทิ้ง (ใช้เมื่อผู้เล่นตายซ้ำก่อนเก็บคืน)
    /// </summary>
    public void ClearDroppedGold()
    {
        if (activeDeathDrop != null)
        {
            Destroy(activeDeathDrop);
        }

        if (activeDeathMarker != null)
        {
            Destroy(activeDeathMarker);
        }

        droppedGoldAmount = 0;
    }

    public void NotifyRespawn()
    {
        hasDroppedForCurrentDeath = false;
        EnsurePrefabReferences();
    }

    private void EnsurePrefabReferences()
    {
        if (deathDropPrefab == null && cachedDeathDropPrefab != null)
        {
            deathDropPrefab = cachedDeathDropPrefab;
        }

        if (deathMarkerPrefab == null && cachedDeathMarkerPrefab != null)
        {
            deathMarkerPrefab = cachedDeathMarkerPrefab;
        }

        if (deathDropPrefab == null && !string.IsNullOrEmpty(deathDropResourcesPath))
        {
            deathDropPrefab = Resources.Load<GameObject>(deathDropResourcesPath);
            if (deathDropPrefab != null)
            {
                cachedDeathDropPrefab = deathDropPrefab;
            }
        }

        if (deathMarkerPrefab == null && !string.IsNullOrEmpty(deathMarkerResourcesPath))
        {
            deathMarkerPrefab = Resources.Load<GameObject>(deathMarkerResourcesPath);
            if (deathMarkerPrefab != null)
            {
                cachedDeathMarkerPrefab = deathMarkerPrefab;
            }
        }
    }
}
