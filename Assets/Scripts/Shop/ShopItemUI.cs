using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI Component สำหรับแสดงสินค้าหนึ่งชิ้นในร้านค้า
/// </summary>
public class ShopItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI stockText;
    [SerializeField] private Button buyButton;

    private Item item;
    private int price;
    private int stock;
    private bool isBuyMode;
    private ShopCurrencyType currencyType;
    private System.Action onClickCallback;

    /// <summary>
    /// ตั้งค่า ShopItem UI
    /// </summary>
    public void Setup(Item _item, int _price, int _stock, bool _isBuyMode, ShopCurrencyType _currencyType, System.Action _onClickCallback)
    {
        item = _item;
        price = _price;
        stock = _stock;
        isBuyMode = _isBuyMode;
        currencyType = _currencyType;
        onClickCallback = _onClickCallback;

        UpdateUI();

        // Setup button
        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnButtonClicked);
        }
    }

    private void UpdateUI()
    {
        // Item icon
        if (itemIcon != null && item != null && item.icon != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.enabled = true;
        }
        else if (itemIcon != null)
        {
            itemIcon.enabled = false;
        }

        // Item name
        if (itemNameText != null && item != null)
        {
            itemNameText.text = item.itemName;
        }

        // Price
        if (priceText != null)
        {
            priceText.text = $"{price:N0} Souls";
        }

        // Stock
        if (stockText != null)
        {
            if (stock < 0)
            {
                stockText.text = "∞";
            }
            else
            {
                stockText.text = $"x{stock}";
            }

            // ซ่อนถ้าอยู่ในโหมดขาย 
            stockText.gameObject.SetActive(isBuyMode);
        }

        // Button text
        if (buyButton != null)
        {
            TextMeshProUGUI buttonText = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = isBuyMode ? "Buy" : "Sell";
            }

            // Disable ถ้าสินค้าหมด
            if (isBuyMode && stock == 0)
            {
                buyButton.interactable = false;
            }
        }
    }

    private void OnButtonClicked()
    {
        onClickCallback?.Invoke();
    }
}
