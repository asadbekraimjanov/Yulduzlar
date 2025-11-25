using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int lives = 3;
    public TMP_Text livesText;
    public TMP_Text scoreText;          // Score Text
    public GameObject gameOverText;
    public GameObject restartButton;

    private bool gameOver = false;
    public int score = 0;              // public qilib qo‘ydik, boshqa skript o‘qiy oladi

    void Start()
    {
        UpdateLivesText();
        UpdateScoreText();
        if (gameOverText != null) gameOverText.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!gameOver)
        {
            UpdateScoreText();  // o‘yin davomida score yangilash
        }
    }

    // Ball qo‘shish
    public void AddScore(int amount)
    {
        if (gameOver) return;
        score += amount;
        UpdateScoreText();
    }

    void UpdateLivesText()
    {
        if (livesText != null) livesText.text = "Lives: " + lives;
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void LoseLife()
    {
        if (gameOver) return;
        lives--;
        UpdateLivesText();
        if (lives <= 0) GameOver();
    }

    void GameOver()
    {
        gameOver = true;
        Time.timeScale = 0f;

        if (gameOverText != null) gameOverText.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);

        UpdateScoreText();  // GameOver paytida oxirgi score ko‘rsatish
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool IsGameOver()
    {
        return gameOver;
    }
}
