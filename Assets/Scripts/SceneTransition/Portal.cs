using UnityEngine;

/// <summary>
/// Portal/Door สำหรับเปลี่ยน Scene
/// </summary>
public class Portal : MonoBehaviour
{
    [Header("Scene Settings")]
    public string targetSceneName = "Level_2"; // ชื่อ Scene ปลายทาง
    
    [Header("Spawn Point")]
    public string spawnPointName = "SpawnPoint_1"; // ชื่อจุดเกิดใน Scene ปลายทาง
    
    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public bool requireKey = false; // ต้องมีกุญแจหรือไม่
    public string requiredKeyName = "Key_1";
    
    [Header("Visual")]
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.cyan;
    public GameObject portalEffect;
    
    [Header("UI")]
    public bool showPrompt = true;
    public string promptText = "Press [E] to Enter";
    
    [Header("Auto Save")]
    public bool autoSaveBeforeTransition = true; // บันทึกก่อนเปลี่ยน Scene

    [Header("Transition Behavior")]
    [Tooltip("ถ้าเปิด: หลังเปลี่ยนฉากจะโหลดข้อมูล Save (HP/Inventory/Progress) ทันที | ถ้าปิด: เข้าฉากแบบไม่บังคับ Load Save")]
    public bool loadSavedDataAfterTransition = false;
    [Tooltip("ถ้าเปิด: วาร์ปแบบไม่รีเซ็ตสถานะแมพ (โหลดฉากแบบ Additive และย้าย Player ไป SpawnPoint)")]
    public bool preserveMapStateOnWarp = true;
    
    private SpriteRenderer spriteRenderer;
    private bool playerInRange = false;
    private GameObject promptUI;
    private Inventory playerInventory;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = inactiveColor;
        }
        
        if (portalEffect != null)
        {
            portalEffect.SetActive(false);
        }
        
        if (showPrompt)
        {
            CreatePromptUI();
        }
    }
    
    void Update()
    {
        // ถ้า Player อยู่ในระยะและกด E
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            TryEnterPortal();
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            playerInventory = other.GetComponent<Inventory>();
            
            // เปลี่ยนสี
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activeColor;
            }
            
            // แสดง Prompt
            if (promptUI != null)
            {
                // ตรวจสอบว่าต้องมีกุญแจหรือไม่
                if (requireKey && !HasRequiredKey())
                {
                    UpdatePromptText("Locked - Need " + requiredKeyName);
                }
                else
                {
                    UpdatePromptText(promptText);
                }
                promptUI.SetActive(true);
            }
            
            // เล่น Effect
            if (portalEffect != null)
            {
                portalEffect.SetActive(true);
            }
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            playerInventory = null;
            
            // เปลี่ยนสีกลับ
            if (spriteRenderer != null)
            {
                spriteRenderer.color = inactiveColor;
            }
            
            // ซ่อน Prompt
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }
            
            // ปิด Effect
            if (portalEffect != null)
            {
                portalEffect.SetActive(false);
            }
        }
    }
    
    void TryEnterPortal()
    {
        // ตรวจสอบว่าต้องมีกุญแจหรือไม่
        if (requireKey && !HasRequiredKey())
        {
            Debug.Log($"🔒 Portal locked! Need {requiredKeyName}");
            return;
        }
        
        Debug.Log($"🚪 Entering portal to {targetSceneName}...");

        GameObject playerObject = playerInventory != null ? playerInventory.gameObject : null;
        
        // Auto Save ก่อนเปลี่ยน Scene
        if (autoSaveBeforeTransition && GameManager.Instance != null)
        {
            GameManager.Instance.SaveGame();
            Debug.Log("💾 Auto-saved before scene transition");
        }

        if (preserveMapStateOnWarp)
        {
            // โหมดวาร์ปแบบคงสถานะแมพ: ไม่ให้เกิดการ LoadGame หลังเข้า Scene
            PlayerPrefs.SetInt("ShouldLoadGame", 0);
            PlayerPrefs.SetInt("PortalTransitionLoad", 0);
            Debug.Log("➡️ Warp with preserved map state (no forced save load)");
        }
        else if (loadSavedDataAfterTransition)
        {
            GameManager.SetShouldLoadGame();
            PlayerPrefs.SetInt("PortalTransitionLoad", 1);
            Debug.Log("🔄 Portal transition will load save data after scene load");
        }
        else
        {
            // กันค่าเก่าค้างจากการวาร์ปครั้งก่อน
            PlayerPrefs.SetInt("ShouldLoadGame", 0);
            PlayerPrefs.SetInt("PortalTransitionLoad", 0);
            Debug.Log("➡️ Portal transition without loading save data");
        }
        
        // บันทึกชื่อ Spawn Point ที่ต้องการ
        PlayerPrefs.SetString("TargetSpawnPoint", spawnPointName);
        PlayerPrefs.Save();
        
        // เปลี่ยน Scene
        if (SceneController.Instance != null)
        {
            if (preserveMapStateOnWarp)
            {
                SceneController.Instance.WarpToScenePreserveState(targetSceneName, spawnPointName, playerObject);
            }
            else
            {
                SceneController.Instance.LoadScene(targetSceneName);
            }
        }
        else
        {
            // Fallback
            UnityEngine.SceneManagement.SceneManager.LoadScene(targetSceneName);
        }
    }
    
    bool HasRequiredKey()
    {
        if (playerInventory == null) return false;
        
        // ตรวจสอบว่ามี Item ที่ต้องการหรือไม่
        var items = playerInventory.GetItems();
        foreach (var slot in items)
        {
            if (slot.item != null && slot.item.itemName == requiredKeyName)
            {
                return true;
            }
        }
        
        return false;
    }
    
    void CreatePromptUI()
    {
        // สร้าง Canvas แบบ World Space
        promptUI = new GameObject("PortalPrompt");
        promptUI.transform.SetParent(transform);
        promptUI.transform.localPosition = Vector3.up * 1f;
        
        Canvas canvas = promptUI.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        UnityEngine.UI.CanvasScaler scaler = promptUI.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;
        
        promptUI.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        // ตั้งขนาด Canvas
        RectTransform canvasRect = promptUI.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(200, 50);
        canvasRect.localScale = new Vector3(0.005f, 0.005f, 0.005f);
        
        // สร้าง Panel พื้นหลัง
        GameObject panel = new GameObject("Background");
        panel.transform.SetParent(promptUI.transform, false);
        
        UnityEngine.UI.Image panelImage = panel.AddComponent<UnityEngine.UI.Image>();
        panelImage.color = new Color(0, 0.5f, 1f, 0.8f); // สีฟ้าโปร่งใส
        
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 0);
        panelRect.anchorMax = new Vector2(1, 1);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        
        // สร้าง Text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(panel.transform, false);
        
        TMPro.TextMeshProUGUI text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.text = promptText;
        text.fontSize = 20;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.color = Color.white;
        text.fontStyle = TMPro.FontStyles.Bold;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        promptUI.SetActive(false);
    }
    
    void UpdatePromptText(string newText)
    {
        if (promptUI != null)
        {
            TMPro.TextMeshProUGUI text = promptUI.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (text != null)
            {
                text.text = newText;
            }
        }
    }
    
    void OnDrawGizmos()
    {
        // วาดไอคอน Portal ใน Scene View
        Gizmos.color = activeColor;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position + Vector3.up, transform.position + Vector3.up * 2f);
        
        // วาดพื้นที่ Trigger
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box != null)
        {
            Gizmos.color = new Color(0, 1, 1, 0.3f);
            Gizmos.DrawCube(transform.position, box.size);
        }
    }
}
