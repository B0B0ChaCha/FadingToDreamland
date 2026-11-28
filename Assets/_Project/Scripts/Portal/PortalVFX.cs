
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

        bool wasActivated = isActivated;

        isActivated = portalManager.IsPortalComplete;

        portalVisuals.SetActive(isActivated);

        // Play sound when the portal becomes activated.
        if (isActivated && !wasActivated)
        {
            MazeAudioManager.Instance?.PlayPortalSound();
        }
    }
}
