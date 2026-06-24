using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// จัดการหน้าจบเกม — แสดงสรุปสถิติและปุ่มกลับเมนูหลัก
/// 
/// การตั้งค่าใน Inspector:
///   1. สร้าง Canvas → Panel (endScreenPanel)
///   2. เพิ่ม TextMeshPro สำหรับ titleText, deathCountText, killCountText, playTimeText
///   3. เพิ่ม Button สำหรับ mainMenuButton
///   4. Assign ทั้งหมดใน Inspector
/// </summary>
public class GameEndScreenManager : MonoBehaviour
{
    public static GameEndScreenManager Instance { get; private set; }

    [Header("Panel")]
    public GameObject endScreenPanel;

    [Header("Stats Labels")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI deathCountText;
    public TextMeshProUGUI killCountText;
    public TextMeshProUGUI playTimeText;

    [Header("Button")]
    public Button mainMenuButton;

    [Header("Settings")]
    public string mainMenuSceneName = "MainMenu";

    // ──────────────────────────────────────────────────
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (endScreenPanel != null)
            endScreenPanel.SetActive(false);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenu);
    }

    // ── Public API ────────────────────────────────────

    /// <summary>
    /// แสดงหน้าจบเกม พร้อมสถิติการเล่น
    /// เรียกจาก GameEndDoor
    /// </summary>
    public void ShowEndScreen()
    {
        if (endScreenPanel == null)
        {
            Debug.LogError("❌ GameEndScreenManager: endScreenPanel ยังไม่ได้ Assign!");
            return;
        }

        // หยุดเวลาเกม
        Time.timeScale = 0f;

        // หยุดนับเวลาสถิติ
        if (GameStatsTracker.Instance != null)
            GameStatsTracker.Instance.PauseTimer();

        // อัพเดทข้อความสถิติ
        RefreshStatsUI();

        endScreenPanel.SetActive(true);

        // แสดง Cursor เพื่อกดปุ่ม
        CursorVisibilityManager.ForceMenuCursorVisible();

        Debug.Log("🏁 Game End Screen displayed!");
    }

    // ── Private Helpers ───────────────────────────────

    void RefreshStatsUI()
    {
        GameStatsTracker tracker = GameStatsTracker.Instance;

        if (titleText != null)
            titleText.text = "JOURNEY COMPLETE";

        if (deathCountText != null)
        {
            int deaths = tracker != null ? tracker.TotalDeaths : 0;
            deathCountText.text = $"Deaths\n{deaths}";
        }

        if (killCountText != null)
        {
            int kills = tracker != null ? tracker.TotalKills : 0;
            killCountText.text = $"Enemies Defeated\n{kills}";
        }

        if (playTimeText != null)
        {
            string timeStr = tracker != null ? tracker.GetFormattedPlayTime() : "00:00";
            playTimeText.text = $"Play Time\n{timeStr}";
        }
    }

    void OnMainMenu()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();

        // รีเซ็ตเวลาก่อนเปลี่ยน Scene
        Time.timeScale = 1f;

        // รีเซ็ตสถิติสำหรับรอบใหม่
        if (GameStatsTracker.Instance != null)
            GameStatsTracker.Instance.Reset();

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
