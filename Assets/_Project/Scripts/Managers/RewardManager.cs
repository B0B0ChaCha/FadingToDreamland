
using System;
using UnityEngine;

public class RewardManager : MonoBehaviour
{
    [Header("Reward Settings")]
    [SerializeField, Min(0)]
    private int completionReward = 10;

    [SerializeField, Min(0)]
    private int timeBonusReward = 3;

    [SerializeField, Min(0f)]
    private float timeBonusThreshold = 15f;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [SerializeField] private TimerManager timerManager;

    public int CompletionReward
    {
        get;
        private set;
    }

    public int TimeBonus
    {
        get;
        private set;
    }

    public int TotalReward =>
        CompletionReward + TimeBonus;

    public bool HasWon
    {
        get;
        private set;
    }

    public bool HasProcessedReward
    {
        get;
        private set;
    }

    public event Action OnRewardsCalculated;

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameEnded += CalculateRewards;
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameEnded -= CalculateRewards;
        }
    }

    private void CalculateRewards(bool hasWon)
    {
        if (HasProcessedReward)
            return;

        if (ProgressionManager.Instance == null ||
            CurrencyManager.Instance == null ||
            timerManager == null)
        {
            Debug.LogError(
                "RewardManager: Missing required managers."
            );

            return;
        }

        HasProcessedReward = true;

        HasWon = hasWon;

        CompletionReward = 0;
        TimeBonus = 0;

        if (hasWon)
        {
            CompletionReward = completionReward;

            if (timerManager.RemainingTime >=
                timeBonusThreshold)
            {
                TimeBonus = timeBonusReward;
            }

            CurrencyManager.Instance.AddCurrency(
                TotalReward
            );
        }

        ProgressionManager.Instance.RecordRun(hasWon);

        Debug.Log(
            $"Game completed. Reward: {TotalReward} coins."
        );

        OnRewardsCalculated?.Invoke();
    }
}
