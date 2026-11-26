
using UnityEngine;
using TMPro;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private TMP_Text currencyText;

    private ProgressionManager progressionManager;

    private bool hasStarted;

    private void Start()
    {
        hasStarted = true;

        Subscribe();
    }

    private void OnEnable()
    {
        if (hasStarted)
        {
            Subscribe();
        }
    }

    private void OnDisable()
    {
        if (progressionManager != null)
        {
            progressionManager.OnProgressionChanged
                -= UpdateCurrencyUI;
        }

        progressionManager = null;
    }

    private void Subscribe()
    {
        progressionManager =
            ProgressionManager.Instance;

        if (progressionManager == null)
            return;

        progressionManager.OnProgressionChanged
            -= UpdateCurrencyUI;

        progressionManager.OnProgressionChanged
            += UpdateCurrencyUI;

        UpdateCurrencyUI();
    }

    private void UpdateCurrencyUI()
    {
        if (currencyText == null ||
            progressionManager == null)
        {
            return;
        }

        currencyText.text =
            progressionManager.Data.currency.ToString();
    }
}
