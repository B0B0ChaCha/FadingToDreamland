
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TimeLossTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    [SerializeField, Min(0f)]
    private float timeLoss = 5f;

    [SerializeField] private bool triggerOnce = true;

    [Header("References")]
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private EquipmentManager equipmentManager;

    private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (timerManager == null ||
            !timerManager.IsRunning)
        {
            return;
        }

        if (triggerOnce && hasTriggered)
            return;

        hasTriggered = true;
        MazeAudioManager.Instance?.PlayTrapSound();

        bool isProtected =
            equipmentManager != null &&
            equipmentManager.TryProtectFromTrap();

        float actualTimeLost = isProtected
            ? 0f
            : Mathf.Min(
                timeLoss,
                timerManager.RemainingTime
            );

        // Record the trap before applying its penalty.
        MetricsManager.Instance?.RecordTimeLossTrap(
            isProtected,
            actualTimeLost
        );

        if (isProtected)
        {
            Debug.Log(
                "Shadow Trap blocked by Protective Charm."
            );
        }
        else
        {
            timerManager.ReduceTime(timeLoss);

            Debug.Log(
                $"Shadow Trap: Lost {actualTimeLost} seconds."
            );
        }

        if (triggerOnce)
        {
            gameObject.SetActive(false);
        }
    }
}
