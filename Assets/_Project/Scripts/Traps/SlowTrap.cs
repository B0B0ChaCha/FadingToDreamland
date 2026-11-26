
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SlowTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    [SerializeField, Range(0.1f, 1f)]
    private float speedMultiplier = 0.5f;

    [SerializeField, Min(0f)]
    private float slowDuration = 3f;

    [SerializeField] private bool triggerOnce = true;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (gameManager != null &&
            !gameManager.IsPlaying)
        {
            return;
        }

        if (triggerOnce && hasTriggered)
            return;

        PlayerController playerController =
            other.GetComponentInParent<PlayerController>();

        if (playerController == null)
            return;

        hasTriggered = true;

        playerController.ApplySlowEffect(
            speedMultiplier,
            slowDuration
        );

        Debug.Log(
            $"Slowing Field triggered for {slowDuration} seconds."
        );

        if (triggerOnce)
        {
            gameObject.SetActive(false);
        }
    }
}
