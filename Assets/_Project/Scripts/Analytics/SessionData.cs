
using System;

[Serializable]
public class SessionData
{
    // Session Information
    public string sessionID;
    public string playerID;

    public string startTime;
    public string endTime;

    public int runNumber;

    // Gameplay Performance
    public bool hasWon;

    public float gameplayDuration;
    public float timeRemaining;

    public float portalCompletion;

    // Resource Metrics
    public int resourcesCollected;
    public int resourcesDeposited;

    public int dreamStonesCollected;
    public int dreamCrystalsCollected;
    public int memoryFragmentsCollected;

    // Trap Metrics
    public int trapsEncountered;
    public int trapsPrevented;

    public int timeLossTrapsEncountered;
    public int slowTrapsEncountered;

    public float totalTimeLostFromTraps;

    // Financial Metrics
    public int startingCurrency;
    public int currencyEarned;
    public int currencySpent;
    public int endingCurrency;

    // Purchase Metrics
    public int protectiveCharmPurchases;

    // Equipment Metrics
    public bool hasTorchlight;
    public bool hasBackpack;

    public int startingInventoryCapacity;

    public int startingProtectiveCharms;
    public int protectiveCharmsUsed;
    public int remainingProtectiveCharms;
}
