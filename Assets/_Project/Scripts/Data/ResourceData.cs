
using UnityEngine;

public enum ResourceType
{
    DreamStone, //Construct the portal frame
    DreamCrystal, //Power the portal
    MemoryFragment //Activate the portal
}

[CreateAssetMenu(
    fileName = "NewResource",
    menuName = "Fading To Dreamland/Resource"
)]
public class ResourceData : ScriptableObject
{
    [Header("Resource Information")]
    public string resourceID;

    public string resourceName;

    [TextArea]
    public string description;

    public ResourceType resourceType;

    [Header("Visual Settings")]
    public Sprite icon;

    public Color resourceColor = Color.white;
}
