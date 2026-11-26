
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

        timerManager.ReduceTime(timeLoss);

        Debug.Log(
            $"Shadow Trap triggered! Lost {timeLoss} seconds."
        );

        if (triggerOnce)
        {
            gameObject.SetActive(false);
        }
    }
}
