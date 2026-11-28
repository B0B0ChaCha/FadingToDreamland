
using System.Collections;
using UnityEngine;

public class DreamHubCameraController : MonoBehaviour
{
    [Header("Camera Reference")]
    [SerializeField] private Transform hubCamera;

    [Header("UI References")]
    [SerializeField] private GameObject hubPanel;
    [SerializeField] private GameObject shopPanel;

    [Header("Camera Rotation")]
    [SerializeField] private float portalRotationY = 180f;
    [SerializeField] private float shopRotationY = 0f;

    [Header("Transition Settings")]
    [SerializeField] private float rotationDuration = 1f;

    [SerializeField]
    private AnimationCurve rotationCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Coroutine rotationCoroutine;

    private float originalRotationX;
    private float originalRotationZ;

    public bool IsRotating { get; private set; }
    public bool IsViewingShop { get; private set; }

    private void Awake()
    {
        if (hubCamera == null)
        {
            hubCamera = transform;
        }

        Vector3 rotation = hubCamera.localEulerAngles;

        originalRotationX = rotation.x;
        originalRotationZ = rotation.z;
    }

    private void Start()
    {
        // Start by facing the portal.
        hubCamera.localRotation = GetTargetRotation(
            portalRotationY
        );

        IsViewingShop = false;

        SetHubPanelActive(true);
    }

    public void ShowShop()
    {
        IsViewingShop = true;

        // Hide HubPanel immediately.
        SetHubPanelActive(false);
        SetShopPanelActive(true);
        RotateCamera(shopRotationY);
    }

    public void ShowPortal()
    {
        IsViewingShop = false;
        SetHubPanelActive(true);
        SetShopPanelActive(false);
        RotateCamera(portalRotationY);
    }

    private void RotateCamera(float targetRotationY)
    {
        if (rotationCoroutine != null)
        {
            StopCoroutine(rotationCoroutine);
        }

        rotationCoroutine = StartCoroutine(
            RotateCameraRoutine(targetRotationY)
        );
    }

    private IEnumerator RotateCameraRoutine(
        float targetRotationY
    )
    {
        IsRotating = true;

        float startingRotationY =
            hubCamera.localEulerAngles.y;

        float elapsedTime = 0f;

        float duration =
            Mathf.Max(0.01f, rotationDuration);

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / duration
            );

            float smoothProgress =
                rotationCurve.Evaluate(progress);

            float currentRotationY = Mathf.LerpAngle(
                startingRotationY,
                targetRotationY,
                smoothProgress
            );

            hubCamera.localRotation = GetTargetRotation(
                currentRotationY
            );

            yield return null;
        }

        hubCamera.localRotation = GetTargetRotation(
            targetRotationY
        );

        IsRotating = false;
        rotationCoroutine = null;

        // Show HubPanel after returning to the portal.
        SetHubPanelActive(!IsViewingShop);
    }

    private void SetHubPanelActive(bool isActive)
    {
        if (hubPanel != null)
        {
            hubPanel.SetActive(isActive);
        }
    }

    private void SetShopPanelActive(bool isActive)
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(isActive);
        }
    }

    private Quaternion GetTargetRotation(float rotationY)
    {
        return Quaternion.Euler(
            originalRotationX,
            rotationY,
            originalRotationZ
        );
    }
}
