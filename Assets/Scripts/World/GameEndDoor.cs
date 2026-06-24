using UnityEngine;

/// <summary>
/// ติดบน GameObject ประตูจบเกม
/// เมื่อ Player เดินเข้าประตู จะเปิดหน้าสรุปสถิติ
///
/// วิธีตั้งค่า:
///   1. เพิ่ม Collider2D บน GameObject ประตู (Box/Polygon)
///   2. ติด Script นี้ → Collider จะถูกตั้งเป็น isTrigger อัตโนมัติ
///   3. (ทางเลือก) Assign GameEndScreenManager ใน Inspector
///      ถ้าไม่ Assign จะหา Instance อัตโนมัติ
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class GameEndDoor : MonoBehaviour
{
    [Header("References")]
    [Tooltip("ถ้า Assign ไว้จะใช้ตัวนี้ ถ้าไม่จะหา Instance อัตโนมัติ")]
    public GameEndScreenManager endScreenManager;

    [Header("Timing")]
    [Tooltip("หน่วงก่อนแสดงหน้าจบเกม (วินาที) เพื่อให้เห็น Animation เดินเข้าประตูก่อน")]
    public float activationDelay = 0.8f;

    [Header("Visual")]
    [Tooltip("GameObject ที่แสดงสัญลักษณ์ว่าเป็นประตูจบเกม เช่น ลูกศร / เอฟเฟกต์ Glow")]
    public GameObject doorIndicator;

    private bool triggered = false;

    // ──────────────────────────────────────────────────
    void Start()
    {
        // บังคับให้ Collider เป็น Trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null && !col.isTrigger)
        {
            col.isTrigger = true;
            Debug.LogWarning($"⚠️ GameEndDoor [{name}]: Collider2D set to isTrigger automatically.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        Debug.Log("🚪 Player entered the end door!");

        // ซ่อน indicator เมื่อ trigger
        if (doorIndicator != null)
            doorIndicator.SetActive(false);

        if (activationDelay > 0f)
            Invoke(nameof(TriggerEndScreen), activationDelay);
        else
            TriggerEndScreen();
    }

    void TriggerEndScreen()
    {
        GameEndScreenManager manager = endScreenManager != null
            ? endScreenManager
            : GameEndScreenManager.Instance;

        if (manager != null)
        {
            manager.ShowEndScreen();
        }
        else
        {
            Debug.LogError("❌ GameEndDoor: ไม่พบ GameEndScreenManager ใน Scene! กรุณาเพิ่มและ Assign.");
        }
    }

    // แสดง Gizmo ใน Editor เพื่อง่ายต่อการวาง
    private void OnDrawGizmos()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;

        Gizmos.color = new Color(0f, 1f, 0.4f, 0.35f);
        Gizmos.DrawCube(transform.position, col.bounds.size);
        Gizmos.color = new Color(0f, 1f, 0.4f, 0.9f);
        Gizmos.DrawWireCube(transform.position, col.bounds.size);
    }
}
