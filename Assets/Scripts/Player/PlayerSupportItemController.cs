using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// จัดการเอฟเฟกต์ไอเท็มช่วยเหลือ, ไอเท็มติดตัว, วิญญาณ และกระเป๋ามิติ
/// </summary>
[DisallowMultipleComponent]
public class PlayerSupportItemController : MonoBehaviour
{
    private Player player;
    private PlayerHealth playerHealth;
    private Inventory inventory;
    private readonly HashSet<PassiveSupportType> passiveItems = new HashSet<PassiveSupportType>();
    private readonly List<ItemSlot> dimensionalPouchItems = new List<ItemSlot>();

    private int activeAttackBonus;
    private float activeStaminaRegenMultiplier = 1f;
    private int damageBlockCharges;
    private Coroutine attackBoostCoroutine;
    private Coroutine staminaBoostCoroutine;

    private GameObject pouchCanvas;
    private GameObject pouchPanel;
    private Text pouchContentText;
    private bool isPouchOpen;

    private void Awake()
    {
        player = GetComponent<Player>();
        playerHealth = GetComponent<PlayerHealth>();
        inventory = GetComponent<Inventory>();
        ApplyCombatModifiers();
    }

    private void Update()
    {
        if (isPouchOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            SetPouchOpen(false);
        }
    }

    public void RegisterPassiveItem(SupportItem item)
    {
        if (item == null)
        {
            return;
        }

        PassiveSupportType passiveType = item.PassiveType;
        if (passiveType == PassiveSupportType.None)
        {
            return;
        }

        passiveItems.Add(passiveType);
    }

    public void UnregisterPassiveItem(SupportItem item)
    {
        if (item == null || inventory == null)
        {
            return;
        }

        PassiveSupportType passiveType = item.PassiveType;
        if (passiveType == PassiveSupportType.None)
        {
            return;
        }

        bool stillOwned = false;
        List<ItemSlot> items = inventory.GetItems();
        for (int i = 0; i < items.Count; i++)
        {
            SupportItem supportItem = items[i].item as SupportItem;
            if (supportItem != null && supportItem.PassiveType == passiveType)
            {
                stillOwned = true;
                break;
            }
        }

        if (!stillOwned)
        {
            passiveItems.Remove(passiveType);
        }

        if (passiveType == PassiveSupportType.DimensionalPouch && !HasPassiveItem(PassiveSupportType.DimensionalPouch))
        {
            SetPouchOpen(false);
        }
    }

    public bool HasPassiveItem(PassiveSupportType passiveType)
    {
        return passiveItems.Contains(passiveType);
    }

    public void RestoreHealth(int amount, string sourceName)
    {
        if (playerHealth == null || amount <= 0)
        {
            return;
        }

        playerHealth.Heal(amount);
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification($"{sourceName} ฟื้นฟู HP +{amount}", NotificationManager.NotificationType.Success);
        }
    }

    public void ApplyAttackBoost(int bonus, float duration, string sourceName)
    {
        activeAttackBonus = Mathf.Max(0, bonus);

        if (attackBoostCoroutine != null)
        {
            StopCoroutine(attackBoostCoroutine);
        }

        ApplyCombatModifiers();
        attackBoostCoroutine = StartCoroutine(ResetAttackBoostAfterDelay(duration));

        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification($"{sourceName} เพิ่มพลังโจมตี +{bonus}", NotificationManager.NotificationType.Success);
        }
    }

    public void ApplyStaminaRegenBoost(float multiplier, float duration, string sourceName)
    {
        activeStaminaRegenMultiplier = Mathf.Max(1f, multiplier);

        if (staminaBoostCoroutine != null)
        {
            StopCoroutine(staminaBoostCoroutine);
        }

        ApplyCombatModifiers();
        staminaBoostCoroutine = StartCoroutine(ResetStaminaBoostAfterDelay(duration));

        if (NotificationManager.Instance != null)
        {
            int percent = Mathf.RoundToInt((activeStaminaRegenMultiplier - 1f) * 100f);
            NotificationManager.Instance.ShowNotification($"{sourceName} เพิ่มการฟื้นฟูพลังงาน {percent}%", NotificationManager.NotificationType.Success);
        }
    }

    public void AddDamageBlockCharges(int charges, string sourceName)
    {
        if (charges <= 0)
        {
            return;
        }

        damageBlockCharges += charges;
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification($"{sourceName} ป้องกันดาเมจได้ {charges} ครั้ง", NotificationManager.NotificationType.Success);
        }
    }

    public bool TryConsumeDamageBlock()
    {
        if (damageBlockCharges <= 0)
        {
            return false;
        }

        damageBlockCharges--;
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification("ป้องกันดาเมจสำเร็จ", NotificationManager.NotificationType.Info);
        }

        return true;
    }

    public bool TryAwardSoulsFromEnemy(Enemy enemy)
    {
        if (enemy == null || !HasPassiveItem(PassiveSupportType.BlessedAmulet))
        {
            return false;
        }

        int reward = Mathf.Max(0, enemy.soulReward);
        if (reward <= 0)
        {
            return false;
        }

        SoulCurrencyManager.Instance.AddSouls(reward);
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSoulsGained(reward);
        }

        return true;
    }

    public bool ToggleWorldMapFromItem()
    {
        if (!HasPassiveItem(PassiveSupportType.WorldMap))
        {
            return false;
        }

        WorldMapUI worldMap = FindFirstObjectByType<WorldMapUI>();
        if (worldMap != null)
        {
            worldMap.ToggleMap();
            return true;
        }

        SimpleWorldMapUI simpleWorldMap = FindFirstObjectByType<SimpleWorldMapUI>();
        if (simpleWorldMap != null)
        {
            simpleWorldMap.ToggleMap();
            return true;
        }

        Debug.LogWarning("PlayerSupportItemController: No map UI found in scene.");
        return false;
    }

    public bool ToggleDimensionalPouch()
    {
        if (!HasPassiveItem(PassiveSupportType.DimensionalPouch))
        {
            return false;
        }

        EnsurePouchUI();
        RefreshPouchUI();
        SetPouchOpen(!isPouchOpen);
        return true;
    }

    public bool CanStoreItemInPouch(Item item)
    {
        if (item == null || !HasPassiveItem(PassiveSupportType.DimensionalPouch) || !item.storeInDimensionalPouchWhenAvailable)
        {
            return false;
        }

        SupportItem supportItem = item as SupportItem;
        return supportItem == null || supportItem.effectType != SupportItemEffectType.DimensionalPouch;
    }

    public bool TryStoreItemInPouch(Item item, int amount)
    {
        if (!CanStoreItemInPouch(item) || amount <= 0)
        {
            return false;
        }

        AddItemToPouch(item, amount);
        return true;
    }

    public void AddItemToPouch(Item item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return;
        }

        if (item.isStackable)
        {
            ItemSlot existingSlot = dimensionalPouchItems.Find(slot => slot.item == item);
            if (existingSlot != null)
            {
                existingSlot.amount += amount;
                RefreshPouchUI();
                return;
            }
        }

        dimensionalPouchItems.Add(new ItemSlot(item, amount));
        RefreshPouchUI();
    }

    public List<ItemSlot> GetDimensionalPouchItems()
    {
        return dimensionalPouchItems;
    }

    public int GetDamageBlockCharges()
    {
        return damageBlockCharges;
    }

    public void SetSavedDamageBlockCharges(int charges)
    {
        damageBlockCharges = Mathf.Max(0, charges);
    }

    private void ApplyCombatModifiers()
    {
        if (player == null)
        {
            player = GetComponent<Player>();
        }

        if (player == null)
        {
            return;
        }

        player.SetSupportAttackBonus(activeAttackBonus);
        player.SetSupportStaminaRegenMultiplier(activeStaminaRegenMultiplier);
    }

    private IEnumerator ResetAttackBoostAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        activeAttackBonus = 0;
        ApplyCombatModifiers();
        attackBoostCoroutine = null;
    }

    private IEnumerator ResetStaminaBoostAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        activeStaminaRegenMultiplier = 1f;
        ApplyCombatModifiers();
        staminaBoostCoroutine = null;
    }

    private void EnsurePouchUI()
    {
        if (pouchPanel != null)
        {
            return;
        }

        if (UnityEngine.EventSystems.EventSystem.current == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        pouchCanvas = GameObject.Find("DimensionalPouchCanvas");
        if (pouchCanvas == null)
        {
            pouchCanvas = new GameObject("DimensionalPouchCanvas");
            Canvas canvas = pouchCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 250;

            CanvasScaler scaler = pouchCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            pouchCanvas.AddComponent<GraphicRaycaster>();
        }

        pouchPanel = new GameObject("DimensionalPouchPanel");
        pouchPanel.transform.SetParent(pouchCanvas.transform, false);
        Image overlay = pouchPanel.AddComponent<Image>();
        overlay.color = new Color(0f, 0f, 0f, 0.55f);

        RectTransform overlayRect = pouchPanel.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        GameObject frame = new GameObject("Frame");
        frame.transform.SetParent(pouchPanel.transform, false);
        Image frameImage = frame.AddComponent<Image>();
        frameImage.color = new Color(0.12f, 0.18f, 0.14f, 0.96f);

        RectTransform frameRect = frame.GetComponent<RectTransform>();
        frameRect.anchorMin = new Vector2(0.5f, 0.5f);
        frameRect.anchorMax = new Vector2(0.5f, 0.5f);
        frameRect.pivot = new Vector2(0.5f, 0.5f);
        frameRect.sizeDelta = new Vector2(760f, 520f);

        CreateText(frame.transform, "Title", "ยันต์กระเป๋ามิติ", 34, TextAnchor.MiddleCenter, new Vector2(0f, 190f), new Vector2(520f, 50f));
        CreateText(frame.transform, "Hint", "กด Esc เพื่อปิด", 20, TextAnchor.MiddleCenter, new Vector2(0f, -210f), new Vector2(420f, 40f));
        pouchContentText = CreateText(frame.transform, "Content", string.Empty, 24, TextAnchor.UpperLeft, new Vector2(0f, -10f), new Vector2(620f, 300f));
        pouchContentText.horizontalOverflow = HorizontalWrapMode.Wrap;
        pouchContentText.verticalOverflow = VerticalWrapMode.Overflow;

        GameObject closeButton = new GameObject("CloseButton");
        closeButton.transform.SetParent(frame.transform, false);
        Image closeImage = closeButton.AddComponent<Image>();
        closeImage.color = new Color(0.68f, 0.20f, 0.20f, 1f);
        Button close = closeButton.AddComponent<Button>();
        close.onClick.AddListener(() => SetPouchOpen(false));

        RectTransform closeRect = closeButton.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(1f, 1f);
        closeRect.anchorMax = new Vector2(1f, 1f);
        closeRect.pivot = new Vector2(1f, 1f);
        closeRect.anchoredPosition = new Vector2(-20f, -20f);
        closeRect.sizeDelta = new Vector2(44f, 44f);

        Text closeText = CreateText(closeButton.transform, "CloseText", "X", 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(44f, 44f));
        RectTransform closeTextRect = closeText.rectTransform;
        closeTextRect.anchorMin = Vector2.zero;
        closeTextRect.anchorMax = Vector2.one;
        closeTextRect.offsetMin = Vector2.zero;
        closeTextRect.offsetMax = Vector2.zero;

        pouchPanel.SetActive(false);
    }

    private Text CreateText(Transform parent, string objectName, string content, int fontSize, TextAnchor anchor, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = anchor;
        text.color = Color.white;

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
        return text;
    }

    private void RefreshPouchUI()
    {
        if (pouchContentText == null)
        {
            return;
        }

        if (dimensionalPouchItems.Count == 0)
        {
            pouchContentText.text = "ยังไม่มีไอเท็มอยู่ในยันต์";
            return;
        }

        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        for (int i = 0; i < dimensionalPouchItems.Count; i++)
        {
            ItemSlot slot = dimensionalPouchItems[i];
            if (slot == null || slot.item == null)
            {
                continue;
            }

            builder.Append(i + 1);
            builder.Append(". ");
            builder.Append(slot.item.itemName);
            builder.Append(" x");
            builder.Append(slot.amount);
            if (i < dimensionalPouchItems.Count - 1)
            {
                builder.Append('\n');
            }
        }

        pouchContentText.text = builder.ToString();
    }

    private void SetPouchOpen(bool open)
    {
        isPouchOpen = open;

        if (pouchPanel != null)
        {
            pouchPanel.SetActive(open);
        }

        if (open)
        {
            CursorVisibilityManager.RequestShowCursor();
        }
        else
        {
            CursorVisibilityManager.ReleaseShowCursor();
        }
    }
}