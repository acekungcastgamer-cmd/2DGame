using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// แสดง HP Bar และ Stamina Bar ผ่าน Unity UI (Slider)
/// ติดบน GameObject ใน Canvas เดียวกับ CurrencyUI / GoldText
///
/// วิธีตั้งค่าใน Inspector:
///   - HPSlider       → Slider ของ HP
///   - StaminaSlider  → Slider ของ Stamina
///   - HPText         → (ทางเลือก) TextMeshPro แสดง "100 / 100"
///   - StaminaText    → (ทางเลือก) TextMeshPro แสดง "100 / 100"
/// </summary>
public class PlayerHUD : MonoBehaviour
{
    [Header("HP Bar")]
    public Slider hpSlider;
    public Image hpFillImage;
    public TextMeshProUGUI hpText;

    [Header("Stamina Bar")]
    public Slider staminaSlider;
    public Image staminaFillImage;
    public TextMeshProUGUI staminaText;

    [Header("HP Color Thresholds")]
    public Color hpColorHigh   = Color.green;
    public Color hpColorMid    = Color.yellow;
    public Color hpColorLow    = Color.red;

    [Header("Stamina Color Thresholds")]
    public Color staminaColorHigh = Color.cyan;
    public Color staminaColorMid  = Color.yellow;
    public Color staminaColorLow  = Color.red;

    // ── Runtime refs ──────────────────────────────────
    private PlayerHealth playerHealth;
    private Player player;

    // ──────────────────────────────────────────────────
    void Start()
    {
        FindPlayer();
        RefreshAll();
    }

    void LateUpdate()
    {
        // หา Player ใหม่ถ้ายังไม่เจอ (เช่น Scene โหลดใหม่)
        if (playerHealth == null || player == null)
        {
            FindPlayer();
            if (playerHealth == null) return;
        }

        RefreshAll();
    }

    // ── Helpers ───────────────────────────────────────

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) return;

        playerHealth = playerObj.GetComponent<PlayerHealth>();
        player       = playerObj.GetComponent<Player>();
    }

    void RefreshAll()
    {
        UpdateHP();
        UpdateStamina();
    }

    void UpdateHP()
    {
        if (playerHealth == null) return;

        int current = playerHealth.GetCurrentHealth();
        int max     = playerHealth.maxHealth;
        float pct   = max > 0 ? (float)current / max : 0f;

        if (hpSlider != null)
        {
            hpSlider.minValue = 0f;
            hpSlider.maxValue = 1f;
            hpSlider.value    = pct;
        }

        if (hpFillImage != null)
            hpFillImage.fillAmount = pct;

        if (hpText != null)
            hpText.text = $"{current} / {max}";

        // เปลี่ยนสีตาม %
        Color col = pct > 0.5f ? hpColorHigh : (pct > 0.25f ? hpColorMid : hpColorLow);
        ApplyColor(hpSlider, hpFillImage, col);
    }

    void UpdateStamina()
    {
        if (player == null) return;

        float current = player.currentStamina;
        float max     = player.maxStamina;
        float pct     = max > 0 ? current / max : 0f;

        if (staminaSlider != null)
        {
            staminaSlider.minValue = 0f;
            staminaSlider.maxValue = 1f;
            staminaSlider.value    = pct;
        }

        if (staminaFillImage != null)
            staminaFillImage.fillAmount = pct;

        if (staminaText != null)
            staminaText.text = $"{current:F0} / {max:F0}";

        // เปลี่ยนสีตาม %
        Color col = pct > 0.5f ? staminaColorHigh : (pct > 0.25f ? staminaColorMid : staminaColorLow);
        ApplyColor(staminaSlider, staminaFillImage, col);
    }

    void ApplyColor(Slider slider, Image fillImage, Color col)
    {
        // กรณีใช้ Image Fill โดยตรง
        if (fillImage != null)
        {
            fillImage.color = col;
            return;
        }

        // กรณีใช้ Slider — เปลี่ยนสีที่ fillRect Image
        if (slider != null && slider.fillRect != null)
        {
            Image img = slider.fillRect.GetComponent<Image>();
            if (img != null) img.color = col;
        }
    }
}
