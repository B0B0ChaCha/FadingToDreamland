
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string hubScene = "DreamHub";

    [SerializeField] private string mazeScene = "Maze_01";
    [SerializeField] private string mainMenuScene = "MainMenu";

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == hubScene)
        {
            Cursor.lockState = CursorLockMode.None;

            Cursor.visible = true;
        }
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
