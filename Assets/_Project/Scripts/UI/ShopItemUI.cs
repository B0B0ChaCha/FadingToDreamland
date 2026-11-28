
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    [Header("Equipment")]
    [SerializeField] private EquipmentData equipmentData;
    [SerializeField] private ShopManager shopManager;

    [Header("UI References")]
    //[SerializeField] private Image equipmentIcon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text ownershipText;
    [SerializeField] private Button buyButton;
    [SerializeField] private TMP_Text buyButtonText;

    private ProgressionManager progressionManager;

    private void OnEnable()
    {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(PurchaseEquipment);
        }

        SubscribeToProgression();

        RefreshUI();
    }

    private void Start()
    {
        SubscribeToProgression();

        RefreshUI();
    }

    private void OnDisable()
    {
        if (buyButton != null)
        {
            buyButton.onClick.RemoveListener(PurchaseEquipment);
        }

        if (progressionManager != null)
        {
            progressionManager.OnProgressionChanged -= RefreshUI;
        }
    }

    private void SubscribeToProgression()
    {
        if (progressionManager != null)
        {
            progressionManager.OnProgressionChanged -= RefreshUI;
        }

        progressionManager = ProgressionManager.Instance;

        if (progressionManager != null)
        {
            progressionManager.OnProgressionChanged += RefreshUI;
        }
    }

    public void RefreshUI()
    {
        if (equipmentData == null ||
            shopManager == null ||
            ProgressionManager.Instance == null)
        {
            return;
        }

        nameText.text = equipmentData.equipmentName;

        descriptionText.text = equipmentData.description;

        //if (equipmentIcon != null)
        //{
        //    equipmentIcon.sprite = equipmentData.icon;

        //    equipmentIcon.enabled = equipmentData.icon != null;
        //}

        bool isPermanent =
            equipmentData.purchaseType == PurchaseType.Permanent;

        bool isOwned =
            shopManager.OwnsEquipment(equipmentData);

        if (isPermanent && isOwned)
        {
            ownershipText.text = "Owned";

            buyButtonText.text = "Purchased";

            buyButton.interactable = false;

            return;
        }

        if (equipmentData.equipmentType ==
            EquipmentType.ProtectiveCharm)
        {
            int quantity =
                ProgressionManager.Instance.GetProtectiveCharmCount();

            ownershipText.text = $"Owned: {quantity}";
        }
        else
        {
            ownershipText.text = "Permanent";
        }

        buyButtonText.text =
            $"Buy - {equipmentData.price} Coins";

        buyButton.interactable =
            shopManager.CanPurchase(equipmentData);
    }

    public void PurchaseEquipment()
    {
        if (shopManager == null || equipmentData == null)
        {
            Debug.LogError("Missing shop manager or equipment data.");
            return;
        }

        Debug.Log($"Attempting to purchase {equipmentData.equipmentName}");

        bool success = shopManager.PurchaseEquipment(equipmentData);

        if (success)
        {
            Debug.Log("Purchase successful!");
        }
        else
        {
            Debug.LogWarning("Purchase failed!");
        }

        RefreshUI();
    }
}
