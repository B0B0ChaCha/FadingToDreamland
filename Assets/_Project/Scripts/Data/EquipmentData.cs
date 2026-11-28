
using UnityEngine;

public enum EquipmentType
{
    Torchlight,
    Backpack,
    ProtectiveCharm
}

public enum PurchaseType
{
    Permanent,
    Consumable
}

[CreateAssetMenu(
    fileName = "NewEquipment",
    menuName = "Fading To Dreamland/Equipment"
)]
public class EquipmentData : ScriptableObject
{
    [Header("Equipment Information")]
    public string equipmentID;
    public string equipmentName;

    [TextArea]
    public string description;

    public EquipmentType equipmentType;
    public PurchaseType purchaseType;

    [Header("Purchase Settings")]
    [Min(0)]
    public int price;

    [Header("Visual Settings")]
    public Sprite icon;

    [Header("Backpack Settings")]
    [Min(0)]
    public int bonusCapacity = 3;

    [Header("Torchlight Settings")]
    [Min(0f)]
    public float lightIntensity = 2f;

    [Min(0f)]
    public float lightRange = 12f;

    [Range(1f, 179f)]
    public float spotAngle = 60f;
}
