
using UnityEngine;

public class MazeAudioManager : MonoBehaviour
{
    public static MazeAudioManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private GameManager gameManager;

    [Header("Atmosphere Audio")]
    [SerializeField] private AudioSource nightAmbienceAudio;
    [SerializeField] private AudioSource heartbeatAudio;
    [SerializeField] private AudioSource horrorZoomAudio;
    [SerializeField] private AudioSource whispersAudio;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource portalAudio;
    [SerializeField] private AudioSource interactAudio;
    [SerializeField] private AudioSource depositAudio;
    [SerializeField] private AudioSource trapAudio;

    [Header("Audio Triggers")]
    [SerializeField] private float heartbeatTriggerTime = 20f;
    [SerializeField] private float finalDarknessTriggerTime = 10f;

    private bool hasPlayedHeartbeat;
    private bool hasPlayedFinalDarkness;
    private bool hasPlayedPortal;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameEnded += StopAllAudio;
        }
    }

    private void Start()
    {
        hasPlayedHeartbeat = false;
        hasPlayedFinalDarkness = false;
        hasPlayedPortal = false;

        PlayAudio(nightAmbienceAudio);
    }

    private void Update()
    {
        if (timerManager == null)
            return;

        if (!timerManager.IsRunning)
            return;

        float remainingTime = timerManager.RemainingTime;

        // Last 20 seconds.
        if (!hasPlayedHeartbeat &&
            remainingTime <= heartbeatTriggerTime)
        {
            hasPlayedHeartbeat = true;

            PlayAudio(heartbeatAudio);
        }

        // Last 10 seconds.
        if (!hasPlayedFinalDarkness &&
            remainingTime <= finalDarknessTriggerTime)
        {
            hasPlayedFinalDarkness = true;

            PlayAudio(horrorZoomAudio);
            PlayAudio(whispersAudio);
        }
    }

    public void PlayPortalSound()
    {
        if (hasPlayedPortal)
            return;

        hasPlayedPortal = true;

        PlayAudio(portalAudio);
    }

    public void PlayInteractSound()
    {
        if (interactAudio != null &&
            interactAudio.clip != null)
        {
            interactAudio.PlayOneShot(interactAudio.clip);
        }
    }

    public void PlayDepositSound()
    {
        if (depositAudio != null &&
            depositAudio.clip != null)
        {
            depositAudio.PlayOneShot(depositAudio.clip);
        }
    }

    public void PlayTrapSound()
    {
        if (trapAudio != null &&
            trapAudio.clip != null)
        {
            trapAudio.PlayOneShot(trapAudio.clip);
        }
    }

    private void PlayAudio(AudioSource audioSource)
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    private void StopAudio(AudioSource audioSource)
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    private void StopAllAudio(bool hasWon)
    {
        StopAudio(nightAmbienceAudio);
        StopAudio(heartbeatAudio);
        StopAudio(horrorZoomAudio);
        StopAudio(whispersAudio);
        StopAudio(portalAudio);
        StopAudio(interactAudio);
        StopAudio(depositAudio);
        StopAudio(trapAudio);

    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameEnded -= StopAllAudio;
        }

        StopAllAudio(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
