using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// PlatformerUI - HUD for Lives, Score, and Game State
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class PlatformerUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text scoreText;
    public Text livesText;
    public Text coinsText;
    public GameObject gameOverPanel;
    public GameObject pausePanel;
    
    [Header("Settings")]
    public string scoreFormat = "Score: {0}";
    public string livesFormat = "Lives: {0}";
    public string coinsFormat = "x {0}";
    
    private PlatformerPlayer player;
    private bool isPaused = false;
    
    void Start()
    {
        player = FindObjectOfType<PlatformerPlayer>();
        
        if (player != null)
        {
            player.OnScoreChanged += UpdateScore;
            player.OnLivesChanged += UpdateLives;
            player.OnPlayerDeath += ShowGameOver;
            
            UpdateScore(player.score);
            UpdateLives(player.currentLives);
        }
        
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }
    
    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = string.Format(scoreFormat, score);
        }
    }
    
    public void UpdateLives(int lives)
    {
        if (livesText != null)
        {
            livesText.text = string.Format(livesFormat, lives);
        }
    }
    
    public void UpdateCoins(int coins)
    {
        if (coinsText != null)
        {
            coinsText.text = string.Format(coinsFormat, coins);
        }
    }
    
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void TogglePause()
    {
        isPaused = !isPaused;
        
        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused);
        }
        
        Time.timeScale = isPaused ? 0 : 1;
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }
    
    public void RestartLevel()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    void OnDestroy()
    {
        if (player != null)
        {
            player.OnScoreChanged -= UpdateScore;
            player.OnLivesChanged -= UpdateLives;
            player.OnPlayerDeath -= ShowGameOver;
        }
    }
}
