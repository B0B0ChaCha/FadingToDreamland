
using System;
using UnityEngine;

[RequireComponent(typeof(ProgressionManager))]
public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance
    {
        get;
        private set;
    }

    private ProgressionManager progressionManager;

    public int Balance =>
        progressionManager.Data.currency;

    public int TotalEarned =>
        progressionManager.Data.totalCurrencyEarned;

    public int TotalSpent =>
        progressionManager.Data.totalCurrencySpent;

    public event Action<int> OnCurrencyChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            return;
        }

        Instance = this;

        progressionManager =
            GetComponent<ProgressionManager>();
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && Balance >= amount;
    }

    public void AddCurrency(int amount)
    {
        if (amount <= 0)
            return;

        progressionManager.Data.currency += amount;

        progressionManager.Data.totalCurrencyEarned
            += amount;

        progressionManager.SaveProgression();

        OnCurrencyChanged?.Invoke(Balance);

        Debug.Log(
            $"Earned {amount} Dream Coins. " +
            $"Balance: {Balance}"
        );
    }

    public bool SpendCurrency(int amount)
    {
        if (!CanAfford(amount))
        {
            Debug.Log("Insufficient Dream Coins.");
            return false;
        }

        progressionManager.Data.currency -= amount;

        progressionManager.Data.totalCurrencySpent
            += amount;

        progressionManager.SaveProgression();

        OnCurrencyChanged?.Invoke(Balance);

        Debug.Log(
            $"Spent {amount} Dream Coins. " +
            $"Balance: {Balance}"
        );

        return true;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
