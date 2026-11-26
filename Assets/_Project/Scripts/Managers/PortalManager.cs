
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PortalRequirement
{
    public ResourceType resourceType;

    [Min(1)]
    public int requiredAmount = 1;
}

public class PortalManager : MonoBehaviour
{
    [Header("Portal Requirements")]
    [SerializeField]
    private List<PortalRequirement> requirements =
        new List<PortalRequirement>();

    [Header("Portal Visuals")]
    [SerializeField] private GameObject inactivePortal;
    [SerializeField] private GameObject activePortal;

    private readonly Dictionary<ResourceType, int>
        depositedResources =
        new Dictionary<ResourceType, int>();

    public IReadOnlyList<PortalRequirement> Requirements
        => requirements;

    public bool IsPortalComplete { get; private set; }

    public event Action OnPortalProgressChanged;
    public event Action OnPortalCompleted;

    private void Awake()
    {
        foreach (PortalRequirement requirement in requirements)
        {
            depositedResources[requirement.resourceType] = 0;
        }

        UpdatePortalVisuals();
    }

    public int GetDepositedAmount(ResourceType resourceType)
    {
        if (depositedResources.TryGetValue(
            resourceType, out int amount))
        {
            return amount;
        }

        return 0;
    }

    public int GetRequiredAmount(ResourceType resourceType)
    {
        int amount = 0;

        foreach (PortalRequirement requirement in requirements)
        {
            if (requirement.resourceType == resourceType)
            {
                amount += requirement.requiredAmount;
            }
        }

        return amount;
    }

    public int GetRemainingAmount(ResourceType resourceType)
    {
        return Mathf.Max(
            0,
            GetRequiredAmount(resourceType) -
            GetDepositedAmount(resourceType)
        );
    }

    public bool CanAcceptResource(ResourceType resourceType)
    {
        return !IsPortalComplete &&
               GetRemainingAmount(resourceType) > 0;
    }

    public bool DepositResource(ResourceData resource)
    {
        if (resource == null)
            return false;

        if (!CanAcceptResource(resource.resourceType))
            return false;

        depositedResources[resource.resourceType] =
            GetDepositedAmount(resource.resourceType) + 1;

        Debug.Log(
            "Deposited: " + resource.resourceName
        );

        CheckPortalCompletion();

        OnPortalProgressChanged?.Invoke();

        return true;
    }

    public int GetTotalRequiredResources()
    {
        int total = 0;

        foreach (PortalRequirement requirement in requirements)
        {
            total += requirement.requiredAmount;
        }

        return total;
    }

    public int GetTotalDepositedResources()
    {
        int total = 0;

        foreach (int amount in depositedResources.Values)
        {
            total += amount;
        }

        return total;
    }

    public float GetCompletionPercentage()
    {
        int required = GetTotalRequiredResources();

        if (required <= 0)
            return 0f;

        return Mathf.Clamp01(
            (float)GetTotalDepositedResources() / required
        );
    }

    private void CheckPortalCompletion()
    {
        if (IsPortalComplete || requirements.Count == 0)
            return;

        foreach (PortalRequirement requirement in requirements)
        {
            if (GetRemainingAmount(
                requirement.resourceType) > 0)
            {
                return;
            }
        }

        IsPortalComplete = true;

        UpdatePortalVisuals();

        Debug.Log("Portal construction completed!");

        OnPortalCompleted?.Invoke();
    }

    private void UpdatePortalVisuals()
    {
        if (inactivePortal != null)
        {
            inactivePortal.SetActive(!IsPortalComplete);
        }

        if (activePortal != null)
        {
            activePortal.SetActive(IsPortalComplete);
        }
    }
}
