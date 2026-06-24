using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI สำหรับแสดงไอเท็มแต่ละช่องในกระเป๋า
/// </summary>
public class InventorySlotUI : MonoBehaviour
{
    [Header("UI Components")]
    public Image itemIcon;
    public TextMeshProUGUI amountText;
    public Button useButton;
    
    private Item currentItem;
    private Inventory inventory;
    
    void Start()
    {
        if (useButton != null)
        {
            useButton.onClick.AddListener(OnUseButtonClicked);
        }
    }
    
    /// <summary>
    /// ตั้งค่า Inventory reference
    /// </summary>
    public void SetInventory(Inventory inv)
    {
        inventory = inv;
    }
    
    /// <summary>
    /// ตั้งค่าไอเท็มที่จะแสดงในช่องนี้
    /// </summary>
    public void SetItem(Item item, int amount)
    {
        currentItem = item;
        
        // แสดงไอคอน
        if (itemIcon != null)
        {
            itemIcon.enabled = true;
            itemIcon.sprite = item.icon;
        }
        
        // แสดงจำนวน
        if (amountText != null)
        {
            amountText.enabled = true;
            amountText.text = amount > 1 ? amount.ToString() : "";
        }
        
        // แสดงปุ่ม Use
        if (useButton != null)
        {
            useButton.gameObject.SetActive(true);
            useButton.interactable = true;
        }
    }
    
    /// <summary>
    /// ล้างข้อมูลช่อง (ช่องว่าง)
    /// </summary>
    public void Clear()
    {
        currentItem = null;
        
        if (itemIcon != null)
        {
            itemIcon.enabled = false;
            itemIcon.sprite = null;
        }
        
        if (amountText != null)
        {
            amountText.enabled = true;
            amountText.text = "";
        }
        
        if (useButton != null)
        {
            useButton.gameObject.SetActive(true);
            useButton.interactable = false;
        }
    }
    
    /// <summary>
    /// เมื่อกดปุ่ม Use
    /// </summary>
    void OnUseButtonClicked()
    {
        if (currentItem != null && inventory != null)
        {
            inventory.UseItem(currentItem);
            Debug.Log($"✅ ใช้ {currentItem.itemName}");
        }
    }
}
