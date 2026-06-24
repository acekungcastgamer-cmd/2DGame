using UnityEngine;

/// <summary>
/// Checkpoint - จุดบันทึกที่ต้องกด E เพื่อ Save และฟื้น HP
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public string checkpointName = "Checkpoint_1";
    public KeyCode interactKey = KeyCode.E;
    
    [Header("Visual")]
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.green;
    public GameObject activationEffect;
    
    [Header("UI")]
    public bool showPrompt = true;
    public string promptText = "Press [E] to Save";
    public Vector3 promptOffset = new Vector3(0, 1f, 0); // ตำแหน่ง UI เทียบกับ Checkpoint
    public Vector2 promptSize = new Vector2(150, 40); // ขนาด UI
    public float promptScale = 0.005f; // ขนาด Scale
    
    private SpriteRenderer spriteRenderer;
    private bool isActivated = false;
    private bool playerInRange = false;
    private GameObject promptUI;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = inactiveColor;
        }
        
        if (activationEffect != null)
        {
            activationEffect.SetActive(false);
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
            ActivateCheckpoint();
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            
            if (promptUI != null)
            {
                promptUI.SetActive(true);
            }
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }
        }
    }
    
    void ActivateCheckpoint()
    {
        // เล่นเสียง Checkpoint
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCheckpointSFX();
            
        // เปลี่ยนสี
        if (spriteRenderer != null)
        {
            spriteRenderer.color = activeColor;
        }
        
        // เล่น Effect
        if (activationEffect != null)
        {
            activationEffect.SetActive(true);
        }
        
        if (!isActivated)
        {
            isActivated = true;
            Debug.Log($"✅ Checkpoint Activated: {checkpointName}");
        }
        else
        {
            Debug.Log($"🔄 Using Checkpoint: {checkpointName}");
        }
        
        // ฟื้น HP เต็ม (ทุกครั้งที่กด E)
        HealPlayer();
        
        // บันทึกเกมและ Checkpoint
        SaveAtCheckpoint();
    }
    
    void HealPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerHealth playerHealth = playerObj.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.SetHealth(playerHealth.maxHealth);
                Debug.Log("💚 Player HP fully restored!");
            }
        }
    }
    
    void SaveAtCheckpoint()
    {
        if (GameManager.Instance != null)
        {
            // บันทึกจุด Checkpoint นี้
            GameManager.Instance.SetCurrentCheckpoint(checkpointName, transform.position);
            
            // Save เกม
            GameManager.Instance.SaveGame();
            
            Debug.Log($"💾 Saved at {checkpointName}");
        }
        else
        {
            Debug.LogWarning("⚠️ GameManager not found!");
        }
    }
    
    void CreatePromptUI()
    {
        // สร้าง Canvas แบบ World Space
        promptUI = new GameObject("CheckpointPrompt");
        promptUI.transform.SetParent(transform);
        promptUI.transform.localPosition = promptOffset; // ใช้ค่าที่ปรับได้
        
        Canvas canvas = promptUI.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        UnityEngine.UI.CanvasScaler scaler = promptUI.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;
        
        UnityEngine.UI.GraphicRaycaster raycaster = promptUI.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        // ตั้งขนาด Canvas (ใช้ค่าที่ปรับได้)
        RectTransform canvasRect = promptUI.GetComponent<RectTransform>();
        canvasRect.sizeDelta = promptSize;
        canvasRect.localScale = new Vector3(promptScale, promptScale, promptScale);
        
        // สร้าง Panel พื้นหลัง
        GameObject panel = new GameObject("Background");
        panel.transform.SetParent(promptUI.transform, false);
        
        UnityEngine.UI.Image panelImage = panel.AddComponent<UnityEngine.UI.Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f); // พื้นหลังดำโปร่งใส
        
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 0);
        panelRect.anchorMax = new Vector2(1, 1);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        
        // เพิ่มขอบมน (ถ้าต้องการ)
        UnityEngine.UI.Outline outline = panel.AddComponent<UnityEngine.UI.Outline>();
        outline.effectColor = Color.white;
        outline.effectDistance = new Vector2(2, -2);
        
        // สร้าง Text (TextMeshPro)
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
    
    void OnDrawGizmos()
    {
        // วาดไอคอน Checkpoint ใน Scene View
        Gizmos.color = isActivated ? activeColor : inactiveColor;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position + Vector3.up, transform.position + Vector3.up * 2f);
        
        // วาดพื้นที่ Trigger
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box != null)
        {
            Gizmos.color = new Color(1, 1, 0, 0.3f);
            Gizmos.DrawCube(transform.position, box.size);
        }
    }
}
