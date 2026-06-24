using UnityEngine;

/// <summary>
/// จุดเกิดของ Player ใน Scene
/// </summary>
public class SpawnPoint : MonoBehaviour
{
    [Header("Spawn Point Settings")]
    public string spawnPointName = "SpawnPoint_1";
    public bool isDefaultSpawn = false; // จุดเกิดเริ่มต้นถ้าไม่ระบุ
    
    [Header("Visual (Editor Only)")]
    public Color gizmoColor = Color.green;
    
    void Start()
    {
        // ตรวจสอบว่า Player ต้องเกิดที่นี่หรือไม่
        CheckAndSpawnPlayer();
    }
    
    void CheckAndSpawnPlayer()
    {
        // อ่านชื่อ Spawn Point ที่ต้องการจาก PlayerPrefs
        string targetSpawn = PlayerPrefs.GetString("TargetSpawnPoint", "");
        
        bool shouldSpawn = false;
        
        if (!string.IsNullOrEmpty(targetSpawn))
        {
            // ถ้าระบุชื่อ Spawn Point มา
            if (spawnPointName == targetSpawn)
            {
                shouldSpawn = true;
                Debug.Log($"📍 Player will spawn at: {spawnPointName}");
            }
        }
        else if (isDefaultSpawn)
        {
            // ถ้าไม่ระบุ ให้ใช้ default spawn
            shouldSpawn = true;
            Debug.Log($"📍 Player will spawn at default: {spawnPointName}");
        }
        
        if (shouldSpawn)
        {
            SpawnPlayerHere();
            
            // ล้างค่า PlayerPrefs
            PlayerPrefs.DeleteKey("TargetSpawnPoint");
            PlayerPrefs.Save();
        }
    }
    
    void SpawnPlayerHere()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = transform.position;
            Debug.Log($"✅ Player spawned at {spawnPointName}: {transform.position}");
        }
        else
        {
            Debug.LogWarning("⚠️ Player not found! Cannot spawn.");
        }
    }
    
    void OnDrawGizmos()
    {
        // วาดจุดเกิดใน Scene View
        Gizmos.color = gizmoColor;
        
        // วาดวงกลม
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        // วาดลูกศร
        Vector3 arrowStart = transform.position + Vector3.up * 1.5f;
        Vector3 arrowEnd = transform.position;
        Gizmos.DrawLine(arrowStart, arrowEnd);
        
        // วาดหัวลูกศร
        Vector3 left = arrowEnd + new Vector3(-0.3f, 0.3f, 0);
        Vector3 right = arrowEnd + new Vector3(0.3f, 0.3f, 0);
        Gizmos.DrawLine(arrowEnd, left);
        Gizmos.DrawLine(arrowEnd, right);
        
        // วาดข้อความ (ใน Scene View)
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, spawnPointName);
        #endif
    }
    
    void OnDrawGizmosSelected()
    {
        // เมื่อเลือก Spawn Point ให้แสดงวงกลมใหญ่ขึ้น
        Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.3f);
        Gizmos.DrawSphere(transform.position, 1f);
    }
}
