
using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private InventoryManager inventoryManager;

    [Header("UI References")]
    [SerializeField] private TMP_Text capacityText;

    [SerializeField] private TMP_Text dreamStoneText;

    [SerializeField] private TMP_Text dreamCrystalText;

    [SerializeField] private TMP_Text memoryFragmentText;

    [Header("UI Colors")]
    [SerializeField] private Color normalColor = Color.white;

    [SerializeField] private Color fullColor = Color.red;

    private void OnEnable()
    {
        if (inventoryManager == null)
            return;

        inventoryManager.OnInventoryChanged +=
            UpdateInventoryUI;

        UpdateInventoryUI();
    }

    private void OnDisable()
    {
        if (inventoryManager == null)
            return;

        inventoryManager.OnInventoryChanged -=
            UpdateInventoryUI;
    }

    private void UpdateInventoryUI()
    {
        capacityText.text =
            $"Backpack: {inventoryManager.CurrentCount}" +
            $"/{inventoryManager.Capacity}";

        capacityText.color = inventoryManager.IsFull
            ? fullColor
            : normalColor;

        dreamStoneText.text =
            "Dream Stone: " +
            inventoryManager.GetResourceCount(
                ResourceType.DreamStone
            );

        dreamCrystalText.text =
            "Dream Crystal: " +
            inventoryManager.GetResourceCount(
                ResourceType.DreamCrystal
            );

        memoryFragmentText.text =
            "Memory Fragment: " +
            inventoryManager.GetResourceCount(
                ResourceType.MemoryFragment
            );
    }
}
