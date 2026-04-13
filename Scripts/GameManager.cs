using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Juego")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI livesText;

    [Header("UI Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Settings")]
    public float gameDuration = 60f;
    public int maxLives = 3;

    private int score = 0;
    private float timeRemaining;
    private int currentLives;
    private bool gameActive = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        timeRemaining = gameDuration;
        currentLives = maxLives;
        gameActive = true;

        // Asegura que el panel este oculto al inicio
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateScoreUI();
        UpdateLivesUI();

        RockSpawner spawner = FindObjectOfType<RockSpawner>();
        if (spawner != null)
            spawner.StartSpawning();
    }

    void Update()
    {
        if (!gameActive) return;

        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(0f, timeRemaining);
        UpdateTimerUI();

        if (timeRemaining <= 0f)
            EndGame();
    }

    public void AddScore(MineralType mineral)
    {
        int points = 0;
        switch (mineral)
        {
            case MineralType.Carbon: points = 10; break;
            case MineralType.Cobre: points = 20; break;
            case MineralType.Hierro: points = 30; break;
            case MineralType.Oro: points = 40; break;
            case MineralType.Diamante: points = 50; break;
            case MineralType.Cristal: points = 60; break;
        }

        score += points;
        UpdateScoreUI();
    }

    public void LoseLife()
    {
        if (!gameActive) return;

        if (Time.timeSinceLevelLoad < 2f) return;

        currentLives--;
        currentLives = Mathf.Max(0, currentLives);
        UpdateLivesUI();

        if (currentLives <= 0)
            EndGame();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(timeRemaining);
            timerText.text = seconds.ToString();
        }
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            string hearts = "";
            for (int i = 0; i < maxLives; i++)
                hearts += i < currentLives ? "* " : "- ";
            livesText.text = hearts;
        }
    }

    void EndGame()
    {
        gameActive = false;

        // Detiene el spawner
        RockSpawner spawner = FindObjectOfType<RockSpawner>();
        if (spawner != null)
            spawner.StopSpawning();

        // Destruye todas las rocas restantes
        foreach (Rock rock in FindObjectsOfType<Rock>())
            Destroy(rock.gameObject);

        // Guarda el score
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();

        // Muestra el panel de Game Over
        ShowGameOverPanel();
    }

    void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Score: " + score;
    }

    // Llamado por el botón Reintentar
    public void OnRetryButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Llamado por el botón Menú
    public void OnMenuButton()
    {
        SceneManager.LoadScene(0);
    }
}