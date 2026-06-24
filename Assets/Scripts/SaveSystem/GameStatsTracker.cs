using UnityEngine;

/// <summary>
/// ติดตามสถิติเกมตลอด Session:
///   - จำนวนครั้งที่เสียชีวิต
///   - จำนวนมอนสเตอร์ที่กำจัด
///   - เวลาเล่น (วินาที)
/// เป็น DontDestroyOnLoad ดังนั้นจึงคงอยู่ข้ามฉาก
/// </summary>
public class GameStatsTracker : MonoBehaviour
{
    public static GameStatsTracker Instance { get; private set; }

    // ใช้สำหรับป้องกัน singleton auto-create ตอน teardown
    private static bool isShuttingDown = false;
    public static GameStatsTracker ExistingInstance => isShuttingDown ? null : Instance;

    // ── สถิติ ──────────────────────────────────────────
    public int TotalDeaths  { get; private set; } = 0;
    public int TotalKills   { get; private set; } = 0;
    public float PlayTimeSeconds { get; private set; } = 0f;

    private bool trackTime = true;

    // ──────────────────────────────────────────────────
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            isShuttingDown = false;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnApplicationQuit() => isShuttingDown = true;

    void OnDestroy()
    {
        if (Instance == this)
            isShuttingDown = true;
    }

    void Update()
    {
        if (trackTime)
            PlayTimeSeconds += UnityEngine.Time.deltaTime;
    }

    // ── API สำหรับ Scripts อื่น ──────────────────────

    /// <summary>เรียกเมื่อผู้เล่นเสียชีวิต</summary>
    public void RegisterDeath()
    {
        TotalDeaths++;
        UnityEngine.Debug.Log($"💀 Death registered. Total: {TotalDeaths}");
    }

    /// <summary>เรียกเมื่อมอนสเตอร์ตาย</summary>
    public void RegisterKill()
    {
        TotalKills++;
        UnityEngine.Debug.Log($"⚔️ Kill registered. Total: {TotalKills}");
    }

    /// <summary>หยุดนับเวลา (เรียกตอนแสดงหน้าจบเกม)</summary>
    public void PauseTimer() => trackTime = false;

    /// <summary>เริ่มนับเวลาอีกครั้ง</summary>
    public void ResumeTimer() => trackTime = true;

    /// <summary>รีเซ็ตสถิติทั้งหมด (เรียกตอนเริ่มเกมใหม่)</summary>
    public void Reset()
    {
        TotalDeaths   = 0;
        TotalKills    = 0;
        PlayTimeSeconds = 0f;
        trackTime     = true;
    }

    /// <summary>คืนค่าเวลาในรูปแบบ hh:mm:ss หรือ mm:ss</summary>
    public string GetFormattedPlayTime()
    {
        int total   = UnityEngine.Mathf.FloorToInt(PlayTimeSeconds);
        int hours   = total / 3600;
        int minutes = (total % 3600) / 60;
        int seconds = total % 60;

        return hours > 0
            ? $"{hours:00}:{minutes:00}:{seconds:00}"
            : $"{minutes:00}:{seconds:00}";
    }
}
