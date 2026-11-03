using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Stats")]
    public float gameTimer = 0f;
    public int killCount = 0;
    private bool isGameOver = false;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI killText;

    [Header("In-Game UI")]
    public TextMeshProUGUI inGameTimeText;
    public TextMeshProUGUI inGameKillText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (!isGameOver)
        {
            gameTimer += Time.deltaTime;

            UpdateInGameUI();
        }
    }
    public void AddKill()
    {
        if (!isGameOver)
        {
            killCount++;

            UpdateInGameUI();
        }
    }
    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            int minutes = Mathf.FloorToInt(gameTimer / 60F);
            int seconds = Mathf.FloorToInt(gameTimer - minutes * 60);
            string niceTime = string.Format("{0:00}:{1:00}", minutes, seconds);

            if (timeText != null) timeText.text = "Time Survived: " + niceTime;
            if (killText != null) killText.text = "Enemies Killed: " + killCount.ToString();
        }
    }

    private void UpdateInGameUI()
    {
        int minutes = Mathf.FloorToInt(gameTimer / 60F);
        int seconds = Mathf.FloorToInt(gameTimer - minutes * 60);
        string niceTime = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (inGameTimeText != null) inGameTimeText.text = niceTime;
        if (inGameKillText != null) inGameKillText.text = killCount.ToString();
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
