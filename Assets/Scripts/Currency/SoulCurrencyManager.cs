using System;
using UnityEngine;

/// <summary>
/// ระบบจัดการสกุลเงินวิญญาณสำหรับพระปลุกเสกและร้านค้า
/// </summary>
public class SoulCurrencyManager : MonoBehaviour
{
    private static SoulCurrencyManager instance;
    private static bool isShuttingDown;

    public static SoulCurrencyManager ExistingInstance => instance;

    public static SoulCurrencyManager Instance
    {
        get
        {
            if (isShuttingDown)
            {
                return null;
            }

            if (instance == null)
            {
                instance = FindFirstObjectByType<SoulCurrencyManager>();
                if (instance == null)
                {
                    GameObject managerObject = new GameObject("SoulCurrencyManager");
                    instance = managerObject.AddComponent<SoulCurrencyManager>();
                }
            }

            return instance;
        }
    }

    [Header("Soul Settings")]
    [SerializeField] private int currentSouls = 0;
    [SerializeField] private int maxSouls = 999999;

    public event Action<int> OnSoulsChanged;
    public event Action<int> OnSoulsAdded;
    public event Action<int> OnSoulsSpent;

    public int CurrentSouls => currentSouls;

    private void Awake()
    {
        isShuttingDown = false;

        if (instance == null)
        {
            instance = this;

            if (transform.parent != null)
            {
                transform.SetParent(null, true);
            }

            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnApplicationQuit()
    {
        isShuttingDown = true;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public bool AddSouls(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        int newAmount = Mathf.Min(currentSouls + amount, maxSouls);
        int actualAdded = newAmount - currentSouls;
        if (actualAdded <= 0)
        {
            return false;
        }

        currentSouls = newAmount;
        OnSoulsAdded?.Invoke(actualAdded);
        OnSoulsChanged?.Invoke(currentSouls);
        return true;
    }

    public bool SpendSouls(int amount)
    {
        if (amount <= 0 || currentSouls < amount)
        {
            return false;
        }

        currentSouls -= amount;
        OnSoulsSpent?.Invoke(amount);
        OnSoulsChanged?.Invoke(currentSouls);
        return true;
    }

    public bool HasEnoughSouls(int amount)
    {
        return currentSouls >= amount;
    }

    public void SetSouls(int amount)
    {
        currentSouls = Mathf.Clamp(amount, 0, maxSouls);
        OnSoulsChanged?.Invoke(currentSouls);
    }
}