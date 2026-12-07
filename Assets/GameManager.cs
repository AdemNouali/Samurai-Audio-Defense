using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPrefab; // Reference to the GameOver prefab
    public Canvas mainCanvas; // Reference to the existing Canvas in the scene

    private bool isGameOver = false;

    public void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // Instantiate the GameOver prefab and make it a child of the Canvas
        GameObject gameOverInstance = Instantiate(gameOverPrefab, mainCanvas.transform);

        // Center the GameOver prefab in the Canvas
        gameOverInstance.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        // Find buttons in the instantiated prefab
        Button restartButton = gameOverInstance.transform.Find("PlayButton").GetComponent<Button>();
        Button quitButton = gameOverInstance.transform.Find("QuitButton").GetComponent<Button>();

        // Add listeners to the buttons
        restartButton.onClick.AddListener(RestartGame);
        quitButton.onClick.AddListener(QuitGame);

        // Pause the game if needed
        Time.timeScale = 0; // Optional: pauses the game
    }

    public void RestartGame()
    {
        Time.timeScale = 1; // Resume the game
        SceneManager.LoadScene("Main"); // Reload the current scene
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit(); // Quits the game in a build
#endif
    }
}
