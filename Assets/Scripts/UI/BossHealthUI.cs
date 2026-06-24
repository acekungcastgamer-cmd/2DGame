using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays boss HP and state by subscribing to BossController events.
/// </summary>
public class BossHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossController boss;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI bossNameText;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Visual")]
    [SerializeField] private bool hideUntilFightStarts = true;
    [SerializeField] private float sliderLerpSpeed = 10f;

    private float displayedNormalizedValue = 1f;
    private float targetNormalizedValue = 1f;

    private void Awake()
    {
        if (boss == null)
        {
            boss = FindFirstObjectByType<BossController>();
        }

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = 1f;
        }

        SetVisible(!hideUntilFightStarts);
    }

    private void OnEnable()
    {
        SubscribeBoss();
        RefreshFromBoss();
    }

    private void OnDisable()
    {
        UnsubscribeBoss();
    }

    private void Update()
    {
        if (healthSlider == null)
        {
            return;
        }

        displayedNormalizedValue = Mathf.Lerp(displayedNormalizedValue, targetNormalizedValue, Time.deltaTime * sliderLerpSpeed);
        healthSlider.value = displayedNormalizedValue;
    }

    private void SubscribeBoss()
    {
        if (boss == null)
        {
            return;
        }

        boss.OnFightStarted -= HandleFightStarted;
        boss.OnFightStarted += HandleFightStarted;

        boss.OnHealthChanged -= HandleHealthChanged;
        boss.OnHealthChanged += HandleHealthChanged;

        boss.OnDefeated -= HandleDefeated;
        boss.OnDefeated += HandleDefeated;
    }

    private void UnsubscribeBoss()
    {
        if (boss == null)
        {
            return;
        }

        boss.OnFightStarted -= HandleFightStarted;
        boss.OnHealthChanged -= HandleHealthChanged;
        boss.OnDefeated -= HandleDefeated;
    }

    private void HandleFightStarted(BossController startedBoss)
    {
        if (startedBoss != boss)
        {
            return;
        }

        SetVisible(true);
        RefreshFromBoss();
    }

    private void HandleHealthChanged(float current, float max)
    {
        float safeMax = Mathf.Max(1f, max);
        targetNormalizedValue = Mathf.Clamp01(current / safeMax);

        if (healthText != null)
        {
            healthText.text = Mathf.RoundToInt(current) + " / " + Mathf.RoundToInt(max);
        }
    }

    private void HandleDefeated(BossController defeatedBoss)
    {
        if (defeatedBoss != boss)
        {
            return;
        }

        targetNormalizedValue = 0f;
    }

    private void RefreshFromBoss()
    {
        if (boss == null)
        {
            return;
        }

        if (bossNameText != null)
        {
            bossNameText.text = boss.BossDisplayName;
        }

        HandleHealthChanged(boss.CurrentHealth, boss.MaxHealth);

        if (!boss.FightStarted && hideUntilFightStarts)
        {
            SetVisible(false);
        }
    }

    private void SetVisible(bool visible)
    {
        if (canvasGroup == null)
        {
            // Keep UI active to continue receiving boss events when no CanvasGroup is set.
            return;
        }

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
    }
}
