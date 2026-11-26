
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PortalUI : MonoBehaviour
{
    [Header("Manager Reference")]
    [SerializeField] private PortalManager portalManager;

    [Header("Progress UI")]
    [SerializeField] private Slider progressSlider;
    //[SerializeField] private TMP_Text progressText;

    [Header("Resource UI")]
    [SerializeField] private TMP_Text dreamStoneText;
    [SerializeField] private TMP_Text dreamCrystalText;
    [SerializeField] private TMP_Text memoryFragmentText;

    [Header("Status UI")]
    [SerializeField] private TMP_Text portalStatusText;

    [Header("UI Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color completedColor = Color.green;

    private void OnEnable()
    {
        if (portalManager == null)
            return;

        portalManager.OnPortalProgressChanged +=
            UpdatePortalUI;

        UpdatePortalUI();
    }

    private void Start()
    {
        UpdatePortalUI();
    }

    private void OnDisable()
    {
        if (portalManager == null)
            return;

        portalManager.OnPortalProgressChanged -=
            UpdatePortalUI;
    }

    private void UpdatePortalUI()
    {
        float progress =
            portalManager.GetCompletionPercentage();

        progressSlider.value = progress;

        //progressText.text =
            //$"Progress: {progress:P0}";

        UpdateResourceText(
            dreamStoneText,
            "Dream Stone",
            ResourceType.DreamStone
        );

        UpdateResourceText(
            dreamCrystalText,
            "Dream Crystal",
            ResourceType.DreamCrystal
        );

        UpdateResourceText(
            memoryFragmentText,
            "Memory Fragment",
            ResourceType.MemoryFragment
        );

        if (portalManager.IsPortalComplete)
        {
            portalStatusText.text =
                "Portal Ready! Escape Now!";

            portalStatusText.color = completedColor;
        }
        else
        {
            portalStatusText.text =
                "Collect and deposit the required materials.";

            portalStatusText.color = normalColor;
        }
    }

    private void UpdateResourceText(
        TMP_Text resourceText,
        string resourceName,
        ResourceType resourceType)
    {
        int deposited =
            portalManager.GetDepositedAmount(resourceType);

        int required =
            portalManager.GetRequiredAmount(resourceType);

        resourceText.text =
            $"{resourceName}: {deposited}/{required}";

        resourceText.color = deposited >= required
            ? completedColor
            : normalColor;
    }
}
