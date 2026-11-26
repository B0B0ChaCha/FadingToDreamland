
using System;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField, Min(1f)]
    private float startingTime = 60f;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    public float TotalTime { get; private set; }

    public float RemainingTime { get; private set; }

    public bool IsRunning { get; private set; }

    public float NormalizedTime => TotalTime > 0f
        ? Mathf.Clamp01(RemainingTime / TotalTime)
        : 0f;

    public float DarknessProgress => 1f - NormalizedTime;

    public event Action<float> OnTimeChanged;

    public event Action OnTimerExpired;

    private void Awake()
    {
        TotalTime = startingTime;
        RemainingTime = TotalTime;
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameEnded += HandleGameEnded;
        }
    }

    private void Start()
    {
        if (gameManager == null)
        {
            Debug.LogError("TimerManager: GameManager missing.");
            return;
        }

        StartTimer();
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameEnded -= HandleGameEnded;
        }
    }

    private void Update()
    {
        if (!IsRunning || !gameManager.IsPlaying)
            return;

        SetRemainingTime(
            RemainingTime - Time.deltaTime
        );
    }

    public void StartTimer()
    {
        if (gameManager == null ||
            !gameManager.IsPlaying ||
            RemainingTime <= 0f)
        {
            return;
        }

        IsRunning = true;

        OnTimeChanged?.Invoke(RemainingTime);
    }

    public void StopTimer()
    {
        IsRunning = false;
    }

    public void ReduceTime(float amount)
    {
        if (!IsRunning || amount <= 0f)
            return;

        SetRemainingTime(RemainingTime - amount);
    }

    public void AddTime(float amount)
    {
        if (!IsRunning || amount <= 0f)
            return;

        SetRemainingTime(RemainingTime + amount);
    }

    public void ApplyBonusTime(float amount)
    {
        if (IsRunning || amount <= 0f)
            return;

        TotalTime += amount;
        RemainingTime += amount;

        OnTimeChanged?.Invoke(RemainingTime);
    }

    private void SetRemainingTime(float amount)
    {
        RemainingTime = Mathf.Clamp(
            amount,
            0f,
            TotalTime
        );

        OnTimeChanged?.Invoke(RemainingTime);

        if (RemainingTime <= 0f)
        {
            TimerExpired();
        }
    }

    private void TimerExpired()
    {
        if (!IsRunning)
            return;

        StopTimer();

        gameManager.LoseGame();

        OnTimerExpired?.Invoke();

        Debug.Log("Time has expired.");
    }

    private void HandleGameEnded(bool hasWon)
    {
        StopTimer();
    }
}
