
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private LayerMask interactionLayer;

    [Header("UI References")]
    [SerializeField] private TMP_Text interactionPrompt;

    private IInteractable currentInteractable;
    private bool canInteract = true;

    private void Start()
    {
        HidePrompt();
    }

    private void Update()
    {
        if (!canInteract ||
            Cursor.lockState != CursorLockMode.Locked)
        {
            ClearInteraction();
            return;
        }

        DetectInteractable();
        HandleInteraction();
    }

    private void DetectInteractable()
    {
        currentInteractable = null;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            interactionLayer,
            QueryTriggerInteraction.Ignore))
        {
            IInteractable interactable =
                hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null &&
                interactable.CanInteract())
            {
                currentInteractable = interactable;

                ShowPrompt(
                    interactable.GetInteractionPrompt()
                );

                return;
            }
        }

        HidePrompt();
    }

    private void HandleInteraction()
    {
        if (currentInteractable == null ||
            Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (currentInteractable.CanInteract())
            {
                currentInteractable.Interact();
            }

            ClearInteraction();
        }
    }

    private void ShowPrompt(string prompt)
    {
        if (interactionPrompt == null)
            return;

        interactionPrompt.text = "[ E ] " + prompt;
        interactionPrompt.gameObject.SetActive(true);
    }

    private void HidePrompt()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    private void ClearInteraction()
    {
        currentInteractable = null;
        HidePrompt();
    }

    public void SetInteractionEnabled(bool enabled)
    {
        canInteract = enabled;

        if (!enabled)
        {
            ClearInteraction();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (playerCamera == null)
            return;

        Gizmos.color = Color.yellow;

        Gizmos.DrawRay(
            playerCamera.transform.position,
            playerCamera.transform.forward *
            interactionDistance
        );
    }
}
