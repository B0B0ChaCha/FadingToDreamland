
using System.Collections;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string hubScene = "DreamHub";

    [SerializeField] private string mazeScene = "Maze_01";
    [SerializeField] private string mainMenuScene = "MainMenu";

    [Header("Fade Transition")]
    [SerializeField] private CanvasGroup fadePanel;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float blackScreenDuration = 0.5f;

    [Header("Transition Audio")]
    [SerializeField] private AudioSource mainMenuMusic;
    [SerializeField] private AudioSource yawnAudio;

    private bool isTransitioning;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == hubScene)
        {
            Cursor.lockState = CursorLockMode.None;

            Cursor.visible = true;
        }

        if (fadePanel != null)
        {
            fadePanel.alpha = 0f;
            fadePanel.interactable = false;
            fadePanel.blocksRaycasts = false;
        }
    }

    public void StartDreaming()
    {
        if (isTransitioning)
            return;

        if (yawnAudio != null)
        {
            yawnAudio.Play();
        }
        StartCoroutine(FadeAndLoadScene(hubScene));
    }


    private IEnumerator FadeAndLoadScene(string sceneName)
    {
        isTransitioning = true;

        float startingVolume = mainMenuMusic != null
            ? mainMenuMusic.volume
            : 0f;

        if (fadePanel != null)
        {
            fadePanel.blocksRaycasts = true;
        }

        if (fadePanel != null || mainMenuMusic != null)
        {
            float elapsedTime = 0f;
            float duration = Mathf.Max(0.01f, fadeDuration);

            float startingAlpha = fadePanel != null
                ? fadePanel.alpha
                : 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.unscaledDeltaTime;

                float progress = Mathf.Clamp01(
                    elapsedTime / duration
                );

                float smoothProgress = Mathf.SmoothStep(
                    0f, 1f, progress
                );

                // Fade screen into darkness.
                if (fadePanel != null)
                {
                    fadePanel.alpha = Mathf.Lerp(
                        startingAlpha,
                        1f,
                        smoothProgress
                    );
                }

                // Fade out Main Menu music.
                if (mainMenuMusic != null)
                {
                    mainMenuMusic.volume = Mathf.Lerp(
                        startingVolume,
                        0f,
                        smoothProgress
                    );
                }

                yield return null;
            }

            if (fadePanel != null)
            {
                fadePanel.alpha = 1f;
            }

            if (mainMenuMusic != null)
            {
                mainMenuMusic.volume = 0f;
                mainMenuMusic.Stop();
            }
        }

        // Allow the yawn sound to finish playing.
        if (yawnAudio != null)
        {
            while (yawnAudio.isPlaying)
            {
                yield return null;
            }
        }

        if (fadePanel != null)
        {
            yield return new WaitForSecondsRealtime(
                blackScreenDuration
            );
        }

        SceneManager.LoadScene(sceneName);
    }


    public void EnterMaze()
    {
        LoadScene(mazeScene);
    }

    public void ReturnToHub()
    {
        LoadScene(hubScene);
    }

    public void ReturnToMainMenu()
    {
        LoadScene(mainMenuScene);
    }

    public void RestartCurrentScene()
    {
        LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
