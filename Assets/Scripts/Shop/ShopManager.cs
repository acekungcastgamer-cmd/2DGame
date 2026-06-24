using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// ระบบร้านค้า - จัดการการซื้อ/ขายไอเท็ม
/// </summary>
public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("Shop Data")]
    [SerializeField] private ShopData currentShop;

    [Header("UI References")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private TextMeshProUGUI shopNameText;
    [SerializeField] private TextMeshProUGUI playerGoldText;
    [SerializeField] private Transform shopItemsContainer;
    [SerializeField] private GameObject shopItemPrefab;

    [Header("Buttons")]
    [SerializeField] private Button buyTabButton;
    [SerializeField] private Button sellTabButton;
    [SerializeField] private Button closeButton;

    private enum ShopMode
    {
        Buy,
        Sell
    }

    private bool isShopOpen = false;

    private ShopMode currentMode = ShopMode.Buy;
    private List<GameObject> spawnedShopItems = new List<GameObject>();

    private Inventory playerInventory;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        playerInventory = FindFirstObjectByType<Inventory>();

        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        // Setup buttons
        if (buyTabButton != null)
            buyTabButton.onClick.AddListener(() => SwitchMode(ShopMode.Buy));
        
        if (sellTabButton != null)
            sellTabButton.onClick.AddListener(() => SwitchMode(ShopMode.Sell));

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseShop);

        // Subscribe to gold changes
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged += HandleGoldChanged;
        }

        SoulCurrencyManager.Instance.OnSoulsChanged += HandleSoulsChanged;
    }

    private void OnDestroy()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged -= HandleGoldChanged;
        }

        SoulCurrencyManager soulManager = SoulCurrencyManager.ExistingInstance;
        if (soulManager != null)
        {
            soulManager.OnSoulsChanged -= HandleSoulsChanged;
        }

        if (isShopOpen)
        {
            CursorVisibilityManager.ReleaseShowCursor();
            isShopOpen = false;
        }
    }

    /// <summary>
    /// เปิดร้านค้า
    /// </summary>
    public void OpenShop(ShopData shop = null)
    {
        if (shop != null)
        {
            currentShop = shop;
        }

        if (currentShop == null)
        {
            Debug.LogWarning("ไม่มีข้อมูลร้านค้า!");
            return;
        }

        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }

        if (!isShopOpen)
        {
            isShopOpen = true;
            CursorVisibilityManager.RequestShowCursor();
        }

        // Update shop name
        if (shopNameText != null)
        {
            shopNameText.text = currentShop.shopName;
        }

        // แสดงสินค้า
        SwitchMode(ShopMode.Buy);

        // Pause game (ถ้าต้องการ)
        Time.timeScale = 0f;

        RefreshCurrencyDisplay();
    }

    private void Update()
    {
        if (isShopOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseShop();
        }
    }

    /// <summary>
    /// ปิดร้านค้า
    /// </summary>
    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        // Resume game
        Time.timeScale = 1f;

        if (isShopOpen)
        {
            isShopOpen = false;
            CursorVisibilityManager.ReleaseShowCursor();
        }

        ClearShopItems();
    }

    /// <summary>
    /// เปลี่ยนโหมด (ซื้อ/ขาย)
    /// </summary>
    private void SwitchMode(ShopMode mode)
    {
        currentMode = mode;

        ClearShopItems();

        if (currentMode == ShopMode.Buy)
        {
            DisplayBuyItems();
        }
        else
        {
            DisplaySellItems();
        }
    }

    /// <summary>
    /// แสดงสินค้าที่ซื้อได้
    /// </summary>
    private void DisplayBuyItems()
    {
        if (currentShop == null || currentShop.items == null) return;

        foreach (var shopItem in currentShop.items)
        {
            if (!shopItem.isUnlocked) continue;
            if (shopItem.stock == 0) continue;

            CreateShopItemUI(shopItem, true);
        }
    }

    /// <summary>
    /// แสดงไอเท็มที่ขายได้ (จาก Inventory)
    /// </summary>
    private void DisplaySellItems()
    {
        if (playerInventory == null) return;

        // Note: ต้องปรับ Inventory.cs ให้เข้าถึง items ได้
        // หรือเพิ่ม method GetAllItems()
        
        // ตัวอย่าง:for (int i = 0; i < playerInventory.slots.Count; i++)
        // {
        //     if (playerInventory.slots[i] != null)
        //     {
        //         CreateSellItemUI(playerInventory.slots[i], i);
        //     }
        // }

        Debug.Log("แสดงรายการขาย (ต้องปรับ Inventory.cs)");
    }

    /// <summary>
    /// สร้าง UI สินค้า
    /// </summary>
    private void CreateShopItemUI(ShopItem shopItem, bool isBuyMode)
    {
        if (shopItemPrefab == null || shopItemsContainer == null) return;

        GameObject itemUI = Instantiate(shopItemPrefab, shopItemsContainer);
        spawnedShopItems.Add(itemUI);

        // ตั้งค่า UI
        ShopItemUI itemComponent = itemUI.GetComponent<ShopItemUI>();
        if (itemComponent != null)
        {
            int price = isBuyMode ? currentShop.GetFinalBuyPrice(shopItem.price) : currentShop.GetSellPrice(shopItem.price);
            itemComponent.Setup(shopItem.item, price, shopItem.stock, isBuyMode, shopItem.currencyType,
                () => OnItemClicked(shopItem, isBuyMode));
        }
    }

    /// <summary>
    /// เมื่อคลิกสินค้า
    /// </summary>
    private void OnItemClicked(ShopItem shopItem, bool isBuyMode)
    {
        if (isBuyMode)
        {
            BuyItem(shopItem);
        }
        else
        {
            SellItem(shopItem.item, 1);
        }
    }

    /// <summary>
    /// ซื้อสินค้า
    /// </summary>
    public bool BuyItem(ShopItem shopItem)
    {
        if (playerInventory == null)
            return false;

        int finalPrice = currentShop.GetFinalBuyPrice(shopItem.price);

        // ตรวจสอบเงิน
        if (!HasEnoughCurrency(shopItem.currencyType, finalPrice))
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowNotification($"{GetCurrencyLabel(shopItem.currencyType)} ไม่พอ!", NotificationManager.NotificationType.Error);
            }
            return false;
        }

        // ตรวจสอบ Inventory ว่าเต็มไหม
        if (!playerInventory.CanAddItem(shopItem.item))
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowNotification("กระเป๋าเต็ม!", NotificationManager.NotificationType.Warning);
            }
            return false;
        }

        // หักเงิน
        if (SpendCurrency(shopItem.currencyType, finalPrice))
        {
            // เพิ่มไอเท็มเข้า Inventory
            playerInventory.AddItem(shopItem.item);

            // ลดสต็อก
            if (shopItem.stock > 0)
            {
                shopItem.stock--;
            }

            // แจ้งเตือน
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowNotification($"ซื้อ {shopItem.item.itemName} สำเร็จ!", NotificationManager.NotificationType.Success);
            }

            // Refresh UI
            SwitchMode(currentMode);

            return true;
        }

        return false;
    }

    /// <summary>
    /// ขายสินค้า
    /// </summary>
    public bool SellItem(Item item, int amount = 1)
    {
        if (playerInventory == null)
            return false;

        // หาราคาขาย
        int sellPrice = 0;
        ShopCurrencyType currencyType = ShopCurrencyType.Gold;
        foreach (var shopItem in currentShop.items)
        {
            if (shopItem.item == item)
            {
                sellPrice = currentShop.GetSellPrice(shopItem.price);
                currencyType = shopItem.currencyType;
                break;
            }
        }

        if (sellPrice <= 0)
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowNotification("ไม่สามารถขายไอเท็มนี้ได้!", NotificationManager.NotificationType.Error);
            }
            return false;
        }

        // ลบไอเท็มจาก Inventory
        if (playerInventory.RemoveItem(item))
        {
            AddCurrency(currencyType, sellPrice);

            // แจ้งเตือน
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowNotification($"ขาย {item.itemName} ได้ {sellPrice} {GetCurrencyLabel(currencyType)}", NotificationManager.NotificationType.Success);
            }

            // Refresh UI
            SwitchMode(currentMode);

            return true;
        }

        return false;
    }

    /// <summary>
    /// อัพเดทแสดงเงิน
    /// </summary>
    private void HandleGoldChanged(int amount)
    {
        RefreshCurrencyDisplay();
    }

    private void HandleSoulsChanged(int amount)
    {
        RefreshCurrencyDisplay();
    }

    private void RefreshCurrencyDisplay()
    {
        if (playerGoldText == null)
        {
            return;
        }

        int gold = CurrencyManager.Instance != null ? CurrencyManager.Instance.CurrentGold : 0;
        playerGoldText.text = $"Souls: {gold:N0}";
    }

    private bool HasEnoughCurrency(ShopCurrencyType currencyType, int amount)
    {
        if (currencyType == ShopCurrencyType.Souls)
        {
            return SoulCurrencyManager.Instance != null && SoulCurrencyManager.Instance.HasEnoughSouls(amount);
        }

        return CurrencyManager.Instance != null && CurrencyManager.Instance.HasEnoughGold(amount);
    }

    private bool SpendCurrency(ShopCurrencyType currencyType, int amount)
    {
        if (currencyType == ShopCurrencyType.Souls)
        {
            bool spentSouls = SoulCurrencyManager.Instance != null && SoulCurrencyManager.Instance.SpendSouls(amount);
            if (spentSouls && NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowSoulsSpent(amount);
            }

            return spentSouls;
        }

        bool spentGold = CurrencyManager.Instance != null && CurrencyManager.Instance.SpendGold(amount);
        if (spentGold && NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowGoldSpent(amount);
        }

        return spentGold;
    }

    private void AddCurrency(ShopCurrencyType currencyType, int amount)
    {
        if (currencyType == ShopCurrencyType.Souls)
        {
            SoulCurrencyManager.Instance.AddSouls(amount);
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowSoulsGained(amount);
            }

            return;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.AddGold(amount);
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowGoldGained(amount);
            }
        }
    }

    private string GetCurrencyLabel(ShopCurrencyType currencyType)
    {
        return currencyType == ShopCurrencyType.Souls ? "Souls" : "Gold";
    }

    /// <summary>
    /// ลบ shop items UI
    /// </summary>
    private void ClearShopItems()
    {
        foreach (var item in spawnedShopItems)
        {
            Destroy(item);
        }
        spawnedShopItems.Clear();
    }
}
