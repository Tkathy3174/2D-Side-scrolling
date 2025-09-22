using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverUi;
    [SerializeField] private GameObject winGameUi;
    private bool isGameOver = false;
    private bool isWinGame = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScore();
        gameOverUi.SetActive(false);
        winGameUi.SetActive(false);
    }

    public void AddScore(int points)
    {
        if (!isGameOver&&!isWinGame)
        {
            score += points;
            UpdateScore();
        }
    }

    private void UpdateScore()
    {
        scoreText.text = score.ToString();
    }

    public void GameOver() 
    {
        isGameOver = true;
        score = 0;
        Time.timeScale = 0;
        gameOverUi.SetActive(true);
    }

    public void WinGame()
    {
        isWinGame = true;
        Time.timeScale = 0;
        winGameUi.SetActive(true);
    }

    public void RestartGame()
    {
        isGameOver=false;
        isWinGame=false;
        score = 0;
        UpdateScore();
        Time.timeScale = 1;
        SceneManager.LoadScene("Game");
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool IsWinGame()
    {
        return isWinGame;
    }
}
