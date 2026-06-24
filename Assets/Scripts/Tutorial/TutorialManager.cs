using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Tutorial Manager - จัดการ Tutorial ทั้งหมดในเกม
/// รองรับ Step-by-Step, Conditions, Skip, และ Save Progress
/// </summary>
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }
    
    [Header("Tutorial Settings")]
    [Tooltip("เปิด Tutorial ตอนเริ่มเกมครั้งแรก")]
    public bool showTutorialOnFirstPlay = true;
    
    [Tooltip("อนุญาตให้ Skip Tutorial")]
    public bool allowSkip = true;
    
    [Header("Tutorial Steps")]
    public List<TutorialStep> tutorialSteps = new List<TutorialStep>();
    
    [Header("Current State")]
    public int currentStepIndex = -1;
    public bool isTutorialActive = false;
    public bool isTutorialCompleted = false;
    
    [Header("References")]
    public TutorialUI tutorialUI;
    
    // Events
    public System.Action<int> OnStepChanged;
    public System.Action OnTutorialStarted;
    public System.Action OnTutorialCompleted;
    
    // PlayerPrefs Keys
    private const string TUTORIAL_COMPLETED_KEY = "TutorialCompleted";
    
    void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        // Auto-find TutorialUI
        if (tutorialUI == null)
        {
            tutorialUI = FindFirstObjectByType<TutorialUI>();
        }
    }
    
    void Start()
    {
        // โหลดสถานะ Tutorial
        LoadTutorialProgress();
        
        // ถ้ายังไม่เคยทำ Tutorial และตั้งค่าให้แสดง
        if (!isTutorialCompleted && showTutorialOnFirstPlay && tutorialSteps.Count > 0)
        {
            // รอ 1 วินาทีก่อนเริ่ม Tutorial
            Invoke("StartTutorial", 1f);
        }
        else if (tutorialSteps.Count == 0)
        {
            Debug.Log("📚 Tutorial steps not configured. Add tutorial steps in the Inspector.");
        }
    }
    
    #region Public Methods
    
    /// <summary>
    /// เริ่ม Tutorial
    /// </summary>
    public void StartTutorial()
    {
        if (isTutorialActive)
        {
            Debug.LogWarning("⚠️ Tutorial is already active!");
            return;
        }
        
        if (tutorialSteps.Count == 0)
        {
            Debug.LogWarning("⚠️ No tutorial steps defined!");
            return;
        }
        
        Debug.Log("📚 Starting Tutorial...");
        isTutorialActive = true;
        currentStepIndex = 0;
        
        OnTutorialStarted?.Invoke();
        
        ShowCurrentStep();
    }
    
    /// <summary>
    /// ไปขั้นตอนต่อไป
    /// </summary>
    public void NextStep()
    {
        if (!isTutorialActive)
            return;
        
        currentStepIndex++;
        
        if (currentStepIndex >= tutorialSteps.Count)
        {
            CompleteTutorial();
        }
        else
        {
            ShowCurrentStep();
        }
    }
    
    /// <summary>
    /// ข้าม Tutorial
    /// </summary>
    public void SkipTutorial()
    {
        if (!allowSkip)
        {
            Debug.Log("⚠️ Skip is disabled!");
            return;
        }
        
        Debug.Log("⏭️ Tutorial skipped");
        CompleteTutorial();
    }
    
    /// <summary>
    /// รีเซ็ต Tutorial (สำหรับทดสอบ)
    /// </summary>
    public void ResetTutorial()
    {
        PlayerPrefs.DeleteKey(TUTORIAL_COMPLETED_KEY);
        isTutorialCompleted = false;
        currentStepIndex = -1;
        isTutorialActive = false;
        
        if (tutorialUI != null)
            tutorialUI.Hide();
        
        Debug.Log("🔄 Tutorial reset!");
    }
    
    /// <summary>
    /// เช็คว่า Tutorial ขั้นตอนใดเสร็จแล้วหรือยัง
    /// </summary>
    public bool IsStepCompleted(string stepId)
    {
        if (string.IsNullOrEmpty(stepId))
            return false;
        
        return PlayerPrefs.GetInt($"Tutorial_Step_{stepId}", 0) == 1;
    }
    
    /// <summary>
    /// ทำเครื่องหมายว่า action เฉพาะสำเร็จแล้ว (เช่น "HasJumped", "HasAttacked")
    /// </summary>
    public void MarkActionCompleted(string actionId)
    {
        if (string.IsNullOrEmpty(actionId))
            return;
        
        PlayerPrefs.SetInt($"Tutorial_Action_{actionId}", 1);
        PlayerPrefs.Save();
        
        Debug.Log($"✅ Action completed: {actionId}");
        
        // เช็คว่า step ปัจจุบันต้องการ action นี้ไหม
        CheckCurrentStepCondition();
    }
    
    #endregion
    
    #region Private Methods
    
    void ShowCurrentStep()
    {
        if (currentStepIndex < 0 || currentStepIndex >= tutorialSteps.Count)
            return;
        
        TutorialStep step = tutorialSteps[currentStepIndex];
        
        Debug.Log($"📖 Tutorial Step {currentStepIndex + 1}/{tutorialSteps.Count}: {step.title}");
        
        // แสดง UI
        if (tutorialUI != null)
        {
            tutorialUI.Show(step);
        }
        
        // Trigger event
        OnStepChanged?.Invoke(currentStepIndex);
        
        // ถ้าไม่ต้องรอ condition ให้ไปขั้นต่อไปเลยหลังจากเวลาผ่านไป
        if (!step.waitForCondition && step.autoAdvanceDelay > 0)
        {
            Invoke("NextStep", step.autoAdvanceDelay);
        }
    }
    
    void CheckCurrentStepCondition()
    {
        if (!isTutorialActive || currentStepIndex < 0 || currentStepIndex >= tutorialSteps.Count)
            return;
        
        TutorialStep step = tutorialSteps[currentStepIndex];
        
        if (step.waitForCondition && step.IsConditionMet())
        {
            Debug.Log($"✅ Condition met for step: {step.title}");
            
            // รอนิดก่อนไปขั้นต่อไป
            Invoke("NextStep", 0.5f);
        }
    }
    
    void CompleteTutorial()
    {
        Debug.Log("✅ Tutorial Completed!");
        
        isTutorialActive = false;
        isTutorialCompleted = true;
        
        // บันทึกสถานะ
        SaveTutorialProgress();
        
        // ซ่อน UI
        if (tutorialUI != null)
            tutorialUI.Hide();
        
        // Trigger event
        OnTutorialCompleted?.Invoke();
    }
    
    void LoadTutorialProgress()
    {
        isTutorialCompleted = PlayerPrefs.GetInt(TUTORIAL_COMPLETED_KEY, 0) == 1;
        
        if (isTutorialCompleted)
        {
            Debug.Log("📚 Tutorial already completed");
        }
    }
    
    void SaveTutorialProgress()
    {
        PlayerPrefs.SetInt(TUTORIAL_COMPLETED_KEY, 1);
        
        // บันทึกแต่ละ step
        for (int i = 0; i < tutorialSteps.Count; i++)
        {
            if (!string.IsNullOrEmpty(tutorialSteps[i].stepId))
            {
                PlayerPrefs.SetInt($"Tutorial_Step_{tutorialSteps[i].stepId}", 1);
            }
        }
        
        PlayerPrefs.Save();
    }
    
    #endregion
    
    #region Debug
    
    void Update()
    {
        // Debug: กด F1 เพื่อรีเซ็ต Tutorial
        if (Input.GetKeyDown(KeyCode.F1))
        {
            ResetTutorial();
        }
        
        // เช็ค condition ของ step ปัจจุบัน
        if (isTutorialActive)
        {
            CheckCurrentStepCondition();
        }
    }
    
    [ContextMenu("Start Tutorial (Debug)")]
    void DebugStartTutorial()
    {
        StartTutorial();
    }
    
    [ContextMenu("Reset Tutorial (Debug)")]
    void DebugResetTutorial()
    {
        ResetTutorial();
    }
    
    [ContextMenu("Skip Tutorial (Debug)")]
    void DebugSkipTutorial()
    {
        SkipTutorial();
    }
    
    #endregion
}

/// <summary>
/// Tutorial Step - แต่ละขั้นตอนของ Tutorial
/// </summary>
[System.Serializable]
public class TutorialStep
{
    [Header("Basic Info")]
    [Tooltip("ID ของ step (ใช้สำหรับบันทึก progress)")]
    public string stepId = "";
    
    [Tooltip("ชื่อขั้นตอน")]
    public string title = "Tutorial Step";
    
    [TextArea(3, 6)]
    [Tooltip("ข้อความที่จะแสดง")]
    public string message = "This is a tutorial message.";
    
    [Header("Timing")]
    [Tooltip("รอ condition ก่อนไปขั้นต่อไป")]
    public bool waitForCondition = false;
    
    [Tooltip("เวลารอก่อนไปขั้นต่อไปอัตโนมัติ (ถ้าไม่รอ condition)")]
    public float autoAdvanceDelay = 3f;
    
    [Header("Condition")]
    [Tooltip("ประเภท condition ที่ต้องรอ")]
    public TutorialConditionType conditionType = TutorialConditionType.None;
    
    [Tooltip("Action ID ที่ต้องรอ (เช่น 'HasJumped', 'HasAttacked')")]
    public string requiredActionId = "";
    
    [Tooltip("Key ที่ต้องกด (ถ้า conditionType = KeyPress)")]
    public KeyCode requiredKey = KeyCode.None;
    
    [Header("Highlight")]
    [Tooltip("Highlight UI element (ถ้ามี)")]
    public string highlightObjectName = "";
    
    [Header("Position")]
    [Tooltip("ตำแหน่งแสดง UI (Center, Top, Bottom)")]
    public TutorialPosition position = TutorialPosition.Bottom;
    
    /// <summary>
    /// เช็คว่า condition สำเร็จหรือยัง
    /// </summary>
    public bool IsConditionMet()
    {
        switch (conditionType)
        {
            case TutorialConditionType.None:
                return true;
                
            case TutorialConditionType.ActionCompleted:
                if (string.IsNullOrEmpty(requiredActionId))
                    return true;
                return PlayerPrefs.GetInt($"Tutorial_Action_{requiredActionId}", 0) == 1;
                
            case TutorialConditionType.KeyPress:
                return Input.GetKeyDown(requiredKey);
                
            case TutorialConditionType.Custom:
                // สำหรับ custom logic จาก code อื่น
                return false;
                
            default:
                return false;
        }
    }
}

/// <summary>
/// ประเภท Condition ของ Tutorial
/// </summary>
public enum TutorialConditionType
{
    None,               // ไม่มี condition (ไปต่อเลย)
    ActionCompleted,    // รอให้ทำ action เสร็จ (เช่น กระโดด, โจมตี)
    KeyPress,           // รอกดปุ่ม
    Custom              // Custom logic จาก code อื่น
}

/// <summary>
/// ตำแหน่งแสดง Tutorial UI
/// </summary>
public enum TutorialPosition
{
    Center,
    Top,
    Bottom,
    Left,
    Right
}
