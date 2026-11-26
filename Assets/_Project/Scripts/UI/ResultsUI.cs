
using UnityEngine;
using TMPro;

public class ResultsUI : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private RewardManager rewardManager;
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private PortalManager portalManager;

    [Header("Result Texts")]
    [SerializeField] private TMP_Text timeRemainingText;
    [SerializeField] private TMP_Text portalProgressText;
    [SerializeField] private TMP_Text completionRewardText;
    [SerializeField] private TMP_Text timeBonusText;
    [SerializeField] private TMP_Text totalRewardText;
    [SerializeField] private TMP_Text currentBalanceText;

    private void OnEnable()
    {
        if (rewardManager == null)
            return;

        rewardManager.OnRewardsCalculated += UpdateResults;

        if (rewardManager.HasProcessedReward)
        {
            UpdateResults();
        }
    }

    private void OnDisable()
    {
        if (rewardManager != null)
        {
            rewardManager.OnRewardsCalculated -= UpdateResults;
        }
    }

    private void UpdateResults()
    {
        timeRemainingText.text =
            $"Time Remaining: {Mathf.CeilToInt(timerManager.RemainingTime)}s";

        portalProgressText.text =
            $"Portal Progress: {portalManager.GetCompletionPercentage():P0}";

        completionRewardText.text =
            $"Completion Reward: +{rewardManager.CompletionReward} Coins";

        timeBonusText.text =
            $"Time Bonus: +{rewardManager.TimeBonus} Coins";

        totalRewardText.text =
            $"Total Reward: {rewardManager.TotalReward} Coins";

        currentBalanceText.text =
            $"Current Balance: {CurrencyManager.Instance.Balance} Coins";
    }
}
