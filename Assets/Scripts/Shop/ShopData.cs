using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ข้อมูลสินค้าในร้าน (ScriptableObject)
/// </summary>
[System.Serializable]
public class ShopItem
{
    public Item item;
    public int price;
    public ShopCurrencyType currencyType = ShopCurrencyType.Gold;
    [Tooltip("จำนวนสินค้าในสต็อก (-1 = ไม่จำกัด)")]
    public int stock = -1;
    [Tooltip("สินค้าปลดล็อคแล้วหรือยัง")]
    public bool isUnlocked = true;
}

public enum ShopCurrencyType
{
    Gold,
    Souls
}

/// <summary>
/// ข้อมูลร้านค้า (ScriptableObject)
/// </summary>
[CreateAssetMenu(fileName = "New Shop", menuName = "Game Systems/Shop")]
public class ShopData : ScriptableObject
{
    [Header("Shop Info")]
    public string shopName = "ร้านค้า";
    [TextArea(2, 4)]
    public string shopDescription = "ซื้อขายไอเท็มต่างๆ";

    [Header("Shop Items")]
    public List<ShopItem> items = new List<ShopItem>();

    [Header("Shop Settings")]
    [Tooltip("ค่าธรรมเนียมการซื้อ (% ของราคา)")]
    [Range(0f, 100f)]
    public float buyTaxRate = 0f;

    [Tooltip("ราคาขายคืน (% ของราคาซื้อ)")]
    [Range(0f, 100f)]
    public float sellPriceRate = 50f;

    /// <summary>
    /// คำนวณราคาซื้อจริง (รวมภาษี)
    /// </summary>
    public int GetFinalBuyPrice(int basePrice)
    {
        return Mathf.RoundToInt(basePrice * (1f + buyTaxRate / 100f));
    }

    /// <summary>
    /// คำนวณราคาขายคืน
    /// </summary>
    public int GetSellPrice(int basePrice)
    {
        return Mathf.RoundToInt(basePrice * (sellPriceRate / 100f));
    }
}
