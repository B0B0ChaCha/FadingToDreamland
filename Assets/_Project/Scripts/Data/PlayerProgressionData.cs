
using System;
using System.Collections.Generic;

[Serializable]
public class PlayerProgressionData
{
    public int currency = 0;

    public int totalCurrencyEarned = 0;
    public int totalCurrencySpent = 0;

    public int totalRuns = 0;
    public int successfulRuns = 0;
    public int failedRuns = 0;

    public bool hasReceivedFinancialAssistance;

    public bool hasReceivedScholarship;

    public List<string> ownedEquipment =
        new List<string>();
}
