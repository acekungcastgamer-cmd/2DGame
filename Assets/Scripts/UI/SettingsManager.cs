using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// จัดการ Settings Menu UI และบันทึกการตั้งค่า
/// </summary>
public class SettingsManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject settingsPanel;
    
    [Header("Volume Sliders")]
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;
    
    [Header("Volume Value Texts")]
    public TextMeshProUGUI masterVolumeText;
    public TextMeshProUGUI bgmVolumeText;
    public TextMeshProUGUI sfxVolumeText;
    
    [Header("Graphics Settings")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    public TMP_Dropdown qualityDropdown;
    public Toggle vsyncToggle;
    
    [Header("Buttons")]
    public Button applyButton;
    public Button saveButton;
    public Button cancelButton;
    public Button resetButton;
    
    private Resolution[] resolutions;
    private int currentResolutionIndex = 0;
    private bool hasCursorRequest = false;
    private bool wasSettingsPanelActive = false;
    
    private const string RESOLUTION_WIDTH_KEY = "ResolutionWidth";
    private const string RESOLUTION_HEIGHT_KEY = "ResolutionHeight";
    private const string FULLSCREEN_KEY = "Fullscreen";
    private const string QUALITY_KEY = "QualityLevel";
    private const string VSYNC_KEY = "VSync";
    
    void Start()
    {
        InitializeResolutionDropdown();
        InitializeQualityDropdown();
        LoadSettings();
        SetupButtonListeners();
        SyncCursorStateWithPanel();
        
        // ไม่ต้องปิด Panel ที่นี่ ให้ MainMenuManager/PauseMenuManager จัดการเอง
    }

    void Update()
    {
        SyncCursorStateWithPanel();
    }

    void OnDisable()
    {
        ReleaseSettingsCursorRequest();
    }
    
    #region UI Setup
    
    void InitializeResolutionDropdown()
    {
        if (resolutionDropdown == null) return;
        
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();
        
        List<string> options = new List<string>();
        int currentResIndex = 0;
        
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height + " @ " + resolutions[i].refreshRateRatio.value.ToString("F0") + "Hz";
            options.Add(option);
            
            // หา resolution ปัจจุบัน
            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
            {
                currentResIndex = i;
            }
        }
        
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResIndex;
        resolutionDropdown.RefreshShownValue();
        currentResolutionIndex = currentResIndex;
    }
    
    void InitializeQualityDropdown()
    {
        if (qualityDropdown == null) return;
        
        qualityDropdown.ClearOptions();
        List<string> qualityNames = new List<string>(QualitySettings.names);
        qualityDropdown.AddOptions(qualityNames);
        qualityDropdown.value = QualitySettings.GetQualityLevel();
        qualityDropdown.RefreshShownValue();
    }
    
    void SetupButtonListeners()
    {
        // Volume Sliders
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        
        if (bgmVolumeSlider != null)
            bgmVolumeSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
        
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        
        // Graphics
        if (resolutionDropdown != null)
            resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        
        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        
        if (qualityDropdown != null)
            qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        
        if (vsyncToggle != null)
            vsyncToggle.onValueChanged.AddListener(OnVSyncChanged);
        
        // Buttons
        if (applyButton != null)
            applyButton.onClick.AddListener(ApplySettings);
        
        if (saveButton != null)
            saveButton.onClick.AddListener(SaveSettings);
        
        if (cancelButton != null)
            cancelButton.onClick.AddListener(CloseSettings);
        
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetToDefaults);
    }
    
    #endregion
    
    #region Volume Callbacks
    
    void OnMasterVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(value);
        }
        
        if (masterVolumeText != null)
        {
            masterVolumeText.text = Mathf.RoundToInt(value * 100) + "%";
        }
    }
    
    void OnBGMVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetBGMVolume(value);
        }
        
        if (bgmVolumeText != null)
        {
            bgmVolumeText.text = Mathf.RoundToInt(value * 100) + "%";
        }
    }
    
    void OnSFXVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }
        
        if (sfxVolumeText != null)
        {
            sfxVolumeText.text = Mathf.RoundToInt(value * 100) + "%";
        }
        
        // เล่นเสียงทดสอบ
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClickSFX();
        }
    }
    
    #endregion
    
    #region Graphics Callbacks
    
    void OnResolutionChanged(int index)
    {
        currentResolutionIndex = index;
    }
    
    void OnFullscreenChanged(bool isFullscreen)
    {
        // จะ Apply เมื่อกดปุ่ม Apply
    }
    
    void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }
    
    void OnVSyncChanged(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
    }
    
    #endregion
    
    #region Button Actions
    
    public void ApplySettings()
    {
        // ใช้ Resolution
        if (resolutionDropdown != null && resolutions != null && currentResolutionIndex < resolutions.Length)
        {
            Resolution resolution = resolutions[currentResolutionIndex];
            bool isFullscreen = fullscreenToggle != null ? fullscreenToggle.isOn : Screen.fullScreen;
            Screen.SetResolution(resolution.width, resolution.height, isFullscreen);
            Debug.Log($"🖥️ Applied Resolution: {resolution.width}x{resolution.height}, Fullscreen: {isFullscreen}");
        }
        
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClickSFX();
        }
    }
    
    public void SaveSettings()
    {
        ApplySettings();
        
        // บันทึก Graphics Settings
        if (resolutionDropdown != null && resolutions != null && currentResolutionIndex < resolutions.Length)
        {
            Resolution resolution = resolutions[currentResolutionIndex];
            PlayerPrefs.SetInt(RESOLUTION_WIDTH_KEY, resolution.width);
            PlayerPrefs.SetInt(RESOLUTION_HEIGHT_KEY, resolution.height);
        }
        
        if (fullscreenToggle != null)
        {
            PlayerPrefs.SetInt(FULLSCREEN_KEY, fullscreenToggle.isOn ? 1 : 0);
        }
        
        if (qualityDropdown != null)
        {
            PlayerPrefs.SetInt(QUALITY_KEY, qualityDropdown.value);
        }
        
        if (vsyncToggle != null)
        {
            PlayerPrefs.SetInt(VSYNC_KEY, vsyncToggle.isOn ? 1 : 0);
        }
        
        PlayerPrefs.Save();
        
        Debug.Log("💾 Settings saved!");
        
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClickSFX();
        }
    }
    
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClickSFX();
        }
    }
    
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            LoadSettings(); // โหลดค่าปัจจุบันใหม่
        }
        
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClickSFX();
        }
    }

    private void SyncCursorStateWithPanel()
    {
        bool isPanelActive = settingsPanel != null ? settingsPanel.activeSelf : gameObject.activeInHierarchy;

        if (isPanelActive)
        {
            RequestSettingsCursor();
            ForceCursorVisibleForSettings();
        }

        if (isPanelActive != wasSettingsPanelActive)
        {
            wasSettingsPanelActive = isPanelActive;

            if (!isPanelActive)
            {
                ReleaseSettingsCursorRequest();
            }
        }
    }

    private void RequestSettingsCursor()
    {
        if (hasCursorRequest)
            return;

        CursorVisibilityManager.RequestShowCursor();
        hasCursorRequest = true;
    }

    private void ReleaseSettingsCursorRequest()
    {
        if (!hasCursorRequest)
            return;

        CursorVisibilityManager.ReleaseShowCursor();
        hasCursorRequest = false;
    }

    private void ForceCursorVisibleForSettings()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    
    public void ResetToDefaults()
    {
        // Reset Volume
        if (masterVolumeSlider != null) masterVolumeSlider.value = 1f;
        if (bgmVolumeSlider != null) bgmVolumeSlider.value = 0.7f;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = 0.8f;
        
        // Reset Graphics
        if (fullscreenToggle != null) fullscreenToggle.isOn = true;
        if (qualityDropdown != null) qualityDropdown.value = QualitySettings.names.Length - 1; // Highest quality
        if (vsyncToggle != null) vsyncToggle.isOn = true;
        
        Debug.Log("🔄 Settings reset to defaults");
        
        // เล่นเสียงปุ่ม
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClickSFX();
        }
    }
    
    #endregion
    
    #region Save/Load
    
    public void LoadSettings()
    {
        // Load Volume Settings
        if (AudioManager.Instance != null)
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = AudioManager.Instance.GetMasterVolume();
                OnMasterVolumeChanged(masterVolumeSlider.value);
            }
            
            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.value = AudioManager.Instance.GetBGMVolume();
                OnBGMVolumeChanged(bgmVolumeSlider.value);
            }
            
            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = AudioManager.Instance.GetSFXVolume();
                OnSFXVolumeChanged(sfxVolumeSlider.value);
            }
        }
        
        // Load Graphics Settings
        if (resolutionDropdown != null && PlayerPrefs.HasKey(RESOLUTION_WIDTH_KEY) && PlayerPrefs.HasKey(RESOLUTION_HEIGHT_KEY))
        {
            int width = PlayerPrefs.GetInt(RESOLUTION_WIDTH_KEY);
            int height = PlayerPrefs.GetInt(RESOLUTION_HEIGHT_KEY);
            
            // หา index ของ resolution นี้
            if (resolutions != null)
            {
                for (int i = 0; i < resolutions.Length; i++)
                {
                    if (resolutions[i].width == width && resolutions[i].height == height)
                    {
                        resolutionDropdown.value = i;
                        currentResolutionIndex = i;
                        break;
                    }
                }
            }
        }
        
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = PlayerPrefs.GetInt(FULLSCREEN_KEY, 1) == 1;
        }
        
        if (qualityDropdown != null)
        {
            int quality = PlayerPrefs.GetInt(QUALITY_KEY, QualitySettings.GetQualityLevel());
            qualityDropdown.value = quality;
            QualitySettings.SetQualityLevel(quality);
        }
        
        if (vsyncToggle != null)
        {
            vsyncToggle.isOn = PlayerPrefs.GetInt(VSYNC_KEY, 1) == 1;
            QualitySettings.vSyncCount = vsyncToggle.isOn ? 1 : 0;
        }
    }
    
    #endregion
}
