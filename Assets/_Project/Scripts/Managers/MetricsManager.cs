
using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class MetricsManager : MonoBehaviour
{
    public static MetricsManager Instance
    {
        get;
        private set;
    }

    private const string PLAYER_ID_KEY =
        "FadingToDreamland_PlayerID";

    [Header("Manager References")]
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private PortalManager portalManager;
    [SerializeField] private RewardManager rewardManager;
    [SerializeField] private InventoryManager inventoryManager;

    [Header("Debug Settings")]
    [SerializeField] private bool printSessionJSON = true;

    [SerializeField] private string filePathToSaveJSON = @"D:\GithubRepo\SecondarySchoolFinance\Logs";

    public SessionData CurrentSession
    {
        get;
        private set;
    }

    public bool IsTracking
    {
        get;
        private set;
    }

    public event Action<SessionData> OnSessionCompleted;

    private float sessionStartTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        if (rewardManager != null)
        {
            rewardManager.OnRewardsCalculated
                += FinalizeSession;
        }
    }

    private void Start()
    {
        BeginSession();
    }

    private void OnDisable()
    {
        if (rewardManager != null)
        {
            rewardManager.OnRewardsCalculated
                -= FinalizeSession;
        }
    }

    private string GetPlayerID()
    {
        if (!PlayerPrefs.HasKey(PLAYER_ID_KEY))
        {
            string newPlayerID =
                Guid.NewGuid().ToString();

            PlayerPrefs.SetString(
                PLAYER_ID_KEY,
                newPlayerID
            );

            PlayerPrefs.Save();
        }

        return PlayerPrefs.GetString(PLAYER_ID_KEY);
    }

    private void BeginSession()
    {
        if (ProgressionManager.Instance == null ||
            timerManager == null ||
            portalManager == null ||
            rewardManager == null ||
            inventoryManager == null)
        {
            Debug.LogError(
                "[Metrics] Missing required references."
            );

            return;
        }

        PlayerProgressionData data =
            ProgressionManager.Instance.Data;

        CurrentSession = new SessionData();

        CurrentSession.sessionID =
            Guid.NewGuid().ToString();

        CurrentSession.playerID = GetPlayerID();

        CurrentSession.startTime =
            DateTime.UtcNow.ToString("o");

        CurrentSession.runNumber =
            data.totalRuns + 1;

        CurrentSession.startingCurrency =
            data.currency;

        CurrentSession.hasTorchlight =
            ProgressionManager.Instance
                .OwnsEquipment("torchlight");

        CurrentSession.hasBackpack =
            ProgressionManager.Instance
                .OwnsEquipment("backpack");

        CurrentSession.startingInventoryCapacity =
            inventoryManager.Capacity;

        CurrentSession.startingProtectiveCharms =
            data.protectiveCharmCount;

        sessionStartTime = Time.realtimeSinceStartup;

        IsTracking = true;

        Debug.Log(
            "[Metrics] Session started: " +
            CurrentSession.sessionID
        );
    }

    public void RecordResourceCollected(
        ResourceType resourceType)
    {
        if (!IsTracking)
            return;

        CurrentSession.resourcesCollected++;

        switch (resourceType)
        {
            case ResourceType.DreamStone:
                CurrentSession.dreamStonesCollected++;
                break;

            case ResourceType.DreamCrystal:
                CurrentSession.dreamCrystalsCollected++;
                break;

            case ResourceType.MemoryFragment:
                CurrentSession.memoryFragmentsCollected++;
                break;
        }
    }

    public void RecordResourceDeposited()
    {
        if (!IsTracking)
            return;

        CurrentSession.resourcesDeposited++;
    }

    public void RecordTimeLossTrap(
        bool wasPrevented,
        float timeLost)
    {
        if (!IsTracking)
            return;

        CurrentSession.trapsEncountered++;
        CurrentSession.timeLossTrapsEncountered++;

        if (wasPrevented)
        {
            CurrentSession.trapsPrevented++;
        }
        else
        {
            CurrentSession.totalTimeLostFromTraps
                += timeLost;
        }
    }

    public void RecordSlowTrap(bool wasPrevented)
    {
        if (!IsTracking)
            return;

        CurrentSession.trapsEncountered++;
        CurrentSession.slowTrapsEncountered++;

        if (wasPrevented)
        {
            CurrentSession.trapsPrevented++;
        }
    }

    private void FinalizeSession()
    {
        if (!IsTracking || CurrentSession == null)
            return;

        IsTracking = false;

        PlayerProgressionData data =
            ProgressionManager.Instance.Data;

        CurrentSession.endTime =
            DateTime.UtcNow.ToString("o");

        CurrentSession.hasWon =
            rewardManager.HasWon;

        CurrentSession.gameplayDuration = Mathf.Max(
            0f,
            timerManager.TotalTime
            - timerManager.RemainingTime
            - CurrentSession.totalTimeLostFromTraps
        );

        CurrentSession.timeRemaining =
            timerManager.RemainingTime;

        CurrentSession.portalCompletion =
            portalManager.GetCompletionPercentage() * 100f;

        CurrentSession.currencyEarned =
            rewardManager.TotalReward;

        CurrentSession.endingCurrency =
            data.currency;

        CurrentSession.currencySpent =
            Mathf.Max(
                0,
                data.totalCurrencySpent -
                data.lastRecordedCurrencySpent
            );

        CurrentSession.protectiveCharmPurchases =
            Mathf.Max(
                0,
                data.protectiveCharmPurchases -
                data.lastRecordedCharmPurchases
            );

        CurrentSession.remainingProtectiveCharms =
            data.protectiveCharmCount;

        CurrentSession.protectiveCharmsUsed =
            Mathf.Max(
                0,
                CurrentSession.startingProtectiveCharms -
                CurrentSession.remainingProtectiveCharms
            );

        // Update purchase tracking baselines.
        data.lastRecordedCurrencySpent =
            data.totalCurrencySpent;

        data.lastRecordedCharmPurchases =
            data.protectiveCharmPurchases;

        ProgressionManager.Instance.SaveProgression();

        if (printSessionJSON)
        {
            string json =
                JsonUtility.ToJson(CurrentSession, true);

            Debug.Log("[Metrics] Session completed:\n" + json);
        }

        // Save the original local JSON backup.
        SaveSessionLocally();
        // Queue and upload session to the REST API.
        APIManager.Instance?.UploadSession(CurrentSession);
        // Notify other systems that the session is complete.
        OnSessionCompleted?.Invoke(CurrentSession);
    }

    private void SaveSessionLocally()
    {
        try
        {
            string folderPath = filePathToSaveJSON;

            Directory.CreateDirectory(folderPath);

            string fileName =
                $"Session_{CurrentSession.sessionID}.json";

            string filePath = Path.Combine(
                folderPath,
                fileName
            );

            string json = JsonUtility.ToJson(
                CurrentSession,
                true
            );

            File.WriteAllText(filePath, json);

            Debug.Log("[Metrics] Session saved to: " + filePath);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[Metrics] Failed to save session: " +
                exception.Message
            );
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
