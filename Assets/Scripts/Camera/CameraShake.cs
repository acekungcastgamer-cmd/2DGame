using UnityEngine;

/// <summary>
/// Helper Class สำหรับ Camera Shake
/// เรียกใช้ง่ายๆ จากไหนก็ได้: CameraShake.Shake(0.3f, 0.5f);
/// </summary>
public class CameraShake : MonoBehaviour
{
    private static CameraShake instance;
    public static CameraShake Instance
    {
        get
        {
            if (instance == null)
            {
                // Auto-find CameraShake in scene
                instance = FindFirstObjectByType<CameraShake>();
                
                // ถ้ายังไม่มี ให้สร้างใหม่
                if (instance == null)
                {
                    GameObject obj = new GameObject("CameraShake");
                    instance = obj.AddComponent<CameraShake>();
                    Debug.Log("📷 CameraShake: Auto-created singleton");
                }
            }
            return instance;
        }
    }
    
    private CameraController cameraController;
    
    [Header("Preset Shakes")]
    [Tooltip("สั่นเบาๆ (เช่น เดิน, กระโดด)")]
    public ShakePreset lightShake = new ShakePreset(0.1f, 0.1f);
    
    [Tooltip("สั่นกลางๆ (เช่น โจมตี, รับดาเมจ)")]
    public ShakePreset mediumShake = new ShakePreset(0.2f, 0.3f);
    
    [Tooltip("สั่นแรง (เช่น explosion, boss attack)")]
    public ShakePreset strongShake = new ShakePreset(0.4f, 0.6f);
    
    void Awake()
    {
        // Singleton pattern
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    
    void Start()
    {
        // Find CameraController
        cameraController = Camera.main?.GetComponent<CameraController>();
        
        if (cameraController == null)
        {
            Debug.LogWarning("⚠️ CameraShake: CameraController not found on Main Camera!");
        }
    }
    
    /// <summary>
    /// สั่นกล้อง (กำหนดเอง)
    /// </summary>
    public static void Shake(float duration, float magnitude)
    {
        if (Instance.cameraController != null)
        {
            Instance.cameraController.Shake(duration, magnitude);
        }
    }
    
    /// <summary>
    /// สั่นเบา (Light)
    /// </summary>
    public static void ShakeLight()
    {
        Shake(Instance.lightShake.duration, Instance.lightShake.magnitude);
    }
    
    /// <summary>
    /// สั่นกลาง (Medium)
    /// </summary>
    public static void ShakeMedium()
    {
        Shake(Instance.mediumShake.duration, Instance.mediumShake.magnitude);
    }
    
    /// <summary>
    /// สั่นแรง (Strong)
    /// </summary>
    public static void ShakeStrong()
    {
        Shake(Instance.strongShake.duration, Instance.strongShake.magnitude);
    }
}

/// <summary>
/// Shake Preset (ค่ากำหนดล่วงหน้า)
/// </summary>
[System.Serializable]
public class ShakePreset
{
    [Tooltip("ระยะเวลา (วินาที)")]
    public float duration;
    
    [Tooltip("ความแรง")]
    public float magnitude;
    
    public ShakePreset(float duration, float magnitude)
    {
        this.duration = duration;
        this.magnitude = magnitude;
    }
}
