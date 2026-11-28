using UnityEngine;

public class PortalVFX : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PortalManager portalManager;
    [SerializeField] private GameObject portalVisuals;

    private bool isActivated;

    private void Start()
    {
        RefreshVisuals();
    }

    private void Update()
    {
        if (portalManager == null)
            return;

        if (isActivated != portalManager.IsPortalComplete)
        {
            RefreshVisuals();
        }
    }

    private void RefreshVisuals()
    {
        if (portalManager == null ||
            portalVisuals == null)
            return;

        isActivated = portalManager.IsPortalComplete;

        portalVisuals.SetActive(isActivated);
    }
}