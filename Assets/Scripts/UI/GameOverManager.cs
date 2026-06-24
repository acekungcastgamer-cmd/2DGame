using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    private enum GameOverOption
    {
        Respawn = 0,
        MainMenu = 1
    }
    
    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    
    [Header("Buttons")]
    public Button respawnButton;
    public Button mainMenuButton;
    
    [Header("Text (Optional)")]
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI statsText; // แสดงสถิติ (เวลาเล่น, จำนวนครั้งที่ตาย)
    
    [Header("Statistics")]
    public int deathCount = 0;

    [Header("Keyboard Navigation")]
    public KeyCode confirmKey = KeyCode.E;
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;
    public Color selectedTextColor = new Color(1f, 0.95f, 0.3f, 1f);
    public Color normalTextColor = Color.white;

    private bool hasCursorRequest = false;
    private GameOverOption currentSelection = GameOverOption.Respawn;
    
    private void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        SetupButtons();
        
        // ซ่อน Game Over Panel ตอนเริ่มเกม
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateSelectionVisuals();
    }

    private void Update()
    {
        if (gameOverPanel == null || !gameOverPanel.activeInHierarchy)
        {
            return;
        }

        bool moveUp = Input.GetKeyDown(upKey) || Input.GetKeyDown(KeyCode.UpArrow);
        bool moveDown = Input.GetKeyDown(downKey) || Input.GetKeyDown(KeyCode.DownArrow);

        if (moveUp || moveDown)
        {
            ToggleSelection();
        }

        if (Input.GetKeyDown(confirmKey))
        {
            ConfirmSelection();
        }
    }
    
    void SetupButtons()
    {
        if (respawnButton != null)
            respawnButton.onClick.AddListener(OnRespawn);
            
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenu);
    }
    
    /// <summary>
    /// แสดง Game Over Screen
    /// </summary>
    public void ShowGameOver()
    {
        if (gameOverPanel == null)
        {
            Debug.LogError("❌ Game Over Panel is not assigned!");
            return;
        }
        
        // นับจำนวนครั้งที่ตาย
        deathCount++;
        
        // แสดง Panel
        gameOverPanel.SetActive(true);

        currentSelection = GameOverOption.Respawn;
        UpdateSelectionVisuals();

        RequestGameOverCursor();
        
        // หยุดเวลา (Optional - ถ้าต้องการให้หยุดทุกอย่าง)
        // Time.timeScale = 0f;
        
        // อัพเดทข้อความ
        UpdateGameOverText();
        
        Debug.Log("💀 Game Over displayed!");
    }
    
    /// <summary>
    /// ซ่อน Game Over Screen
    /// </summary>
    public void HideGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        ReleaseGameOverCursor();
        
        // เล่นเกมต่อ
        Time.timeScale = 1f;
    }
    
    void UpdateGameOverText()
    {
        // อัพเดทข้อความ Game Over
        if (gameOverText != null)
        {
            gameOverText.text = "YOU DIED";
        }
        
        // อัพเดทสถิติ
        if (statsText != null && GameManager.Instance != null)
        {
            int playTime = Mathf.FloorToInt(Time.timeSinceLevelLoad);
            int minutes = playTime / 60;
            int seconds = playTime % 60;
            
            statsText.text = $"Deaths: {deathCount}\nTime: {minutes:00}:{seconds:00}";
        }
    }
    
    #region Button Functions

    void ToggleSelection()
    {
        currentSelection = currentSelection == GameOverOption.Respawn
            ? GameOverOption.MainMenu
            : GameOverOption.Respawn;

        UpdateSelectionVisuals();
    }

    void ConfirmSelection()
    {
        if (currentSelection == GameOverOption.Respawn)
        {
            OnRespawn();
            return;
        }

        OnMainMenu();
    }

    void UpdateSelectionVisuals()
    {
        SetButtonSelected(respawnButton, currentSelection == GameOverOption.Respawn);
        SetButtonSelected(mainMenuButton, currentSelection == GameOverOption.MainMenu);
    }

    void SetButtonSelected(Button button, bool isSelected)
    {
        if (button == null)
            return;

        if (isSelected)
        {
            button.Select();
        }

        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
        {
            label.color = isSelected ? selectedTextColor : normalTextColor;
        }
    }
    
    void OnRespawn()
    {
        Debug.Log("🔄 Respawning from Game Over...");
        
        // ซ่อน Game Over
        HideGameOver();
        
        // หา PlayerHealth และ reset state
        PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            // เรียก Respawn ผ่าน PlayerHealth (จะ reset animator ให้)
            playerHealth.RespawnAtCheckpoint();
        }
        else if (GameManager.Instance != null)
        {
            // Fallback: Respawn ผ่าน GameManager
            GameManager.Instance.RespawnAtCheckpoint();
        }
        else
        {
            Debug.LogWarning("⚠️ GameManager not found! Reloading scene...");
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
    
    void OnMainMenu()
    {
        Debug.Log("🏠 Returning to Main Menu...");
        
        // Reset time scale
        Time.timeScale = 1f;
        
        // บันทึกก่อนออก (Optional)
        // if (GameManager.Instance != null)
        // {
        //     GameManager.Instance.SaveGame();
        // }
        
        // กลับ Main Menu
        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadMainMenu();
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }
    
    #endregion
    
    /// <summary>
    /// ดึงจำนวนครั้งที่ตาย
    /// </summary>
    public int GetDeathCount()
    {
        return deathCount;
    }
    
    /// <summary>
    /// รีเซ็ตจำนวนครั้งที่ตาย
    /// </summary>
    public void ResetDeathCount()
    {
        deathCount = 0;
    }

    private void OnDestroy()
    {
        ReleaseGameOverCursor();
    }

    private void RequestGameOverCursor()
    {
        if (hasCursorRequest)
            return;

        CursorVisibilityManager.RequestShowCursor();
        hasCursorRequest = true;
    }

    private void ReleaseGameOverCursor()
    {
        if (!hasCursorRequest)
            return;

        CursorVisibilityManager.ReleaseShowCursor();
        hasCursorRequest = false;
    }
}
