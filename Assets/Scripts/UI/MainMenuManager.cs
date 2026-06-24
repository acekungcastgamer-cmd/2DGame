using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    
    [Header("Main Menu Buttons")]
    public Button newGameButton;
    public Button continueButton;
    public Button settingsButton;
    public Button quitButton;
    
    [Header("Settings")]
    public Button backButton;
    public SettingsManager settingsManager; // Reference to Settings Manager
    
    [Header("Scene Names")]
    public string gameSceneName = "Damo"; // ชื่อ Scene เกมหลัก

    private bool hasCursorRequest = false;
    
    void Start()
    {
        CursorVisibilityManager.ForceMenuCursorVisible();
        RequestMenuCursor();

        // ตั้งค่าปุ่ม
        SetupButtons();
        
        // ตรวจสอบว่ามี Save File หรือไม่
        CheckSaveFile();
        
        // แสดง Main Menu Panel
        ShowMainMenu();

        // เล่นเพลง Main Menu
        if (AudioManager.Instance != null && AudioManager.Instance.mainMenuBGM != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.Instance.mainMenuBGM);
        }
        
        Debug.Log("🎮 Main Menu Loaded!");
    }
    
    void SetupButtons()
    {
        // Main Menu Buttons
        if (newGameButton != null)
            newGameButton.onClick.AddListener(OnNewGame);
            
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinue);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettings);
            
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuit);
            
        // Settings Buttons
        if (backButton != null)
            backButton.onClick.AddListener(ShowMainMenu);
    }
    
    void CheckSaveFile()
    {
        // ตรวจสอบว่ามี Save File หรือไม่
        bool hasSave = SaveSystem.HasSaveFile();
        
        if (continueButton != null)
        {
            continueButton.interactable = hasSave;
            
            // เปลี่ยนสีปุ่ม Continue ถ้าไม่มี Save
            if (!hasSave)
            {
                ColorBlock colors = continueButton.colors;
                colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                continueButton.colors = colors;
            }
        }
        
        Debug.Log(hasSave ? "💾 Save file found!" : "❌ No save file found");
    }
    
    #region Main Menu Functions
    
    public void OnNewGame()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
            
        Debug.Log("🆕 Starting New Game...");
        
        // ลบ Save File เก่า (ถ้ามี)
        if (SaveSystem.HasSaveFile())
        {
            SaveSystem.DeleteSaveFile();
            Debug.Log("🗑️ Old save deleted");
        }

        DestroyedObjectsRegistry.ClearAll();
        PlayerPrefs.SetInt("ShouldLoadGame", 0);
        PlayerPrefs.SetInt("PortalTransitionLoad", 0);
        PlayerPrefs.Save();

        CursorVisibilityManager.ForceGameplayCursorHidden();
        ReleaseMenuCursor();
        
        // โหลด Scene เกม
        SceneManager.LoadScene(gameSceneName);
    }
    
    public void OnContinue()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
            
        Debug.Log("▶️ Continue Game...");
        
        if (!SaveSystem.HasSaveFile())
        {
            Debug.LogError("❌ No save file found! Cannot continue.");
            return;
        }
        
        // ตั้ง flag ให้ GameManager โหลด Save
        Debug.Log("🎯 Setting shouldLoadGame flag...");
        GameManager.SetShouldLoadGame();

        CursorVisibilityManager.ForceGameplayCursorHidden();
        ReleaseMenuCursor();
        
        // โหลด Scene เกม
        Debug.Log($"📂 Loading game scene: {gameSceneName}");
        SceneManager.LoadScene(gameSceneName);
    }
    
    public void OnSettings()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
            
        Debug.Log("⚙️ Opening Settings...");
        ShowSettings();
    }
    
    public void OnQuit()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
            
        Debug.Log("👋 Quitting Game...");
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    #endregion
    
    #region Panel Management
    
    void ShowMainMenu()
    {
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();

        CursorVisibilityManager.ForceMenuCursorVisible();
            
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (settingsManager != null)
            settingsManager.CloseSettings();
        else if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
    
    void ShowSettings()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        // เรียกผ่าน SettingsManager เพื่อให้จัดการ cursor/state ครบ
        if (settingsManager != null)
            settingsManager.OpenSettings();
        else if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }
    
    #endregion

    private void OnDestroy()
    {
        ReleaseMenuCursor();
    }

    private void RequestMenuCursor()
    {
        if (hasCursorRequest)
            return;

        CursorVisibilityManager.RequestShowCursor();
        hasCursorRequest = true;
    }

    private void ReleaseMenuCursor()
    {
        if (!hasCursorRequest)
            return;

        CursorVisibilityManager.ReleaseShowCursor();
        hasCursorRequest = false;
    }
}
