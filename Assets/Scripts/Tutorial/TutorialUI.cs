using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Tutorial UI - แสดง Tutorial messages และ controls
/// </summary>
public class TutorialUI : MonoBehaviour
{
    [Header("Main Panel")]
    public GameObject tutorialPanel;
    public CanvasGroup canvasGroup;
    
    [Header("Text Elements")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI stepCounterText; // "Step 1/5"
    
    [Header("Buttons")]
    public Button nextButton;
    public Button skipButton;
    public GameObject waitingIndicator; // แสดงว่ากำลังรอ condition
    
    [Header("Animation")]
    public float fadeSpeed = 5f;
    
    [Header("Positioning")]
    public RectTransform contentRectTransform;
    
    private bool isVisible = false;
    private TutorialStep currentStep;
    
    void Awake()
    {
        // Auto-setup
        if (tutorialPanel == null)
            tutorialPanel = gameObject;
        
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
        
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        // Setup buttons
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextButtonClicked);
        }
        
        if (skipButton != null)
        {
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(OnSkipButtonClicked);
        }
        
        // ซ่อน UI ตอนเริ่มต้น
        Hide(instant: true);
    }
    
    void Update()
    {
        // Fade animation
        if (isVisible)
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 1f, fadeSpeed * Time.deltaTime);
        }
        else
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 0f, fadeSpeed * Time.deltaTime);
            
            if (canvasGroup.alpha < 0.01f && tutorialPanel != null)
            {
                tutorialPanel.SetActive(false);
            }
        }
    }
    
    #region Public Methods
    
    /// <summary>
    /// แสดง Tutorial UI พร้อม step
    /// </summary>
    public void Show(TutorialStep step)
    {
        if (step == null)
        {
            Debug.LogWarning("⚠️ TutorialUI: Null step provided!");
            return;
        }
        
        currentStep = step;
        isVisible = true;
        
        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);
        
        // อัปเดตข้อความ
        UpdateTexts();
        
        // อัปเดตปุ่ม
        UpdateButtons();
        
        // อัปเดตตำแหน่ง
        UpdatePosition();
        
        // เล่นเสียง
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
    }
    
    /// <summary>
    /// ซ่อน Tutorial UI
    /// </summary>
    public void Hide(bool instant = false)
    {
        isVisible = false;
        
        if (instant)
        {
            canvasGroup.alpha = 0f;
            if (tutorialPanel != null)
                tutorialPanel.SetActive(false);
        }
    }
    
    #endregion
    
    #region Private Methods
    
    void UpdateTexts()
    {
        // Title
        if (titleText != null)
        {
            titleText.text = currentStep.title;
        }
        
        // Message
        if (messageText != null)
        {
            messageText.text = currentStep.message;
        }
        
        // Step counter
        if (stepCounterText != null && TutorialManager.Instance != null)
        {
            int current = TutorialManager.Instance.currentStepIndex + 1;
            int total = TutorialManager.Instance.tutorialSteps.Count;
            stepCounterText.text = $"ขั้นตอน {current}/{total}";
        }
    }
    
    void UpdateButtons()
    {
        // Next button
        if (nextButton != null)
        {
            // ถ้ารอ condition ให้ซ่อนปุ่ม Next
            nextButton.gameObject.SetActive(!currentStep.waitForCondition);
        }
        
        // Waiting indicator
        if (waitingIndicator != null)
        {
            waitingIndicator.SetActive(currentStep.waitForCondition);
        }
        
        // Skip button
        if (skipButton != null && TutorialManager.Instance != null)
        {
            skipButton.gameObject.SetActive(TutorialManager.Instance.allowSkip);
        }
    }
    
    void UpdatePosition()
    {
        if (contentRectTransform == null)
            return;
        
        // ตั้งค่าตำแหน่งตาม TutorialPosition
        switch (currentStep.position)
        {
            case TutorialPosition.Center:
                contentRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                contentRectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                contentRectTransform.anchoredPosition = Vector2.zero;
                break;
                
            case TutorialPosition.Top:
                contentRectTransform.anchorMin = new Vector2(0.5f, 1f);
                contentRectTransform.anchorMax = new Vector2(0.5f, 1f);
                contentRectTransform.anchoredPosition = new Vector2(0, -100);
                break;
                
            case TutorialPosition.Bottom:
                contentRectTransform.anchorMin = new Vector2(0.5f, 0f);
                contentRectTransform.anchorMax = new Vector2(0.5f, 0f);
                contentRectTransform.anchoredPosition = new Vector2(0, 100);
                break;
                
            case TutorialPosition.Left:
                contentRectTransform.anchorMin = new Vector2(0f, 0.5f);
                contentRectTransform.anchorMax = new Vector2(0f, 0.5f);
                contentRectTransform.anchoredPosition = new Vector2(100, 0);
                break;
                
            case TutorialPosition.Right:
                contentRectTransform.anchorMin = new Vector2(1f, 0.5f);
                contentRectTransform.anchorMax = new Vector2(1f, 0.5f);
                contentRectTransform.anchoredPosition = new Vector2(-100, 0);
                break;
        }
    }
    
    void OnNextButtonClicked()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
        
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.NextStep();
        }
    }
    
    void OnSkipButtonClicked()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSFX();
        
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.SkipTutorial();
        }
    }
    
    #endregion
}
