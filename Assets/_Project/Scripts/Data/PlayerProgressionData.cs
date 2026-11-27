
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerProgressionData
{
    [Header("Currency")]
    public int currency = 0;

    public int totalCurrencyEarned = 0;
    public int totalCurrencySpent = 0;

    [Header("Runs")]
    public int totalRuns = 0;
    public int successfulRuns = 0;
    public int failedRuns = 0;

    [Header("Currency Assistance")]
    public bool hasReceivedFinancialAssistance;
    public bool hasReceivedScholarship;

    [Header("Permanent equipment")]
    // Permanent equipment
    public List<string> ownedEquipment =
        new List<string>();

    [Header("Consumable equipment")]
    // Consumable equipment
    public int protectiveCharmCount = 0;

    [Header("Equipment Purchases")]
    // Equipment purchase statistics
    public int protectiveCharmPurchases = 0;

    [Header("Comsumable used")]
    // Equipment usage statistics
    public int protectiveCharmsUsed = 0;

    [Header("Analytics Tracking")]
    // Analytics Tracking
    public int lastRecordedCurrencySpent = 0;
    public int lastRecordedCharmPurchases = 0;
}
