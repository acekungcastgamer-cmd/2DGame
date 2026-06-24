using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI แสดงจำนวนเงินของผู้เล่น พร้อม Animation
/// </summary>
public class CurrencyUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private Image goldIcon;

    [Header("Animation Settings")]
    [SerializeField] private bool enableAnimation = true;
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 1, 1, 1);

    [Header("Color Settings")]
    [SerializeField] private Color gainColor = Color.green;
    [SerializeField] private Color spentColor = Color.red;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private float colorChangeDuration = 0.3f;

    private int currentDisplayedGold = 0;
    private int targetGold = 0;
    private float animationTimer = 0f;
    private bool isAnimating = false;

    private Color originalColor;

    private void Start()
    {
        if (goldText != null)
        {
            originalColor = goldText.color;
        }

        // Subscribe to Currency Manager events
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged += OnGoldChanged;
            CurrencyManager.Instance.OnGoldAdded += OnGoldAdded;
            CurrencyManager.Instance.OnGoldSpent += OnGoldSpent;

            // แสดงค่าเริ่มต้น
            UpdateGoldDisplay(CurrencyManager.Instance.CurrentGold);
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged -= OnGoldChanged;
            CurrencyManager.Instance.OnGoldAdded -= OnGoldAdded;
            CurrencyManager.Instance.OnGoldSpent -= OnGoldSpent;
        }
    }

    private void Update()
    {
        if (isAnimating && enableAnimation)
        {
            animationTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(animationTimer / animationDuration);

            // Animate number
            currentDisplayedGold = Mathf.RoundToInt(Mathf.Lerp(currentDisplayedGold, targetGold, progress));
            
            if (goldText != null)
            {
                goldText.text = currentDisplayedGold.ToString("N0");

                // Scale animation
                float scale = scaleCurve.Evaluate(progress);
                goldText.transform.localScale = Vector3.one * (1f + (scale - 1f) * 0.2f);
            }

            if (progress >= 1f)
            {
                isAnimating = false;
                currentDisplayedGold = targetGold;
                if (goldText != null)
                {
                    goldText.transform.localScale = Vector3.one;
                }
            }
        }
    }

    private void OnGoldChanged(int newAmount)
    {
        UpdateGoldDisplay(newAmount);
    }

    private void OnGoldAdded(int amount)
    {
        // Flash green
        if (goldText != null && enableAnimation)
        {
            StartCoroutine(FlashColor(gainColor));
        }
    }

    private void OnGoldSpent(int amount)
    {
        // Flash red
        if (goldText != null && enableAnimation)
        {
            StartCoroutine(FlashColor(spentColor));
        }
    }

    private void UpdateGoldDisplay(int newGold)
    {
        targetGold = newGold;

        if (enableAnimation)
        {
            isAnimating = true;
            animationTimer = 0f;
        }
        else
        {
            currentDisplayedGold = targetGold;
            if (goldText != null)
            {
                goldText.text = currentDisplayedGold.ToString("N0");
            }
        }
    }

    private System.Collections.IEnumerator FlashColor(Color flashColor)
    {
        if (goldText == null) yield break;

        Color original = goldText.color;
        float timer = 0f;

        // Fade to flash color
        while (timer < colorChangeDuration / 2f)
        {
            timer += Time.deltaTime;
            float progress = timer / (colorChangeDuration / 2f);
            goldText.color = Color.Lerp(original, flashColor, progress);
            yield return null;
        }

        timer = 0f;

        // Fade back to original
        while (timer < colorChangeDuration / 2f)
        {
            timer += Time.deltaTime;
            float progress = timer / (colorChangeDuration / 2f);
            goldText.color = Color.Lerp(flashColor, original, progress);
            yield return null;
        }

        goldText.color = original;
    }
}
