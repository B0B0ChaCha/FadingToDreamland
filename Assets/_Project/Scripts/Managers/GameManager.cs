
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Won,
    Lost
}

public class GameManager : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("UI References")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    public GameState CurrentState { get; private set; }
        = GameState.Playing;

    public bool IsPlaying =>
        CurrentState == GameState.Playing;

    public event Action<bool> OnGameEnded;

    private void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);
    }

    public void WinGame()
    {
        EndGame(true);
    }

    public void LoseGame()
    {
        EndGame(false);
    }

    private void EndGame(bool hasWon)
    {
        if (!IsPlaying)
            return;

        CurrentState = hasWon
            ? GameState.Won
            : GameState.Lost;

        if (playerController != null)
        {
            playerController.SetMovementEnabled(false);

            playerController.SetCursorLocked(false);
        }

        if (playerInteraction != null)
        {
            playerInteraction.SetInteractionEnabled(false);
        }

        if (winPanel != null)
            winPanel.SetActive(hasWon);

        if (losePanel != null)
            losePanel.SetActive(!hasWon);

        Debug.Log(
            hasWon
                ? "Successfully escaped Dreamland!"
                : "Consumed by darkness!"
        );

        OnGameEnded?.Invoke(hasWon);
    }
}
