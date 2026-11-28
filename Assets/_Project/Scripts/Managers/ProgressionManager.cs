
using System;
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance
    {
        get;
        private set;
    }

    private const string SAVE_KEY =
        "FadingToDreamland_Progression";

    public PlayerProgressionData Data
    {
        get;
        private set;
    }

    public event Action OnProgressionChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadProgression();
    }

    public void SaveProgression()
    {
        string json = JsonUtility.ToJson(Data);

        PlayerPrefs.SetString(SAVE_KEY, json);

        PlayerPrefs.Save();

        OnProgressionChanged?.Invoke();
    }

    public void LoadProgression()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string json =
                PlayerPrefs.GetString(SAVE_KEY);

            try
            {
                Data = JsonUtility.FromJson
                    <PlayerProgressionData>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    "Unable to load progression: " +
                    exception.Message
                );
            }
        }

        if (Data == null)
        {
            Data = new PlayerProgressionData();
            Data.ownedEquipment ??= new System.Collections.Generic.List<string>();
        }

        if (!Data.hasReceivedFinancialAssistance)
        {
            GrantStartingAssistance();
        }

        Debug.Log("Player progression loaded.");
    }

    private void GrantStartingAssistance()
    {
        if (Data.hasReceivedFinancialAssistance)
            return;

        Data.currency += 5;

        Data.hasReceivedFinancialAssistance = true;

        SaveProgression();

        Debug.Log(
            "Financial Assistance received: 5 Dream Coins"
        );
    }

    public void RecordRun(bool hasWon)
    {
        Data.totalRuns++;

        if (hasWon)
        {
            Data.successfulRuns++;
        }
        else
        {
            Data.failedRuns++;
        }

        SaveProgression();
    }

    public bool OwnsEquipment(string equipmentID)
    {
        return Data.ownedEquipment.Contains(equipmentID);
    }

    public bool UnlockEquipment(string equipmentID)
    {
        if (string.IsNullOrWhiteSpace(equipmentID))
            return false;

        if (OwnsEquipment(equipmentID))
            return false;

        Data.ownedEquipment.Add(equipmentID);

        SaveProgression();

        return true;
    }

    [ContextMenu("Reset Player Progression")]
    public void ResetProgression()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);

        Data = new PlayerProgressionData();

        GrantStartingAssistance();

        Debug.Log("Player progression reset.");
    }

    // Comsumables
    public int GetProtectiveCharmCount()
    {
        return Data.protectiveCharmCount;
    }

    public bool HasProtectiveCharm()
    {
        return Data.protectiveCharmCount > 0;
    }

    public void AddProtectiveCharms(int amount)
    {
        if (amount <= 0)
            return;

        Data.protectiveCharmCount += amount;

        SaveProgression();
    }

    public bool TryConsumeProtectiveCharm()
    {
        if (!HasProtectiveCharm())
            return false;

        Data.protectiveCharmCount--;

        Data.protectiveCharmsUsed++;

        SaveProgression();

        Debug.Log(
            "Protective Charm consumed. Remaining: " +
            Data.protectiveCharmCount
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
