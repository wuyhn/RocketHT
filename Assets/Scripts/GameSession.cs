using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance;

    public int totalLives = 5;
    public int currentLives = 5;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentLives = totalLives;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Đảm bảo số mạng hợp lệ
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
            // Còn mạng → Load lại màn chơi
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentScene);
        }
        else
        {
            // Hết mạng → Load GameOver scene
            SceneManager.LoadScene("GameOver");
        }
    }


    public void LevelCompleted()
    {
        // Hoàn thành level → Kiểm tra còn mạng không
        if (currentLives > 0)
        {
            // Còn mạng → Win
            SceneManager.LoadScene("Finish");
        }
        else
        {
            // Hết mạng (trường hợp hiếm) → GameOver
            SceneManager.LoadScene("GameOver");
        }
    }

    public void ResetGame()
    {
        currentLives = totalLives;
        LivesDisplay.Instance?.UpdateLivesText();
    }

    public void StartGame()
    {
        currentLives = totalLives;
        LivesDisplay.Instance?.UpdateLivesText();
        SceneManager.LoadScene(1); // Level 1 (màn chơi duy nhất)
    }

    public void QuitToMenu()
    {
        ResetGame();
        Instance = null;
        Destroy(gameObject);
        SceneManager.LoadScene(0); // Menu
    }
}
