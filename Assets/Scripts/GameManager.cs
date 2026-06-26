using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int totalCollectibles = 5;
    public int collectedCount = 0;

    public int score = 0;
    public float timeRemaining = 30f;
    public bool gameIsActive = true;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI gameOverText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateScoreUI();
        gameOverText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!gameIsActive) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            EndGame();
        }

        timerText.text = "Temps : " + Mathf.Ceil(timeRemaining).ToString();
    }

    public void AddScore(int amount)
    {
        score += amount;
        collectedCount++;
        UpdateScoreUI();

        if (collectedCount >= totalCollectibles)
        {
            gameIsActive = false;
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "Gagné ! Score final : " + score;
        }
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Score : " + score;
    }

    void EndGame()
    {
        gameIsActive = false;
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = "Terminé ! Score final : " + score;
    }
}