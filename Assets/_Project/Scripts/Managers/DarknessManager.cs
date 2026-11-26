
using UnityEngine;
using UnityEngine.Rendering;

public class DarknessManager : MonoBehaviour
{
    private const float FinalDarkeningWindow = 20f;
    private const float FinalDarkeningScale = 0.25f;

    [Header("References")]
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private Light directionalLight;

    [Header("Directional Light Settings")]
    [SerializeField] private float startingLightIntensity = 1.5f;
    [SerializeField] private float endingLightIntensity = 0f;

    [SerializeField]
    private Color startingLightColor =
        Color.white;

    [SerializeField]
    private Color endingLightColor =
        new Color(0.2f, 0.3f, 0.6f);

    [Header("Ambient Lighting Settings")]
    [SerializeField]
    private Color startingAmbientColor =
        new Color(0.55f, 0.55f, 0.65f);

    [SerializeField]
    private Color endingAmbientColor =
        new Color(0.005f, 0.005f, 0.01f);

    [Header("Fog Settings")]
    [SerializeField] private bool enableFog = true;

    [SerializeField] private float startingFogDensity = 0.005f;
    [SerializeField] private float endingFogDensity = 0.15f;

    [SerializeField]
    private Color startingFogColor =
        new Color(0.5f, 0.45f, 0.65f);

    [SerializeField]
    private Color endingFogColor =
        new Color(0.01f, 0.01f, 0.02f);

    [Header("Reflection Settings")]
    [SerializeField] private float startingReflectionIntensity = 0.5f;
    [SerializeField] private float endingReflectionIntensity = 0f;

    [Header("Darkness Progression")]
    [SerializeField]
    private AnimationCurve darknessCurve =
        AnimationCurve.Linear(0f, 0f, 1f, 1f);

    private void OnEnable()
    {
        if (timerManager != null)
        {
            timerManager.OnTimeChanged += UpdateDarkness;
        }
    }

    private void Start()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;

        RenderSettings.fog = enableFog;

        RenderSettings.fogMode =
            FogMode.ExponentialSquared;

        if (timerManager != null)
        {
            UpdateDarkness(timerManager.RemainingTime);
        }
    }

    private void OnDisable()
    {
        if (timerManager != null)
        {
            timerManager.OnTimeChanged -= UpdateDarkness;
        }
    }

    private void UpdateDarkness(float remainingTime)
    {
        float progress = Mathf.Clamp01(
            darknessCurve.Evaluate(
                timerManager.DarknessProgress
            )
        );

        if (remainingTime < FinalDarkeningWindow && timerManager.TotalTime > 0f)
        {
            float windowStart = Mathf.Clamp01(
                1f - FinalDarkeningWindow / timerManager.TotalTime
            );
            float darknessAtWindowStart = Mathf.Clamp01(darknessCurve.Evaluate(windowStart));
            progress = Mathf.Lerp(darknessAtWindowStart, progress, FinalDarkeningScale);
        }

        UpdateDirectionalLight(progress);

        UpdateAmbientLighting(progress);

        UpdateFog(progress);

        UpdateReflections(progress);
    }

    private void UpdateDirectionalLight(float progress)
    {
        if (directionalLight == null)
            return;

        directionalLight.intensity = Mathf.Lerp(
            startingLightIntensity,
            endingLightIntensity,
            progress
        );

        directionalLight.color = Color.Lerp(
            startingLightColor,
            endingLightColor,
            progress
        );
    }

    private void UpdateAmbientLighting(float progress)
    {
        RenderSettings.ambientLight = Color.Lerp(
            startingAmbientColor,
            endingAmbientColor,
            progress
        );
    }

    private void UpdateFog(float progress)
    {
        if (!enableFog)
            return;

        RenderSettings.fogDensity = Mathf.Lerp(
            startingFogDensity,
            endingFogDensity,
            progress
        );

        RenderSettings.fogColor = Color.Lerp(
            startingFogColor,
            endingFogColor,
            progress
        );
    }

    private void UpdateReflections(float progress)
    {
        RenderSettings.reflectionIntensity = Mathf.Lerp(
            startingReflectionIntensity,
            endingReflectionIntensity,
            progress
        );
    }
}
