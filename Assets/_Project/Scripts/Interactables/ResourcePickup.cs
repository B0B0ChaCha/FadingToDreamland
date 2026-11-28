
using UnityEngine;

public class ResourcePickup : MonoBehaviour, IInteractable
{
    [Header("Resource Settings")]
    [SerializeField] private ResourceData resourceData;

    [Header("References")]
    [SerializeField] private InventoryManager inventoryManager;

    private bool isCollected;

    public string GetInteractionPrompt()
    {
        if (resourceData == null || inventoryManager == null)
            return "Resource unavailable";

        if (inventoryManager.IsFull)
        {
            return "Backpack Full";
        }

        return "Collect " + resourceData.resourceName;
    }

    public bool CanInteract()
    {
        return !isCollected &&
               resourceData != null &&
               inventoryManager != null;
    }

    public void Interact()
    {
        if (!CanInteract())
            return;

        bool collected =
            inventoryManager.AddResource(resourceData);

        if (collected)
        {
            MetricsManager.Instance?.RecordResourceCollected(
                resourceData.resourceType
            );
            MazeAudioManager.Instance?.PlayInteractSound();

            Destroy(gameObject);
        }

        if (!collected)
            return;

        isCollected = true;

        gameObject.SetActive(false);

        Destroy(gameObject);
    }
}
