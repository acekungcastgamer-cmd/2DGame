using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// แสดง Dash Cooldown UI แบบง่าย
/// ใส่ Component นี้ใน Player เพื่อแสดง Cooldown บนหน้าจอ
/// </summary>
public class DashCooldownUI : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("แสดง UI ที่มุมไหน (0=ซ้ายล่าง, 1=ขวาล่าง, 2=ซ้ายบน, 3=ขวาบน)")]
    public int cornerPosition = 1; // ขวาล่าง
    
    private Player player;
    private GameObject uiPanel;
    private Text cooldownText;
    private Image cooldownImage;
    
    void Start()
    {
        player = GetComponent<Player>();
        CreateUI();
    }
    
    void Update()
    {
        if (player == null || cooldownText == null || cooldownImage == null) return;
        
        // แสดง Stamina แทน Cooldown
        float staminaPercent = player.currentStamina / player.maxStamina;
        bool canDash = player.currentStamina >= player.dashStaminaCost && player.IsDashReady();
        
        if (canDash)
        {
            cooldownText.text = $"DASH [{player.currentStamina:F0}]";
            cooldownText.color = Color.green;
            cooldownImage.fillAmount = staminaPercent;
            cooldownImage.color = new Color(0, 1, 0, 0.5f);
        }
        else if (player.currentStamina < player.dashStaminaCost)
        {
            // Stamina ไม่พอ
            cooldownText.text = $"LOW [{player.currentStamina:F0}]";
            cooldownText.color = Color.red;
            cooldownImage.fillAmount = staminaPercent;
            cooldownImage.color = new Color(1, 0, 0, 0.5f);
        }
        else
        {
            // Cooldown
            float remaining = player.GetDashCooldownRemaining();
            cooldownText.text = $"CD: {remaining:F1}s";
            cooldownText.color = Color.yellow;
            cooldownImage.fillAmount = staminaPercent;
            cooldownImage.color = new Color(1, 1, 0, 0.5f);
        }
    }
    
    void CreateUI()
    {
        // หา Canvas หรือสร้างใหม่
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("DashUI_Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // สร้าง Panel
        uiPanel = new GameObject("DashCooldownPanel");
        uiPanel.transform.SetParent(canvas.transform, false);
        
        RectTransform panelRect = uiPanel.AddComponent<RectTransform>();
        
        // ตั้งตำแหน่งตามมุมที่เลือก
        switch (cornerPosition)
        {
            case 0: // ซ้ายล่าง
                panelRect.anchorMin = new Vector2(0, 0);
                panelRect.anchorMax = new Vector2(0, 0);
                panelRect.pivot = new Vector2(0, 0);
                panelRect.anchoredPosition = new Vector2(20, 20);
                break;
            case 1: // ขวาล่าง (default)
                panelRect.anchorMin = new Vector2(1, 0);
                panelRect.anchorMax = new Vector2(1, 0);
                panelRect.pivot = new Vector2(1, 0);
                panelRect.anchoredPosition = new Vector2(-20, 20);
                break;
            case 2: // ซ้ายบน
                panelRect.anchorMin = new Vector2(0, 1);
                panelRect.anchorMax = new Vector2(0, 1);
                panelRect.pivot = new Vector2(0, 1);
                panelRect.anchoredPosition = new Vector2(20, -20);
                break;
            case 3: // ขวาบน
                panelRect.anchorMin = new Vector2(1, 1);
                panelRect.anchorMax = new Vector2(1, 1);
                panelRect.pivot = new Vector2(1, 1);
                panelRect.anchoredPosition = new Vector2(-20, -20);
                break;
        }
        
        panelRect.sizeDelta = new Vector2(150, 60);
        
        // Background
        Image panelBg = uiPanel.AddComponent<Image>();
        panelBg.color = new Color(0, 0, 0, 0.7f);
        
        // Cooldown Fill Image
        GameObject fillObj = new GameObject("CooldownFill");
        fillObj.transform.SetParent(uiPanel.transform, false);
        
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        
        cooldownImage = fillObj.AddComponent<Image>();
        cooldownImage.color = new Color(0, 1, 0, 0.5f);
        cooldownImage.type = Image.Type.Filled;
        cooldownImage.fillMethod = Image.FillMethod.Horizontal;
        cooldownImage.fillAmount = 1f;
        
        // Text
        GameObject textObj = new GameObject("CooldownText");
        textObj.transform.SetParent(uiPanel.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        cooldownText = textObj.AddComponent<Text>();
        cooldownText.text = "DASH READY!";
        cooldownText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        cooldownText.fontSize = 16;
        cooldownText.alignment = TextAnchor.MiddleCenter;
        cooldownText.color = Color.green;
        
        Debug.Log("✅ Dash Cooldown UI created!");
    }
}
