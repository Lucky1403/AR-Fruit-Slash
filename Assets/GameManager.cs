using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject gameOverText;

    private int score = 0;
    private int missedFruits = 0;
    public int maxMisses = 3;

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score updated: " + score);
        UpdateScoreText();
    }

    public void FruitMissed()
    {
        missedFruits++;
        if (missedFruits >= maxMisses)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameOverText.SetActive(true);
        Time.timeScale = 0f;
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}
