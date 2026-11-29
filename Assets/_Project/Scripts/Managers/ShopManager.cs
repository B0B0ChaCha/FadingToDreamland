
using UnityEngine;

public class ShopManager : MonoBehaviour
{

    [Header("Audio")]
    [SerializeField] private AudioSource purchaseAudio;

    public bool OwnsEquipment(EquipmentData equipment)
    {
        if (equipment == null ||
            ProgressionManager.Instance == null)
        {
            return false;
        }

        return ProgressionManager.Instance.OwnsEquipment(
            equipment.equipmentID
        );
    }

    public bool CanPurchase(EquipmentData equipment)
    {
        if (equipment == null ||
            ProgressionManager.Instance == null ||
            CurrencyManager.Instance == null)
        {
            return false;
        }

        if (equipment.price < 0 ||
            string.IsNullOrWhiteSpace(equipment.equipmentID))
        {
            return false;
        }

        if (equipment.purchaseType == PurchaseType.Permanent &&
            OwnsEquipment(equipment))
        {
            return false;
        }

        return CurrencyManager.Instance.CanAfford(
            equipment.price
        );
    }

    public bool PurchaseEquipment(EquipmentData equipment)
    {
        if (!CanPurchase(equipment))
        {
            //Debug.LogWarning("Unable to purchase equipment.");
            return false;
        }

        ProgressionManager progression =
            ProgressionManager.Instance;

        PlayerProgressionData data = progression.Data;

        // Deduct currency.
        data.currency -= equipment.price;
        data.totalCurrencySpent += equipment.price;

        // Grant equipment.
        switch (equipment.equipmentType)
        {
            case EquipmentType.Torchlight:

                data.ownedEquipment.Add(
                    equipment.equipmentID
                );

                break;

            case EquipmentType.Backpack:

                data.ownedEquipment.Add(
                    equipment.equipmentID
                );

                break;

            case EquipmentType.ProtectiveCharm:

                data.protectiveCharmCount++;
                data.protectiveCharmPurchases++;

                break;
        }

        // Save the entire transaction together.
        progression.SaveProgression();

        //Debug.Log(
        //    $"Purchased {equipment.equipmentName} " +
        //    $"for {equipment.price} coins."
        //);
        PlayPurchaseSound();
        return true;
    }

    private void PlayPurchaseSound()
    {
        if (purchaseAudio != null &&
            purchaseAudio.clip != null)
        {
            purchaseAudio.PlayOneShot(
                purchaseAudio.clip
            );
        }
    }
}
