
using UnityEngine;
using TMPro;

public class EquipmentUI : MonoBehaviour
{
    [SerializeField] private TMP_Text protectiveCharmText;


    private ProgressionManager progressionManager;

    private void Start()
    {
        Subscribe();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        if (progressionManager != null)
        {
            progressionManager.OnProgressionChanged
                -= RefreshUI;
        }
    }

    private void Subscribe()
    {
        if (progressionManager != null)
        {
            progressionManager.OnProgressionChanged
                -= RefreshUI;
        }

        progressionManager =
            ProgressionManager.Instance;

        if (progressionManager == null)
            return;

        progressionManager.OnProgressionChanged
            += RefreshUI;

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (protectiveCharmText == null)
            return;

        protectiveCharmText.text =
            "Protective Charms: " +
            progressionManager.GetProtectiveCharmCount();
    }
}
