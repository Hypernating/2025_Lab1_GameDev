using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public Button restartButton;
    public Button quitButton; // Optional

    [Header("Game References")]
    public PlayerMovement playerMovement;
    public JumpOverGoomba jumpOverGoomba;
    public GameObject enemies;

    private bool gameIsOver = false;

    void Start()
    {
        // Make sure Game Over panel is hidden at start
        gameOverPanel.SetActive(false);

        // Set up button callbacks
        restartButton.onClick.AddListener(RestartGame);
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    public void GameOver()
    {
        if (gameIsOver) return; // Prevent multiple calls

        gameIsOver = true;

        // Stop the game
        Time.timeScale = 0f;

        // Show Game Over screen
        gameOverPanel.SetActive(true);
        gameOverText.text = "GIT GUD\n\nFinal Score: " + jumpOverGoomba.score;

        Debug.Log("Game Over! Final Score: " + jumpOverGoomba.score);
    }

    public void RestartGame()
    {
        gameIsOver = false;

        // Hide Game Over screen
        gameOverPanel.SetActive(false);

        // Resume time first
        Time.timeScale = 1f;

        // Reset game state
        playerMovement.ResetGame();

        Debug.Log("Game Restarted!");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");

        // In editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // In build
        Application.Quit();
#endif
    }
}