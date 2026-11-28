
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
    [SerializeField] private EquipmentManager equipmentManager;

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
        MazeAudioManager.Instance?.PlayTrapSound();

        bool isProtected =
            equipmentManager != null &&
            equipmentManager.TryProtectFromTrap();

        MetricsManager.Instance?.RecordSlowTrap(
            isProtected
        );

        if (isProtected)
        {
            Debug.Log(
                "Slowing Field blocked by Protective Charm."
            );
        }
        else
        {
            playerController.ApplySlowEffect(
                speedMultiplier,
                slowDuration
            );

            Debug.Log(
                $"Player slowed for {slowDuration} seconds."
            );
        }

        if (triggerOnce)
        {
            gameObject.SetActive(false);
        }
    }
}
