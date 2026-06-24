using UnityEngine;
using UnityEngine.UI;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Pause Menu Panels")]
    public GameObject pauseMenuPanel;
    public GameObject settingsPanel;
    
    [Header("Pause Menu Buttons")]
    public Button resumeButton;
    public Button settingsButton;
    public Button saveButton;
    public Button mainMenuButton;
    
    [Header("Settings Buttons")]
    public Button backButton;
    public SettingsManager settingsManager; // Reference to Settings Manager
    
    [Header("Settings")]
    public KeyCode pauseKey = KeyCode.Escape;
    
    private bool isPaused = false;
    
    void Start()
    {
        SetupButtons();

        CursorVisibilityManager.ForceGameplayCursorHidden();
        
        // ซ่อน Pause Menu ตอนเริ่มเกม
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
            
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
    
    void Update()
    {
        // ถ้า Settings Panel เปิดอยู่ ไม่ต้องฟัง ESC key
        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            return;
        }
        
        // กด ESC เพื่อ Pause/Resume
        if (Input.GetKeyDown(pauseKey))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    
    void SetupButtons()
    {
        // Pause Menu Buttons
        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
            
        if (saveButton != null)
            saveButton.onClick.AddListener(SaveGame);
            
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
            
        // Settings Button
        if (backButton != null)
            backButton.onClick.AddListener(CloseSettings);
    }
    
    #region Pause Functions
    
    public void Pause()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
            
        isPaused = true;
        
        // แสดง Pause Menu
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);
        
        // หยุดเวลา
        Time.timeScale = 0f;

        CursorVisibilityManager.RequestShowCursor();
        
        // ปิดการควบคุม Player (Optional - Time.timeScale = 0 หยุดทุกอย่างแล้ว)
        DisablePlayerInput();
        
        Debug.Log("⏸️ Game Paused");
    }
    
    public void Resume()
    {        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
                    isPaused = false;
        
        // ซ่อน Pause Menu
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
            
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        
        // เล่นเกมต่อ
        Time.timeScale = 1f;

        CursorVisibilityManager.ReleaseShowCursor();
        
        // เปิดการควบคุม Player
        EnablePlayerInput();
        
        Debug.Log("▶️ Game Resumed");
    }
    
    #endregion
    
    #region Menu Functions
    
    void OpenSettings()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        // เรียกผ่าน SettingsManager เพื่อให้จัดการ cursor/state ครบ
        if (settingsManager != null)
            settingsManager.OpenSettings();
        else if (settingsPanel != null)
            settingsPanel.SetActive(true);
                    Debug.Log("⚙️ Settings opened");
    }
    
    void CloseSettings()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();

        if (settingsManager != null)
            settingsManager.CloseSettings();
        else if (settingsPanel != null)
            settingsPanel.SetActive(false);
            
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);
    }
    
    void SaveGame()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
            
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveGame();
            Debug.Log("💾 Game saved from Pause Menu!");
        }
        else
        {
            Debug.LogWarning("⚠️ GameManager not found!");
        }
    }
    
    void ReturnToMainMenu()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
            
        // Resume game ก่อน (เพื่อ reset Time.timeScale)
        Time.timeScale = 1f;
        CursorVisibilityManager.ReleaseShowCursor();
        
        // บันทึกก่อนออก
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveGame();
        }
        
        Debug.Log("🏠 Returning to Main Menu...");
        
        // โหลด Main Menu
        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadMainMenu();
        }
        else
        {
            // Fallback: ใช้ SceneManager โดยตรง
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }
    
    #endregion
    
    #region Player Control
    
    void DisablePlayerInput()
    {
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            player.enabled = false;
        }
    }
    
    void EnablePlayerInput()
    {
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            player.enabled = true;
        }
    }
    
    #endregion
    
    #region Public Getters
    
    public bool IsPaused()
    {
        return isPaused;
    }

    private void OnDestroy()
    {
        if (isPaused)
        {
            CursorVisibilityManager.ReleaseShowCursor();
        }
    }
    
    #endregion
}
