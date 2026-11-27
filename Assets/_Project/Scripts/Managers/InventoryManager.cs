
using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField, Min(1)]
    private int baseCapacity = 5;

    private int bonusCapacity = 0;

    private readonly List<ResourceData> resources =
        new List<ResourceData>();

    public int Capacity => baseCapacity + bonusCapacity;

    public int CurrentCount => resources.Count;

    public int RemainingSlots => Mathf.Max(0, Capacity - CurrentCount);

    public bool IsFull => CurrentCount >= Capacity;

    public IReadOnlyList<ResourceData> Resources => resources;

    public event Action OnInventoryChanged;

    public bool CanAddResource()
    {
        return CurrentCount < Capacity;
    }

    public bool AddResource(ResourceData resource)
    {
        if (resource == null)
            return false;

        if (!CanAddResource())
        {
            Debug.Log("Inventory is full!");
            return false;
        }

        resources.Add(resource);

        Debug.Log(
            "Collected: " + resource.resourceName
        );

        OnInventoryChanged?.Invoke();

        return true;
    }

    public bool RemoveResource(ResourceData resource)
    {
        if (!resources.Remove(resource))
            return false;

        OnInventoryChanged?.Invoke();

        return true;
    }

    public int GetResourceCount(ResourceType resourceType)
    {
        int count = 0;

        foreach (ResourceData resource in resources)
        {
            if (resource.resourceType == resourceType)
            {
                count++;
            }
        }

        return count;
    }

    public List<ResourceData> GetResources()
    {
        return new List<ResourceData>(resources);
    }

    public void ClearInventory()
    {
        resources.Clear();

        OnInventoryChanged?.Invoke();
    }

    public void IncreaseCapacity(int amount)
    {
        if (amount <= 0)
            return;

        bonusCapacity += amount;

        OnInventoryChanged?.Invoke();

        Debug.Log(
            "Inventory capacity increased to: " + Capacity
        );
    }
}
