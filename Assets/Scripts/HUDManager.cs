using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;

    // You can adjust these positions based on your UI layout
    private Vector3[] scoreTextPosition = {
        new Vector3(-747, 473, 0),  // Normal gameplay position
        new Vector3(0, 0, 0)         // Game over position
    };

    void Start()
    {
        // Initialize score display
        SetScore(0);
    }

    // Called by GameManager's scoreChange event
    public void SetScore(int score)
    {
        scoreText.text = "Score: " + score.ToString();
    }

    // Called by GameManager's gameStart event
    public void GameStart()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        scoreText.transform.localPosition = scoreTextPosition[0];
    }

    // Called by GameManager's gameOver event
    public void GameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Optionally move score text position when game over
        // scoreText.transform.localPosition = scoreTextPosition[1];
    }
}