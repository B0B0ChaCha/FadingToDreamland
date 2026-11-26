
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class PortalInteractable : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PortalManager portalManager;
    [SerializeField] private GameManager gameManager;

    private bool hasEscaped;

    private void OnTriggerEnter(Collider other)
    {
        // Only detect the player
        if (!other.CompareTag("Player"))
            return;

        // Prevent multiple escape triggers
        if (hasEscaped)
            return;

        // Check whether the game is still running
        if (!gameManager.IsPlaying)
            return;

        // Check whether the portal is completed
        if (!portalManager.IsPortalComplete)
        {
            Debug.Log("Portal is not completed yet.");
            return;
        }

        hasEscaped = true;

        Debug.Log("Player entered the completed portal!");

        gameManager.WinGame();
    }
}
