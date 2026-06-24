using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// สร้าง UI กระเป๋าอัตโนมัติ - ไม่ต้องสร้างเอง!
/// แค่เพิ่ม Component นี้เข้ากับ Player
/// </summary>
public class SimpleInventoryUI : MonoBehaviour
{
    [Header("Settings")]
    public KeyCode toggleKey = KeyCode.I;
    public int maxDisplaySlots = 10;
    
    private Inventory inventory;
    private GameObject canvasObj;
    private GameObject panelObj;
    private GameObject itemListObj;
    private bool isOpen = false;
    private List<GameObject> itemDisplays = new List<GameObject>();
    
    void Start()
    {
        inventory = GetComponent<Inventory>();
        CreateUI();
    }
    
    void Update()
    {
        // กด I เพื่อเปิด/ปิดกระเป๋า (ใช้ GetKeyDown แบบ unscaled time)
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }
        
        // อัปเดต UI เมื่อเปิดอยู่ (ใช้ unscaled delta time เพราะ time.scale = 0)
        if (isOpen)
        {
            UpdateInventoryDisplay();
        }
    }
    
    /// <summary>
    /// สร้าง UI อัตโนมัติ
    /// </summary>
    void CreateUI()
    {
        // สร้าง EventSystem (จำเป็นสำหรับ UI Buttons)
        if (GameObject.Find("EventSystem") == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            Debug.Log("✅ EventSystem ถูกสร้างอัตโนมัติ");
        }
        
        // 1. สร้าง Canvas (ถ้ายังไม่มี)
        canvasObj = GameObject.Find("InventoryCanvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("InventoryCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // 2. สร้าง Panel พื้นหลัง
        panelObj = new GameObject("InventoryPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        
        Image panelBg = panelObj.AddComponent<Image>();
        panelBg.color = new Color(0, 0, 0, 0.85f);
        
        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(600, 500);
        
        // 3. สร้าง Header
        GameObject header = new GameObject("Header");
        header.transform.SetParent(panelObj.transform, false);
        
        Text headerText = header.AddComponent<Text>();
        headerText.text = "กระเป๋า (Inventory)";
        headerText.fontSize = 32;
        headerText.alignment = TextAnchor.MiddleCenter;
        headerText.color = Color.white;
        headerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        RectTransform headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0, 1);
        headerRect.anchorMax = new Vector2(1, 1);
        headerRect.pivot = new Vector2(0.5f, 1);
        headerRect.anchoredPosition = new Vector2(0, -20);
        headerRect.sizeDelta = new Vector2(-40, 50);
        
        // 4. สร้าง Close Button
        GameObject closeBtn = new GameObject("CloseButton");
        closeBtn.transform.SetParent(panelObj.transform, false);
        
        Button closeBtnComp = closeBtn.AddComponent<Button>();
        Image closeBtnImg = closeBtn.AddComponent<Image>();
        closeBtnImg.color = new Color(0.8f, 0.2f, 0.2f, 1f);
        
        GameObject closeBtnText = new GameObject("Text");
        closeBtnText.transform.SetParent(closeBtn.transform, false);
        Text closeText = closeBtnText.AddComponent<Text>();
        closeText.text = "X";
        closeText.fontSize = 28;
        closeText.alignment = TextAnchor.MiddleCenter;
        closeText.color = Color.white;
        closeText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        RectTransform closeTextRect = closeBtnText.GetComponent<RectTransform>();
        closeTextRect.anchorMin = Vector2.zero;
        closeTextRect.anchorMax = Vector2.one;
        closeTextRect.sizeDelta = Vector2.zero;
        
        RectTransform closeBtnRect = closeBtn.GetComponent<RectTransform>();
        closeBtnRect.anchorMin = new Vector2(1, 1);
        closeBtnRect.anchorMax = new Vector2(1, 1);
        closeBtnRect.pivot = new Vector2(1, 1);
        closeBtnRect.anchoredPosition = new Vector2(-10, -10);
        closeBtnRect.sizeDelta = new Vector2(40, 40);
        
        closeBtnComp.onClick.AddListener(() => ToggleInventory());
        
        // 5. สร้าง Scroll View
        itemListObj = new GameObject("ItemList");
        itemListObj.transform.SetParent(panelObj.transform, false);
        
        RectTransform listRect = itemListObj.AddComponent<RectTransform>();
        listRect.anchorMin = new Vector2(0, 0);
        listRect.anchorMax = new Vector2(1, 1);
        listRect.pivot = new Vector2(0.5f, 0.5f);
        listRect.offsetMin = new Vector2(20, 60);
        listRect.offsetMax = new Vector2(-20, -80);
        
        VerticalLayoutGroup layout = itemListObj.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 10;
        layout.padding = new RectOffset(10, 10, 10, 10);
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        
        // 6. สร้าง Info Text
        GameObject infoObj = new GameObject("InfoText");
        infoObj.transform.SetParent(panelObj.transform, false);
        
        Text infoText = infoObj.AddComponent<Text>();
        infoText.text = "กด I เพื่อปิด | กดปุ่มเพื่อใช้ไอเท็ม";
        infoText.fontSize = 16;
        infoText.alignment = TextAnchor.MiddleCenter;
        infoText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
        infoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        RectTransform infoRect = infoObj.GetComponent<RectTransform>();
        infoRect.anchorMin = new Vector2(0, 0);
        infoRect.anchorMax = new Vector2(1, 0);
        infoRect.pivot = new Vector2(0.5f, 0);
        infoRect.anchoredPosition = new Vector2(0, 10);
        infoRect.sizeDelta = new Vector2(-40, 40);
        
        panelObj.SetActive(false);
        Debug.Log("✅ UI กระเป๋าถูกสร้างอัตโนมัติเรียบร้อย!");
    }
    
    /// <summary>
    /// เปิด/ปิดกระเป๋า
    /// </summary>
    void ToggleInventory()
    {
        isOpen = !isOpen;
        panelObj.SetActive(isOpen);
        
        if (isOpen)
        {
            UpdateInventoryDisplay();
            Time.timeScale = 0f; // หยุดเวลา (pause เกม)
            Debug.Log("📦 เปิดกระเป๋า (เกมหยุดชั่วคราว)");
        }
        else
        {
            Time.timeScale = 1f; // เล่นเกมต่อ
            Debug.Log("📦 ปิดกระเป๋า (เกมดำเนินต่อ)");
        }
    }
    
    /// <summary>
    /// อัปเดตรายการไอเท็มที่แสดง
    /// </summary>
    void UpdateInventoryDisplay()
    {
        if (inventory == null) return;
        
        // ลบ items เก่าทั้งหมด
        foreach (GameObject obj in itemDisplays)
        {
            Destroy(obj);
        }
        itemDisplays.Clear();
        
        List<ItemSlot> items = inventory.GetItems();
        
        if (items.Count == 0)
        {
            // แสดงข้อความกระเป๋าว่าง
            GameObject emptyObj = CreateTextDisplay("(กระเป๋าว่างเปล่า)", 20);
            itemDisplays.Add(emptyObj);
        }
        else
        {
            // แสดงแต่ละไอเท็ม
            foreach (ItemSlot slot in items)
            {
                GameObject itemObj = CreateItemDisplay(slot);
                itemDisplays.Add(itemObj);
            }
        }
    }
    
    /// <summary>
    /// สร้าง Text แสดงข้อความธรรมดา
    /// </summary>
    GameObject CreateTextDisplay(string text, int fontSize)
    {
        GameObject obj = new GameObject("EmptyText");
        obj.transform.SetParent(itemListObj.transform, false);
        
        Text tmp = obj.AddComponent<Text>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAnchor.MiddleCenter;
        tmp.color = new Color(0.6f, 0.6f, 0.6f, 1f);
        tmp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(0, 40);
        
        return obj;
    }
    
    /// <summary>
    /// สร้างแถวแสดงไอเท็ม + ปุ่มใช้
    /// </summary>
    GameObject CreateItemDisplay(ItemSlot slot)
    {
        // Container
        GameObject container = new GameObject($"Item_{slot.item.itemName}");
        container.transform.SetParent(itemListObj.transform, false);
        
        Image bg = container.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        
        RectTransform containerRect = container.GetComponent<RectTransform>();
        containerRect.sizeDelta = new Vector2(0, 60);
        
        HorizontalLayoutGroup hLayout = container.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.padding = new RectOffset(10, 10, 10, 10);
        hLayout.childAlignment = TextAnchor.MiddleLeft;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = true;
        
        // Icon (ถ้ามี)
        if (slot.item.icon != null)
        {
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(container.transform, false);
            
            Image iconImg = iconObj.AddComponent<Image>();
            iconImg.sprite = slot.item.icon;
            iconImg.preserveAspect = true;
            
            LayoutElement iconLayout = iconObj.AddComponent<LayoutElement>();
            iconLayout.preferredWidth = 40;
            iconLayout.preferredHeight = 40;
            iconLayout.flexibleWidth = 0;
        }
        
        // Text (ชื่อ + จำนวน)
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(container.transform, false);
        
        Text itemText = textObj.AddComponent<Text>();
        itemText.text = $"{slot.item.itemName} x{slot.amount}";
        itemText.fontSize = 20;
        itemText.alignment = TextAnchor.MiddleLeft;
        itemText.color = Color.white;
        itemText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        LayoutElement textLayout = textObj.AddComponent<LayoutElement>();
        textLayout.flexibleWidth = 1;
        
        // Use Button
        GameObject btnObj = new GameObject("UseButton");
        btnObj.transform.SetParent(container.transform, false);
        
        Button btn = btnObj.AddComponent<Button>();
        btn.interactable = true; // ตรวจสอบว่าปุ่มกดได้
        btn.transition = Selectable.Transition.ColorTint;
        
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.6f, 0.2f, 1f);
        btnImg.raycastTarget = true; // สำคัญ! เพื่อให้รับ click ได้
        
        GameObject btnTextObj = new GameObject("Text");
        btnTextObj.transform.SetParent(btnObj.transform, false);
        
        Text btnText = btnTextObj.AddComponent<Text>();
        btnText.text = "ใช้";
        btnText.fontSize = 18;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = Color.white;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        RectTransform btnTextRect = btnTextObj.GetComponent<RectTransform>();
        btnTextRect.anchorMin = Vector2.zero;
        btnTextRect.anchorMax = Vector2.one;
        btnTextRect.sizeDelta = Vector2.zero;
        
        LayoutElement btnLayout = btnObj.AddComponent<LayoutElement>();
        btnLayout.preferredWidth = 80;
        btnLayout.flexibleWidth = 0;
        
        // เมื่อกดปุ่ม Use
        Item itemToUse = slot.item;
        btn.onClick.AddListener(() => {
            Debug.Log($"🎯 กดใช้ไอเท็ม: {itemToUse.itemName}");
            if (inventory != null)
            {
                inventory.UseItem(itemToUse);
                UpdateInventoryDisplay(); // รีเฟรช UI
            }
            else
            {
                Debug.LogError("Inventory is null!");
            }
        });
        
        return container;
    }
}
