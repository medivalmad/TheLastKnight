using UnityEngine;
using TMPro;

public class PlayerScore : MonoBehaviour
{
    public int score = 0;
    public int coins = 0;

    public TMP_Text scoreText;
    public TMP_Text coinsText;

    void Start()
    {
        UpdateHUD();
    }

    public void AddScore(int points)
    {
        score += points;
        coins++;

        UpdateHUD();
    }

    public void AddEnemyScore(int points)
    {
        score += points;

        UpdateHUD();
    }

    void UpdateHUD()
    {
        if (scoreText != null)
        {
            scoreText.text = "Pontos: " + score;
        }

        if (coinsText != null)
        {
            coinsText.text = "Moedas: " + coins;
        }
    }
}