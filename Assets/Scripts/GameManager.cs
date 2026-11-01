using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public int lives = 5;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public GameObject gameOverPanel;

    void Start()
    {
        Time.timeScale = 1f;

        score = 0;
        lives = 5;

        UpdateScore();
        UpdateLives();

        gameOverPanel.SetActive(false);
    }

    public void AddScore()
    {
        score++;
        UpdateScore();
    }

    public void LoseLife()
    {
        lives--;
        UpdateLives();

        if (lives <= 0)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    void UpdateLives()
    {
        livesText.text = "Lives: " + lives;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}