using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private int startingHealth = 3;

    private int score;
    private int currentHealth;
    private int collectedCollectibles;
    private int totalCollectibles;

    private float elapsedTime;
    private bool isGameOver;

    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        score = 0;
        collectedCollectibles = 0;
        elapsedTime = 0f;
        currentHealth = startingHealth;
        isGameOver = false;

        totalCollectibles = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateScoreText();
        UpdateHealthText();
        UpdateTimeText();
    }

    private void Update()
    {
        if (isGameOver)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        UpdateTimeText();
    }

    public void CollectItem(int scoreValue)
    {
        if (isGameOver)
        {
            return;
        }

        score += scoreValue;
        collectedCollectibles++;

        UpdateScoreText();

        if (collectedCollectibles >= totalCollectibles)
        {
            WinGame();
        }
    }

    public void TakeDamage(int amount)
    {
        if (isGameOver)
        {
            return;
        }

        currentHealth -= amount;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthText();

        if (currentHealth == 0)
        {
            LoseGame();
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void WinGame()
    {
        isGameOver = true;
        ShowResult($"YOU WIN\nTime: {elapsedTime:0.00}s");
    }

    private void LoseGame()
    {
        isGameOver = true;
        ShowResult("GAME OVER");
    }

    private void ShowResult(string resultMessage)
    {
        if (resultText != null)
        {
            resultText.text = resultMessage;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    private void UpdateScoreText()
    {
        scoreText.text = $"Score: {score}";
    }

    private void UpdateHealthText()
    {
        healthText.text = $"Health: {currentHealth}";
    }

    private void UpdateTimeText()
    {
        timeText.text = $"Time: {elapsedTime:0.00}";
    }
}