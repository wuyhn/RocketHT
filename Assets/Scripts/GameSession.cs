using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance;

    public int totalLives = 5;
    public int currentLives;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentLives = totalLives; // khởi tạo 5 mạng
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayerDied()
    {
        currentLives--;

        if (currentLives <= 0)
        {
            // Hết mạng → GameOver
            SceneManager.LoadScene("GameOver");
        }
        else
        {
            // Load lại màn hiện tại
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentScene);
        }
    }

    public void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            // Qua hết level mà vẫn còn mạng → Win
            SceneManager.LoadScene("Finish");
        }
        else
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }

    public void ResetGame()
    {
        currentLives = totalLives; // reset lại số mạng
        Instance = null;           // clear singleton
        Destroy(gameObject);       // xoá session cũ để scene mới tạo lại
    }
}


