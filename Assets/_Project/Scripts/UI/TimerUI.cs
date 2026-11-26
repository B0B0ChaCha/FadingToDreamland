
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerUI : MonoBehaviour
{
    private const float LowTimeThreshold = 10f;

    [Header("References")]
    [SerializeField] private TimerManager timerManager;

    [Header("UI References")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Slider stabilitySlider;
    [SerializeField] private Image sliderFill;

    [Header("Colors")]
    [SerializeField] private Color dreamColor = Color.white;
    [SerializeField] private Color twilightColor = Color.yellow;
    [SerializeField]
    private Color nightmareColor =
        new Color(1f, 0.5f, 0f);

    [SerializeField] private Color darknessColor = Color.red;

    private void OnEnable()
    {
        if (timerManager != null)
        {
            timerManager.OnTimeChanged += UpdateTimerUI;
        }
    }

    private void Start()
    {
        if (timerManager != null)
        {
            UpdateTimerUI(timerManager.RemainingTime);
        }
    }

    private void OnDisable()
    {
        if (timerManager != null)
        {
            timerManager.OnTimeChanged -= UpdateTimerUI;
        }
    }

    private void UpdateTimerUI(float remainingTime)
    {
        int totalSeconds =
            Mathf.CeilToInt(remainingTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text =
            $"{minutes:00}:{seconds:00}";
        timerText.color = remainingTime < LowTimeThreshold
            ? darknessColor
            : dreamColor;

        float normalizedTime =
            timerManager.NormalizedTime;

        stabilitySlider.value = normalizedTime;
        if (sliderFill != null)
        {
            sliderFill.color = Color.Lerp(dreamColor, darknessColor, 1f - normalizedTime);
        }
    }
}
