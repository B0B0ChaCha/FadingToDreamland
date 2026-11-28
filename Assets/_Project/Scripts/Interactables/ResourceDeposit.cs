
using System.Collections.Generic;
using UnityEngine;

public class ResourceDeposit : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private PortalManager portalManager;

    public string GetInteractionPrompt()
    {
        if (portalManager.IsPortalComplete)
            return "Portal Construction Complete";

        if (inventoryManager.CurrentCount == 0)
            return "Backpack Empty";

        if (!HasRequiredResources())
            return "No Required Resources";

        return "Deposit Resources";
    }

    public bool CanInteract()
    {
        return inventoryManager != null &&
               portalManager != null;
    }

    public void Interact()
    {
        if (!CanInteract())
            return;

        if (portalManager.IsPortalComplete)
        {
            Debug.Log("Portal is already complete.");
            return;
        }

        if (inventoryManager.CurrentCount == 0)
        {
            Debug.Log("Backpack is empty.");
            return;
        }

        DepositAllResources();
    }

    private bool HasRequiredResources()
    {
        foreach (ResourceData resource in
                 inventoryManager.Resources)
        {
            if (portalManager.CanAcceptResource(
                resource.resourceType))
            {
                return true;
            }
        }

        return false;
    }

    private void DepositAllResources()
    {
        List<ResourceData> carriedResources =
            inventoryManager.GetResources();

        int depositedCount = 0;

        foreach (ResourceData resource in carriedResources)
        {
            if (!portalManager.CanAcceptResource(
                resource.resourceType))
            {
                continue;
            }

            if (portalManager.DepositResource(resource))
            {
                inventoryManager.RemoveResource(resource);

                MetricsManager.Instance?.RecordResourceDeposited();
                depositedCount++;
            }
        }
        MazeAudioManager.Instance?.PlayDepositSound();
        if (depositedCount > 0)
        {
            Debug.Log(
                "Successfully deposited " +
                depositedCount + " resources."
            );
        }
        else
        {
            Debug.Log("No required resources to deposit.");
        }
    }
}
