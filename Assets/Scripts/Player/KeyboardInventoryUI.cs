using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// ระบบกระเป๋าแบบง่าย - ใช้คีย์บอร์ดแทนการคลิก
/// กด I เพื่อเปิด/ปิด กระเป๋า
/// กด 1,2,3,4,5... เพื่อใช้ไอเท็มตามลำดับ
/// </summary>
public class KeyboardInventoryUI : MonoBehaviour
{
    [Header("Settings")]
    public KeyCode toggleKey = KeyCode.I;
    public KeyCode closeKey = KeyCode.Escape;
    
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
        CursorVisibilityManager.ForceGameplayCursorHidden();
    }
    
    void Update()
    {
        // กด I เพื่อเปิด/ปิดกระเป๋า
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }

        // กด Esc เพื่อปิดกระเป๋า (ปิดอย่างเดียว ไม่สลับ)
        if (isOpen && Input.GetKeyDown(closeKey))
        {
            CloseInventory();
        }
        
        // อัปเดต UI เมื่อเปิดอยู่
        if (isOpen)
        {
            CheckNumberKeys(); // ตรวจสอบการกดปุ่มตัวเลข
            UpdateInventoryDisplay();
        }
    }
    
    /// <summary>
    /// ตรวจสอบการกดปุ่ม 1-9 เพื่อใช้ไอเท็ม
    /// </summary>
    void CheckNumberKeys()
    {
        if (inventory == null) return;
        
        List<ItemSlot> items = inventory.GetItems();
        if (items.Count == 0) return; // ถ้าไม่มีไอเท็ม ไม่ต้องทำอะไร
        
        // กด 1-9 เพื่อใช้ไอเท็มตามลำดับ
        for (int i = 0; i < Mathf.Min(items.Count, 9); i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                // ตรวจสอบอีกครั้งว่า index ยังอยู่ในขอบเขต
                if (i < items.Count && items[i] != null && items[i].item != null)
                {
                    Item itemToUse = items[i].item; // เก็บ reference ก่อน
                    inventory.UseItem(itemToUse);
                    Debug.Log($"✅ ใช้ {itemToUse.itemName}");
                }
                break;
            }
        }
    }
    
    /// <summary>
    /// สร้าง UI อัตโนมัติ
    /// </summary>
    void CreateUI()
    {
        // สร้าง EventSystem
        if (GameObject.Find("EventSystem") == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        
        // สร้าง Canvas
        canvasObj = GameObject.Find("KeyboardInventoryCanvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("KeyboardInventoryCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // สร้าง Panel
        panelObj = new GameObject("InventoryPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        
        Image panelBg = panelObj.AddComponent<Image>();
        panelBg.color = new Color(0, 0, 0, 0.9f);
        
        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(700, 550);
        
        // สร้าง Header
        CreateText("Header", "กระเป๋า (Inventory)", 36, new Vector2(0, 230), new Vector2(600, 60), panelObj.transform);
        
        // สร้าง Instructions
        CreateText("Instructions", "กด 1-9 เพื่อใช้ไอเท็ม | กด I เพื่อปิด", 20, new Vector2(0, -230), new Vector2(600, 40), panelObj.transform);
        
        // สร้าง Item List
        itemListObj = new GameObject("ItemList");
        itemListObj.transform.SetParent(panelObj.transform, false);
        
        RectTransform listRect = itemListObj.AddComponent<RectTransform>();
        listRect.anchorMin = new Vector2(0.5f, 0.5f);
        listRect.anchorMax = new Vector2(0.5f, 0.5f);
        listRect.pivot = new Vector2(0.5f, 0.5f);
        listRect.anchoredPosition = new Vector2(0, -20);
        listRect.sizeDelta = new Vector2(650, 400);
        
        VerticalLayoutGroup layout = itemListObj.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 10;
        layout.padding = new RectOffset(20, 20, 20, 20);
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        
        panelObj.SetActive(false);
        Debug.Log("✅ UI กระเป๋าถูกสร้างเรียบร้อย! (ใช้คีย์บอร์ด 1-9)");
    }
    
    /// <summary>
    /// สร้าง Text object
    /// </summary>
    GameObject CreateText(string name, string content, int fontSize, Vector2 position, Vector2 size, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        
        Text text = obj.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        
        return obj;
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
            Time.timeScale = 0f;
            CursorVisibilityManager.RequestShowCursor();
            Debug.Log("📦 เปิดกระเป๋า - กด 1-9 เพื่อใช้ไอเท็ม");
        }
        else
        {
            Time.timeScale = 1f;
            CursorVisibilityManager.ReleaseShowCursor();
            Debug.Log("📦 ปิดกระเป๋า");
        }
    }

    void CloseInventory()
    {
        if (!isOpen)
            return;

        isOpen = false;
        panelObj.SetActive(false);
        Time.timeScale = 1f;
        CursorVisibilityManager.ReleaseShowCursor();
        Debug.Log("📦 ปิดกระเป๋า (Esc)");
    }

    void OnDisable()
    {
        if (isOpen)
        {
            isOpen = false;
            CursorVisibilityManager.ReleaseShowCursor();
        }
    }
    
    /// <summary>
    /// อัปเดตรายการไอเท็ม
    /// </summary>
    void UpdateInventoryDisplay()
    {
        if (inventory == null) return;
        
        // ลบ items เก่า
        foreach (GameObject obj in itemDisplays)
        {
            Destroy(obj);
        }
        itemDisplays.Clear();
        
        List<ItemSlot> items = inventory.GetItems();
        
        if (items.Count == 0)
        {
            GameObject emptyObj = CreateItemRow("🎒", "", new Color(0.5f, 0.5f, 0.5f));
            itemDisplays.Add(emptyObj);
        }
        else
        {
            for (int i = 0; i < items.Count; i++)
            {
                string keyHint = i < 9 ? $"[{i + 1}]" : "";
                string itemText = $"{items[i].item.itemName} x{items[i].amount}";
                
                GameObject itemObj = CreateItemRow(keyHint, itemText, new Color(0.2f, 0.2f, 0.2f));
                itemDisplays.Add(itemObj);
            }
        }
    }
    
    /// <summary>
    /// สร้างแถวไอเท็ม
    /// </summary>
    GameObject CreateItemRow(string keyText, string itemText, Color bgColor)
    {
        // Container
        GameObject container = new GameObject("ItemRow");
        container.transform.SetParent(itemListObj.transform, false);
        
        Image bg = container.AddComponent<Image>();
        bg.color = bgColor;
        
        RectTransform containerRect = container.GetComponent<RectTransform>();
        containerRect.sizeDelta = new Vector2(0, 50);
        
        HorizontalLayoutGroup hLayout = container.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 15;
        hLayout.padding = new RectOffset(15, 15, 10, 10);
        hLayout.childAlignment = TextAnchor.MiddleLeft;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = true;
        
        // Key Text (ปุ่มที่ต้องกด)
        if (!string.IsNullOrEmpty(keyText))
        {
            GameObject keyObj = new GameObject("Key");
            keyObj.transform.SetParent(container.transform, false);
            
            Text key = keyObj.AddComponent<Text>();
            key.text = keyText;
            key.fontSize = 24;
            key.alignment = TextAnchor.MiddleCenter;
            key.color = new Color(1f, 0.8f, 0.2f);
            key.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            key.fontStyle = FontStyle.Bold;
            
            LayoutElement keyLayout = keyObj.AddComponent<LayoutElement>();
            keyLayout.preferredWidth = 60;
            keyLayout.flexibleWidth = 0;
        }
        
        // Item Text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(container.transform, false);
        
        Text itemTxt = textObj.AddComponent<Text>();
        itemTxt.text = itemText;
        itemTxt.fontSize = 22;
        itemTxt.alignment = TextAnchor.MiddleLeft;
        itemTxt.color = Color.white;
        itemTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        LayoutElement textLayout = textObj.AddComponent<LayoutElement>();
        textLayout.flexibleWidth = 1;
        
        return container;
    }
}
