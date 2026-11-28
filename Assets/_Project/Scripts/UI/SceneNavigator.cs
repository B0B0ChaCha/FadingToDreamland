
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

        StartCoroutine(FadeAndLoadScene(hubScene));
    }

    private IEnumerator FadeAndLoadScene(string sceneName)
    {
        isTransitioning = true;

        if (fadePanel != null)
        {
            fadePanel.blocksRaycasts = true;

            float elapsedTime = 0f;
            float duration = Mathf.Max(0.01f, fadeDuration);
            float startingAlpha = fadePanel.alpha;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.unscaledDeltaTime;

                float progress = Mathf.Clamp01(
                    elapsedTime / duration
                );

                fadePanel.alpha = Mathf.Lerp(
                    startingAlpha,
                    1f,
                    Mathf.SmoothStep(0f, 1f, progress)
                );

                yield return null;
            }

            fadePanel.alpha = 1f;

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
