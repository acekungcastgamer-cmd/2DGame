using UnityEngine;

/// <summary>
/// Tutorial Trigger - ทริกเกอร์ Tutorial เมื่อเข้าเงื่อนไข
/// ใช้สำหรับสอนผู้เล่นตาม context (เช่น เข้า zone, เจอศัตรูครั้งแรก)
/// </summary>
public class TutorialTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [Tooltip("Tutorial Step ID ที่จะแสดง")]
    public string tutorialStepId = "";
    
    [Tooltip("ข้อความที่จะแสดง")]
    [TextArea(3, 5)]
    public string message = "นี่คือ Tutorial";
    
    [Tooltip("ทริกเกอร์ครั้งเดียวแล้วทำลาย")]
    public bool triggerOnce = true;
    
    [Tooltip("ตรวจสอบว่าเคยทริกเกอร์แล้วหรือไม่")]
    public bool checkIfAlreadyTriggered = true;
    
    [Header("Trigger Type")]
    public TutorialTriggerType triggerType = TutorialTriggerType.OnTriggerEnter;
    
    [Header("Condition")]
    [Tooltip("ทริกเกอร์เฉพาะกับ Tag นี้ (เช่น 'Player')")]
    public string requiredTag = "Player";
    
    private bool hasTriggered = false;
    
    void Start()
    {
        // เช็คว่าเคยทริกเกอร์แล้วหรือไม่
        if (checkIfAlreadyTriggered && !string.IsNullOrEmpty(tutorialStepId))
        {
            if (PlayerPrefs.GetInt($"Tutorial_Trigger_{tutorialStepId}", 0) == 1)
            {
                hasTriggered = true;
                Debug.Log($"📚 Tutorial trigger '{tutorialStepId}' already triggered - destroying");
                Destroy(gameObject);
                return;
            }
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerType != TutorialTriggerType.OnTriggerEnter)
            return;
        
        TryTrigger(other.tag);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggerType != TutorialTriggerType.OnCollisionEnter)
            return;
        
        TryTrigger(collision.gameObject.tag);
    }
    
    /// <summary>
    /// ทริกเกอร์ Tutorial ด้วย code
    /// </summary>
    public void ManualTrigger()
    {
        if (triggerType != TutorialTriggerType.Manual)
            return;
        
        TryTrigger(requiredTag);
    }
    
    void TryTrigger(string tag)
    {
        // เช็คว่าทริกเกอร์แล้วหรือยัง
        if (hasTriggered)
            return;
        
        // เช็ค Tag
        if (!string.IsNullOrEmpty(requiredTag) && tag != requiredTag)
            return;
        
        // ทริกเกอร์!
        Trigger();
    }
    
    void Trigger()
    {
        Debug.Log($"📚 Tutorial triggered: {tutorialStepId}");
        
        hasTriggered = true;
        
        // บันทึกว่าทริกเกอร์แล้ว
        if (!string.IsNullOrEmpty(tutorialStepId))
        {
            PlayerPrefs.SetInt($"Tutorial_Trigger_{tutorialStepId}", 1);
            PlayerPrefs.Save();
        }
        
        // แสดงข้อความ Tutorial
        ShowTutorialMessage();
        
        // ทำลายถ้าตั้งค่าให้ trigger once
        if (triggerOnce)
        {
            Destroy(gameObject, 0.5f);
        }
    }
    
    void ShowTutorialMessage()
    {
        // หา TutorialUI
        TutorialUI tutorialUI = FindFirstObjectByType<TutorialUI>();
        
        if (tutorialUI != null)
        {
            // สร้าง temporary step
            TutorialStep tempStep = new TutorialStep
            {
                stepId = tutorialStepId,
                title = "💡 คำแนะนำ",
                message = message,
                waitForCondition = false,
                autoAdvanceDelay = 5f,
                position = TutorialPosition.Bottom
            };
            
            tutorialUI.Show(tempStep);
            
            // ซ่อนหลังจากเวลาผ่านไป
            Invoke("HideTutorialUI", 5f);
        }
    }
    
    void HideTutorialUI()
    {
        TutorialUI tutorialUI = FindFirstObjectByType<TutorialUI>();
        if (tutorialUI != null)
        {
            tutorialUI.Hide();
        }
    }
    
    void OnDrawGizmos()
    {
        // แสดง icon ใน Scene view
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up, $"📚 {tutorialStepId}");
        #endif
    }
}

/// <summary>
/// ประเภทการทริกเกอร์ Tutorial
/// </summary>
public enum TutorialTriggerType
{
    OnTriggerEnter,     // ใช้ OnTriggerEnter2D
    OnCollisionEnter,   // ใช้ OnCollisionEnter2D
    Manual              // เรียกจาก code ด้วย ManualTrigger()
}
