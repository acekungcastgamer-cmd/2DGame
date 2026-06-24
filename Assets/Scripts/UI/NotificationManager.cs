using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// ระบบแจ้งเตือนข้อความ (Notification/Toast Message)
/// แสดงข้อความชั่วคราว เช่น "ได้รับ 10 Gold", "ซื้อไอเท็มสำเร็จ"
/// </summary>
public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject notificationPrefab;
    [SerializeField] private Transform notificationContainer;
    [SerializeField] private int maxNotifications = 5;

    [Header("Animation Settings")]
    [SerializeField] private float displayDuration = 2f;
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.3f;
    [SerializeField] private float moveSpeed = 50f;

    [Header("Notification Types")]
    [SerializeField] private Color infoColor = Color.white;
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color errorColor = Color.red;
    [SerializeField] private Color goldColor = new Color(1f, 0.84f, 0f); // สีทอง
    [SerializeField] private Color soulColor = new Color(0.55f, 1f, 0.95f);

    private Queue<GameObject> activeNotifications = new Queue<GameObject>();

    public enum NotificationType
    {
        Info,
        Success,
        Warning,
        Error,
        Gold,
        Soul
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// แสดงข้อความแจ้งเตือน
    /// </summary>
    public void ShowNotification(string message, NotificationType type = NotificationType.Info)
    {
        if (notificationPrefab == null || notificationContainer == null)
        {
            Debug.LogWarning("Notification Prefab หรือ Container ยังไม่ได้ตั้งค่า!");
            return;
        }

        // สร้าง notification
        GameObject notification = Instantiate(notificationPrefab, notificationContainer);
        
        // ตั้งค่า text
        TextMeshProUGUI textComponent = notification.GetComponentInChildren<TextMeshProUGUI>();
        if (textComponent != null)
        {
            textComponent.text = message;
            textComponent.color = GetColorForType(type);
        }

        // ตั้งค่า background color (ถ้ามี)
        Image background = notification.GetComponent<Image>();
        if (background != null)
        {
            Color bgColor = GetColorForType(type);
            bgColor.a = 0.8f;
            background.color = bgColor;
        }

        // เพิ่มเข้า queue
        activeNotifications.Enqueue(notification);

        // ลบ notification เก่าถ้าเกิน max
        while (activeNotifications.Count > maxNotifications)
        {
            GameObject oldNotification = activeNotifications.Dequeue();
            if (oldNotification != null)
            {
                Destroy(oldNotification);
            }
        }

        // เริ่ม animation
        StartCoroutine(AnimateNotification(notification));
    }

    /// <summary>
    /// แสดงข้อความเมื่อได้รับเงิน
    /// </summary>
    public void ShowGoldGained(int amount)
    {
        ShowNotification($"+{amount} Gold", NotificationType.Gold);
    }

    /// <summary>
    /// แสดงข้อความเมื่อใช้เงิน
    /// </summary>
    public void ShowGoldSpent(int amount)
    {
        ShowNotification($"-{amount} Gold", NotificationType.Warning);
    }

    /// <summary>
    /// แสดงข้อความเมื่อได้รับไอเท็ม
    /// </summary>
    public void ShowItemReceived(string itemName, int amount = 1)
    {
        string message = amount > 1 ? $"ได้รับ {itemName} x{amount}" : $"ได้รับ {itemName}";
        ShowNotification(message, NotificationType.Success);
    }

    public void ShowSoulsGained(int amount)
    {
        ShowNotification($"+{amount} Souls", NotificationType.Soul);
    }

    public void ShowSoulsSpent(int amount)
    {
        ShowNotification($"-{amount} Souls", NotificationType.Warning);
    }

    private Color GetColorForType(NotificationType type)
    {
        switch (type)
        {
            case NotificationType.Info:
                return infoColor;
            case NotificationType.Success:
                return successColor;
            case NotificationType.Warning:
                return warningColor;
            case NotificationType.Error:
                return errorColor;
            case NotificationType.Gold:
                return goldColor;
            case NotificationType.Soul:
                return soulColor;
            default:
                return infoColor;
        }
    }

    private IEnumerator AnimateNotification(GameObject notification)
    {
        CanvasGroup canvasGroup = notification.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = notification.AddComponent<CanvasGroup>();
        }

        RectTransform rectTransform = notification.GetComponent<RectTransform>();

        // Fade In
        float timer = 0f;
        canvasGroup.alpha = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeInDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;

        // Display
        yield return new WaitForSeconds(displayDuration);

        // Fade Out
        timer = 0f;
        Vector3 startPos = rectTransform.anchoredPosition;

        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeOutDuration;
            
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, progress);
            
            // เลื่อนขึ้นเล็กน้อยตอน fade out
            rectTransform.anchoredPosition = startPos + Vector3.up * (moveSpeed * progress);
            
            yield return null;
        }

        // ลบ notification
        if (activeNotifications.Contains(notification))
        {
            activeNotifications.Dequeue();
        }
        Destroy(notification);
    }
}
