using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// แพลตฟอร์มเคลื่อนที่อัตโนมัติ - เคลื่อนที่ตามจุด Waypoints หลายจุด
/// รองรับการเคลื่อนที่แบบซับซ้อน: ขึ้น-ลง-ซ้าย-ขวา-เฉียง ตามต้องการ
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("ความเร็วในการเคลื่อนที่")]
    public float speed = 2f;
    
    [Header("Waypoints (กำหนดจุดเคลื่อนที่)")]
    [Tooltip("จุดเคลื่อนที่ทั้งหมด (Relative Offset จากตำแหน่งเริ่มต้น)")]
    public List<Vector3> waypoints = new List<Vector3>()
    {
        new Vector3(0, 0, 0),    // จุดเริ่มต้น
        new Vector3(5, 0, 0)     // ขวา 5 หน่วย
    };
    
    [Header("Wait Time")]
    [Tooltip("เวลาหยุดรอที่แต่ละจุด (วินาที)")]
    public float waitTime = 1f;
    
    [Header("Movement Options")]
    [Tooltip("วนลูปกลับจุดแรก (Loop) หรือย้อนกลับ (PingPong)")]
    public bool loopMode = true;
    
    [Tooltip("เริ่มจาก Waypoint index (0 = จุดแรก)")]
    public int startWaypointIndex = 0;
    
    private Vector3 startPosition;
    private List<Vector3> worldWaypoints = new List<Vector3>();
    private int currentWaypointIndex = 0;
    private int direction = 1; // 1 = ไปข้างหน้า, -1 = ย้อนกลับ
    private float waitTimer = 0f;
    private bool isWaiting = false;
    
    void Start()
    {
        // บันทึกตำแหน่งเริ่มต้น
        startPosition = transform.position;
        
        // แปลง Waypoints จาก Relative Offset เป็น World Position
        worldWaypoints.Clear();
        foreach (Vector3 waypoint in waypoints)
        {
            worldWaypoints.Add(startPosition + waypoint);
        }
        
        // ตรวจสอบว่ามี Waypoints อย่างน้อย 2 จุด
        if (worldWaypoints.Count < 2)
        {
            Debug.LogError("MovingPlatform ต้องมีอย่างน้อย 2 Waypoints!");
            enabled = false;
            return;
        }
        
        // ตั้งค่าเริ่มต้น
        currentWaypointIndex = Mathf.Clamp(startWaypointIndex, 0, worldWaypoints.Count - 1);
        transform.position = worldWaypoints[currentWaypointIndex];
        
        // เป้าหมายถัดไป
        MoveToNextWaypoint();
    }
    
    void FixedUpdate()
    {
        if (worldWaypoints.Count < 2) return;
        
        // ถ้ากำลังรออยู่
        if (isWaiting)
        {
            waitTimer += Time.fixedDeltaTime;
            if (waitTimer >= waitTime)
            {
                isWaiting = false;
                waitTimer = 0f;
                MoveToNextWaypoint();
            }
            return;
        }
        
        // เคลื่อนที่ไปยัง Waypoint ปัจจุบัน
        Vector3 targetPosition = worldWaypoints[currentWaypointIndex];
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.fixedDeltaTime
        );
        
        // ตรวจสอบว่าถึง Waypoint หรือยัง
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            transform.position = targetPosition;
            isWaiting = true;
        }
    }
    
    /// <summary>
    /// เคลื่อนที่ไปยัง Waypoint ถัดไป
    /// </summary>
    void MoveToNextWaypoint()
    {
        if (loopMode)
        {
            // โหมด Loop: วนกลับจุดแรก
            currentWaypointIndex++;
            if (currentWaypointIndex >= worldWaypoints.Count)
            {
                currentWaypointIndex = 0;
            }
        }
        else
        {
            // โหมด PingPong: ไป-กลับ
            currentWaypointIndex += direction;
            
            // ถ้าถึงจุดสุดท้าย ให้ย้อนกลับ
            if (currentWaypointIndex >= worldWaypoints.Count)
            {
                currentWaypointIndex = worldWaypoints.Count - 2;
                direction = -1;
            }
            // ถ้ากลับถึงจุดแรก ให้เดินไปข้างหน้า
            else if (currentWaypointIndex < 0)
            {
                currentWaypointIndex = 1;
                direction = 1;
            }
        }
    }
    
    /// <summary>
    /// ทำให้ Player ติดกับแพลตฟอร์ม
    /// </summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(AttachPlayerDelayed(collision.transform));
        }
    }
    
    /// <summary>
    /// ปล่อย Player เมื่อออกจากแพลตฟอร์ม
    /// </summary>
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(DetachPlayerDelayed(collision.transform));
        }
    }
    
    /// <summary>
    /// เชื่อมต่อ Player กับแพลตฟอร์มแบบ delayed
    /// </summary>
    System.Collections.IEnumerator AttachPlayerDelayed(Transform playerTransform)
    {
        yield return null;
        if (playerTransform != null)
        {
            playerTransform.SetParent(transform);
        }
    }
    
    /// <summary>
    /// ปลดการเชื่อมต่อ Player จากแพลตฟอร์มแบบ delayed
    /// </summary>
    System.Collections.IEnumerator DetachPlayerDelayed(Transform playerTransform)
    {
        yield return null;
        if (playerTransform != null)
        {
            playerTransform.SetParent(null);
        }
    }
    
    /// <summary>
    /// แสดงเส้นทางการเคลื่อนที่ใน Scene Editor
    /// </summary>
    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count < 2) return;
        
        Vector3 basePosition = Application.isPlaying ? startPosition : transform.position;
        
        // วาดเส้นทางและจุด Waypoints
        for (int i = 0; i < waypoints.Count; i++)
        {
            Vector3 worldPos = basePosition + waypoints[i];
            
            // วาดจุด Waypoint
            if (i == 0)
            {
                // จุดเริ่มต้น (สีเขียว)
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(worldPos, 0.4f);
            }
            else if (i == waypoints.Count - 1)
            {
                // จุดสุดท้าย (สีแดง)
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(worldPos, 0.4f);
            }
            else
            {
                // จุดกลางทาง (สีเหลือง)
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(worldPos, 0.3f);
            }
            
            // วาดเส้นเชื่อมระหว่างจุด
            if (i > 0)
            {
                Vector3 prevWorldPos = basePosition + waypoints[i - 1];
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(prevWorldPos, worldPos);
                
                // วาดลูกศร (ทิศทาง)
                Vector3 direction = (worldPos - prevWorldPos).normalized;
                Vector3 midPoint = (prevWorldPos + worldPos) / 2f;
                DrawArrow(midPoint, direction, 0.5f);
            }
            
            // ถ้าเป็น Loop Mode ให้วาดเส้นกลับจุดแรก
            if (loopMode && i == waypoints.Count - 1)
            {
                Vector3 firstWorldPos = basePosition + waypoints[0];
                Gizmos.color = new Color(0, 1, 1, 0.5f);
                Gizmos.DrawLine(worldPos, firstWorldPos);
            }
        }
    }
    
    /// <summary>
    /// วาดลูกศรแสดงทิศทาง
    /// </summary>
    void DrawArrow(Vector3 position, Vector3 direction, float size)
    {
        Vector3 right = Vector3.Cross(direction, Vector3.forward).normalized * size * 0.3f;
        Vector3 arrowTip = position + direction * size * 0.3f;
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(arrowTip, arrowTip - direction * size * 0.2f + right);
        Gizmos.DrawLine(arrowTip, arrowTip - direction * size * 0.2f - right);
    }
}
