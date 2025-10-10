using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public Button restartButton;
    public Button quitButton;

    [Header("Events")]
    public UnityEvent gameStart;
    public UnityEvent gameRestart;
    public UnityEvent<int> scoreChange;
    public UnityEvent gameOver;

    // Score is now stored in GameManager
    private int score = 0;
    private bool gameIsOver = false;

    void Start()
    {
        // Make sure Game Over panel is hidden at start
        gameOverPanel.SetActive(false);

        // Set up button callbacks
        restartButton.onClick.AddListener(RestartGame);
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        // Invoke game start event
        gameStart.Invoke();
        Time.timeScale = 1.0f;
    }

    public void GameOver()
    {
        if (gameIsOver) return;

        gameIsOver = true;
        Time.timeScale = 0f;

        // Show Game Over screen with final score
        gameOverPanel.SetActive(true);
        gameOverText.text = "GIT GUD\n\nFinal Score: " + score;

        // Invoke game over event
        gameOver.Invoke();

        Debug.Log("Game Over! Final Score: " + score);
    }

    public void RestartGame()
    {
        gameIsOver = false;
        gameOverPanel.SetActive(false);

        // Reset score
        score = 0;
        SetScore(score);

        // Resume time
        Time.timeScale = 1f;

        // Invoke game restart event
        gameRestart.Invoke();

        Debug.Log("Game Restarted!");
    }

    // Method to increase score (will be called when stomping Goomba)
    public void IncreaseScore(int increment)
    {
        score += increment;
        SetScore(score);
        Debug.Log("Score increased by " + increment + ". Total: " + score);
    }

    // Method to update score display
    public void SetScore(int newScore)
    {
        scoreChange.Invoke(newScore);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}