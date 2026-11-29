
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    [Header("Equipment Data")]
    [SerializeField] private EquipmentData torchlightData;

    [SerializeField] private EquipmentData backpackData;

    [Header("Player References")]
    [SerializeField] private InventoryManager inventoryManager;

    [SerializeField] private Light torchlightLight;

    private bool equipmentApplied;

    private void Start()
    {
        ApplyEquipment();
    }

    public void ApplyEquipment()
    {
        if (equipmentApplied)
            return;

        if (ProgressionManager.Instance == null)
        {
            Debug.LogError(
                "EquipmentManager: ProgressionManager missing."
            );

            return;
        }

        equipmentApplied = true;

        ApplyTorchlight();

        ApplyBackpack();
    }

    private void ApplyTorchlight()
    {
        if (torchlightData == null ||
            torchlightData == null)
        {
            return;
        }

        bool ownsTorchlight =
            ProgressionManager.Instance.OwnsEquipment(
                torchlightData.equipmentID
            );

        torchlightLight.enabled = ownsTorchlight;

        if (ownsTorchlight)
        {
            torchlightLight.intensity =
                torchlightData.lightIntensity;

            torchlightLight.range =
                torchlightData.lightRange;

            torchlightLight.spotAngle =
                torchlightData.spotAngle;

            Debug.Log("Torchlight equipped.");
        }
    }


    private void ApplyBackpack()
    {
        if (inventoryManager == null)
        {
            Debug.LogError("[Equipment] InventoryManager is missing!");
            return;
        }

        if (backpackData == null)
        {
            Debug.LogError("[Equipment] BackpackData is missing!");
            return;
        }

        if (ProgressionManager.Instance == null)
        {
            Debug.LogError("[Equipment] ProgressionManager is missing!");
            return;
        }

        bool ownsBackpack =
            ProgressionManager.Instance.OwnsEquipment(
                backpackData.equipmentID
            );

        //Debug.Log($"[Equipment] Backpack ID: {backpackData.equipmentID}");
        //Debug.Log($"[Equipment] Owns Backpack: {ownsBackpack}");
        //Debug.Log($"[Equipment] Bonus Capacity: {backpackData.bonusCapacity}");
        //Debug.Log($"[Equipment] Capacity Before: {inventoryManager.Capacity}");

        if (!ownsBackpack)
            return;

        inventoryManager.IncreaseCapacity(
            backpackData.bonusCapacity
        );

        Debug.Log($"[Equipment] Capacity After: {inventoryManager.Capacity}");
    }


    public bool TryProtectFromTrap()
    {
        if (ProgressionManager.Instance == null)
        {
            Debug.LogError(
                "[Equipment] ProgressionManager is missing."
            );

            return false;
        }

        int charmCount = ProgressionManager.Instance
            .GetProtectiveCharmCount();

        //Debug.Log(
        //    $"[Equipment] Available Protective Charms: {charmCount}"
        //);

        bool protectedFromTrap =
            ProgressionManager.Instance
                .TryConsumeProtectiveCharm();

        if (protectedFromTrap)
        {
            Debug.Log(
                "[Equipment] Protective Charm blocked the trap!"
            );

            Debug.Log(
                "[Equipment] Remaining charms: " +
                ProgressionManager.Instance.GetProtectiveCharmCount()
            );
        }
        else
        {
            Debug.Log(
                "[Equipment] No Protective Charms available."
            );
        }

        return protectedFromTrap;
    }
}
