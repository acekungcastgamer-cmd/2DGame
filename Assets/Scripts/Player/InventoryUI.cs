using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// จัดการ UI กระเป๋าและการแสดงไอเท็ม
/// </summary>
public class InventoryUI : MonoBehaviour
{
    public static bool IsAnyInventoryOpen { get; private set; }

    [Header("UI References")]
    public GameObject inventoryPanel;
    public Transform slotsContainer;
    public GameObject slotPrefab;
    
    [Header("Settings")]
    public KeyCode toggleKey = KeyCode.I;
    public KeyCode closeKey = KeyCode.Escape;
    [Min(1)] public int displaySlotCount = 9;
    [Min(1)] public int gridColumns = 3;
    public bool pauseGameWhenOpen = true;
    public bool autoCreateUIIfMissing = true;
    
    private Inventory inventory;
    private List<InventorySlotUI> slotUIs = new List<InventorySlotUI>();
    private bool isOpen = false;
    
    void Start()
    {
        inventory = GetComponent<Inventory>();
        IsAnyInventoryOpen = false;

        EnsureEventSystem();

        if (autoCreateUIIfMissing && (inventoryPanel == null || slotsContainer == null))
        {
            BuildRuntimeInventoryUI();
        }

        if (autoCreateUIIfMissing && slotPrefab == null)
        {
            slotPrefab = BuildRuntimeSlotTemplate();
        }

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }

        // สร้าง UI slots
        if (inventory != null && slotsContainer != null && slotPrefab != null)
        {
            CreateSlots();
        }

        CursorVisibilityManager.ForceGameplayCursorHidden();
    }
    
    void Update()
    {
        // กด I เพื่อเปิด/ปิดกระเป๋า
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }

        if (isOpen && Input.GetKeyDown(closeKey))
        {
            CloseInventory();
        }
        
        // อัปเดต UI ทุกเฟรม (เมื่อเปิดอยู่)
        if (isOpen)
        {
            RefreshUI();
        }
    }
    
    /// <summary>
    /// เปิด/ปิดกระเป๋า
    /// </summary>
    public void ToggleInventory()
    {
        SetInventoryOpen(!isOpen, true);
    }

    public void CloseInventory()
    {
        if (!isOpen)
            return;

        SetInventoryOpen(false, true);
    }
    
    /// <summary>
    /// สร้าง UI slots ตามจำนวนช่องในกระเป๋า
    /// </summary>
    void CreateSlots()
    {
        List<InventorySlotUI> discoveredSlots = new List<InventorySlotUI>();

        for (int i = 0; i < slotsContainer.childCount; i++)
        {
            InventorySlotUI existingSlot = slotsContainer.GetChild(i).GetComponent<InventorySlotUI>();
            if (existingSlot != null)
            {
                discoveredSlots.Add(existingSlot);
            }
        }

        int targetSlotCount = Mathf.Max(1, displaySlotCount);
        for (int i = discoveredSlots.Count; i < targetSlotCount; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, slotsContainer);
            slotObj.name = $"Slot_{i + 1}";
            slotObj.SetActive(true);

            InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();
            if (slotUI != null)
            {
                discoveredSlots.Add(slotUI);
            }
        }

        slotUIs.Clear();
        for (int i = 0; i < discoveredSlots.Count; i++)
        {
            bool shouldShow = i < targetSlotCount;
            discoveredSlots[i].gameObject.SetActive(shouldShow);

            if (!shouldShow)
                continue;

            discoveredSlots[i].SetInventory(inventory);
            discoveredSlots[i].Clear();
            slotUIs.Add(discoveredSlots[i]);
        }
    }
    
    /// <summary>
    /// อัปเดต UI ให้ตรงกับไอเท็มในกระเป๋า
    /// </summary>
    void RefreshUI()
    {
        if (inventory == null) return;
        
        List<ItemSlot> items = inventory.GetItems();
        
        // อัปเดตแต่ละ slot
        for (int i = 0; i < slotUIs.Count; i++)
        {
            if (i < items.Count)
            {
                slotUIs[i].SetItem(items[i].item, items[i].amount);
            }
            else
            {
                slotUIs[i].Clear();
            }
        }
    }

    void SetInventoryOpen(bool open, bool printLog)
    {
        isOpen = open;
        IsAnyInventoryOpen = isOpen;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(isOpen);
        }

        if (isOpen)
        {
            RefreshUI();
            if (pauseGameWhenOpen)
                Time.timeScale = 0f;

            CursorVisibilityManager.RequestShowCursor();
            if (printLog)
                Debug.Log("📦 เปิดกระเป๋า");
        }
        else
        {
            if (pauseGameWhenOpen)
                Time.timeScale = 1f;

            CursorVisibilityManager.ReleaseShowCursor();
            if (printLog)
                Debug.Log("📦 ปิดกระเป๋า");
        }
    }

    void EnsureEventSystem()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null)
            return;

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    void BuildRuntimeInventoryUI()
    {
        GameObject canvasObj = GameObject.Find("InventoryRuntimeCanvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("InventoryRuntimeCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
        }

        GameObject root = new GameObject("InventoryPanelRuntime");
        root.transform.SetParent(canvasObj.transform, false);

        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        Image dimBg = root.AddComponent<Image>();
        dimBg.color = new Color(0f, 0f, 0f, 0.4f);

        GameObject frame = new GameObject("InventoryFrame");
        frame.transform.SetParent(root.transform, false);

        RectTransform frameRect = frame.AddComponent<RectTransform>();
        frameRect.anchorMin = new Vector2(0.5f, 0.5f);
        frameRect.anchorMax = new Vector2(0.5f, 0.5f);
        frameRect.pivot = new Vector2(0.5f, 0.5f);
        frameRect.sizeDelta = new Vector2(760f, 860f);

        Image frameImage = frame.AddComponent<Image>();
        frameImage.color = new Color(0.92f, 0.75f, 0.53f, 0.98f);
        Outline outerBorder = frame.AddComponent<Outline>();
        outerBorder.effectColor = new Color(0.20f, 0.10f, 0.12f, 1f);
        outerBorder.effectDistance = new Vector2(4f, -4f);
        Shadow innerBorder = frame.AddComponent<Shadow>();
        innerBorder.effectColor = new Color(0.10f, 0.18f, 0.25f, 0.7f);
        innerBorder.effectDistance = new Vector2(-2f, 2f);

        CreateLegacyLabel(frame.transform, "Inventory", 48, new Color(0.14f, 0.19f, 0.24f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(460f, 72f));
        CreateLegacyLabel(frame.transform, "I = Close | Esc = Close", 24, new Color(0.18f, 0.24f, 0.28f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 42f), new Vector2(520f, 46f));

        GameObject gridObj = new GameObject("SlotsContainer");
        gridObj.transform.SetParent(frame.transform, false);

        RectTransform gridRect = gridObj.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.5f, 0.5f);
        gridRect.anchorMax = new Vector2(0.5f, 0.5f);
        gridRect.pivot = new Vector2(0.5f, 0.5f);
        gridRect.sizeDelta = new Vector2(520f, 520f);
        gridRect.anchoredPosition = new Vector2(0f, -10f);

        GridLayoutGroup grid = gridObj.AddComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Mathf.Max(1, gridColumns);
        grid.cellSize = new Vector2(140f, 140f);
        grid.spacing = new Vector2(32f, 28f);
        grid.childAlignment = TextAnchor.MiddleCenter;

        inventoryPanel = root;
        slotsContainer = gridObj.transform;
    }

    GameObject BuildRuntimeSlotTemplate()
    {
        GameObject slotObj = new GameObject("RuntimeSlotPrefab");
        slotObj.transform.SetParent(transform, false);

        RectTransform slotRect = slotObj.AddComponent<RectTransform>();
        slotRect.sizeDelta = new Vector2(140f, 140f);

        Image slotBg = slotObj.AddComponent<Image>();
        slotBg.color = new Color(0.17f, 0.15f, 0.18f, 0.92f);

        Outline frame = slotObj.AddComponent<Outline>();
        frame.effectColor = new Color(0.93f, 0.70f, 0.18f, 1f);
        frame.effectDistance = new Vector2(3f, -3f);

        Button slotButton = slotObj.AddComponent<Button>();
        slotButton.targetGraphic = slotBg;

        ColorBlock colors = slotButton.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 1f, 1f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.selectedColor = new Color(1f, 1f, 1f, 1f);
        colors.disabledColor = new Color(0.65f, 0.65f, 0.65f, 0.85f);
        slotButton.colors = colors;

        GameObject iconObj = new GameObject("ItemIcon");
        iconObj.transform.SetParent(slotObj.transform, false);

        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.sizeDelta = new Vector2(84f, 84f);
        iconRect.anchoredPosition = new Vector2(0f, 8f);

        Image iconImage = iconObj.AddComponent<Image>();
        iconImage.preserveAspect = true;
        iconImage.enabled = false;

        GameObject amountObj = new GameObject("AmountText");
        amountObj.transform.SetParent(slotObj.transform, false);

        RectTransform amountRect = amountObj.AddComponent<RectTransform>();
        amountRect.anchorMin = new Vector2(1f, 0f);
        amountRect.anchorMax = new Vector2(1f, 0f);
        amountRect.pivot = new Vector2(1f, 0f);
        amountRect.anchoredPosition = new Vector2(-10f, 10f);
        amountRect.sizeDelta = new Vector2(68f, 34f);

        TextMeshProUGUI amountText = amountObj.AddComponent<TextMeshProUGUI>();
        amountText.text = string.Empty;
        amountText.fontSize = 28;
        amountText.alignment = TextAlignmentOptions.BottomRight;
        amountText.color = Color.white;
        amountText.textWrappingMode = TextWrappingModes.NoWrap;
        amountText.enabled = false;

        InventorySlotUI slotUI = slotObj.AddComponent<InventorySlotUI>();
        slotUI.itemIcon = iconImage;
        slotUI.amountText = amountText;
        slotUI.useButton = slotButton;

        slotObj.SetActive(false);
        return slotObj;
    }

    void CreateLegacyLabel(Transform parent, string content, int size, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 dimensions)
    {
        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(parent, false);

        Text label = textObj.AddComponent<Text>();
        label.text = content;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;

        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
    }

    void OnDisable()
    {
        if (isOpen)
        {
            isOpen = false;
            CursorVisibilityManager.ReleaseShowCursor();
        }

        IsAnyInventoryOpen = false;

        if (pauseGameWhenOpen)
        {
            Time.timeScale = 1f;
        }
    }
}
