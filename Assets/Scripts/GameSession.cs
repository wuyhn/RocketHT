using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance;

    public int totalLives = 5;
    public int currentLives = 5;

    private int currentLevelIndex;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        currentLevelIndex = SceneManager.GetActiveScene().buildIndex;

        // đảm bảo currentLives hợp lệ
        if (currentLives <= 0 || currentLives > totalLives)
            currentLives = totalLives;

        LivesDisplay.Instance?.UpdateLivesText();
    }

    public void PlayerDied()
    {
        currentLives--;
        currentLives = Mathf.Max(currentLives, 0);
        LivesDisplay.Instance?.UpdateLivesText();

        if (currentLives > 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    // ===== Hàm để load level tiếp theo =====
    public void LoadNextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            currentLevelIndex = nextSceneIndex;
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // hết level → load menu
            ResetGame();
            SceneManager.LoadScene(0); // MainMenu
        }
    }

    public void ResetGame()
    {
        currentLives = totalLives;
        currentLevelIndex = 1;
        LivesDisplay.Instance?.UpdateLivesText();
    }

    public void StartGame()
    {
        currentLives = totalLives;
        currentLevelIndex = 1;
        LivesDisplay.Instance?.UpdateLivesText();
        SceneManager.LoadScene(1); // Level 1
    }
}
