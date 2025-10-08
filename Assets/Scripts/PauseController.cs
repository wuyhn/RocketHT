
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

//#if UNITY_EDITOR
//using UnityEditor;
//#endif

//public class PauseController : MonoBehaviour
//{
//    [Header("UI References")]
//    public GameObject pausePanel;
//    public Button pauseButton;
//    public Button resumeButton;
//    public Button restartButton;
//    public Button exitButton;
//    public Button menuButton;

//    [Header("Scene Names")]
//    public string menuSceneName = "MainMenu"; // Tên scene menu chính

//    [Header("Audio (Optional)")]
//    public AudioSource backgroundMusic;

//    private bool isPaused = false;

//    void Start()
//    {
//        // Ẩn panel pause khi bắt đầu
//        pausePanel.SetActive(false);

//        // Gán sự kiện cho các nút
//        pauseButton.onClick.AddListener(PauseGame);
//        resumeButton.onClick.AddListener(ResumeGame);
//        restartButton.onClick.AddListener(RestartGame);
//        exitButton.onClick.AddListener(ExitGame);
//        menuButton.onClick.AddListener(BackToMenu);

//        // Đảm bảo game chạy bình thường
//        Time.timeScale = 1f;
//    }

//    public void PauseGame()
//    {
//        isPaused = true;
//        pausePanel.SetActive(true);
//        Time.timeScale = 0f; // Dừng thời gian game

//        // Pause audio nếu có
//        if (backgroundMusic != null)
//            backgroundMusic.Pause();

//        // Ẩn nút pause
//        if (pauseButton != null)
//            pauseButton.gameObject.SetActive(false);
//    }

//    public void ResumeGame()
//    {
//        isPaused = false;
//        pausePanel.SetActive(false);
//        Time.timeScale = 1f; // Tiếp tục game

//        // Resume audio nếu có
//        if (backgroundMusic != null)
//            backgroundMusic.UnPause();

//        // Hiện lại nút pause
//        if (pauseButton != null)
//            pauseButton.gameObject.SetActive(true);
//    }

//    public void RestartGame()
//    {
//        Time.timeScale = 1f; // Reset time scale

//        // Reset GameSession trước khi load lại scene
//        if (GameSession.Instance != null)
//        {
//            GameSession.Instance.ResetGame();
//        }

//        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
//    }

//    public void ExitGame()
//    {
//        Debug.Log("Exit Button Clicked!"); // Test xem button có hoạt động
//        Time.timeScale = 1f; // Reset time scale

//#if UNITY_EDITOR
//        // Trong Unity Editor - dừng play mode
//        UnityEditor.EditorApplication.isPlaying = false;
//#else
//            // Trên thiết bị thật - thoát app
//            Application.Quit();
//#endif
//    }

//    public void BackToMenu()
//    {
//        Time.timeScale = 1f; // Reset time scale
//        SceneManager.LoadScene(menuSceneName);
//    }

//    // Xử lý khi app bị pause (nhận điện thoại, home button, etc)
//    void OnApplicationPause(bool pauseStatus)
//    {
//        if (pauseStatus && !isPaused)
//        {
//            // Tự động pause game khi app bị pause
//            PauseGame();
//        }
//    }
//}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PauseController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pausePanel;
    public Button pauseButton;
    public Button resumeButton;
    public Button restartButton;
    public Button exitButton;
    public Button menuButton;
    public Button closeButton; // Thêm nút Close

    [Header("Scene Names")]
    public string menuSceneName = "MainMenu";

    [Header("Audio (Optional)")]
    public AudioSource backgroundMusic;

    private bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);

        // DEBUG: Kiểm tra các button có tồn tại không
        Debug.Log($"Pause Button: {pauseButton != null}");
        Debug.Log($"Close Button: {closeButton != null}");
        Debug.Log($"Resume Button: {resumeButton != null}");

        // Gán sự kiện cho các nút
        if (pauseButton != null) pauseButton.onClick.AddListener(PauseGame);
        if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
        if (restartButton != null) restartButton.onClick.AddListener(RestartGame);
        if (exitButton != null) exitButton.onClick.AddListener(ExitGame);
        if (menuButton != null) menuButton.onClick.AddListener(BackToMenu);

        // GÁN SỰ KIỆN CHO NÚT CLOSE với debug
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => {
                Debug.Log("Close button CLICKED!");
                ResumeGame();
            });
            Debug.Log("Close button listener added successfully");
        }
        else
        {
            Debug.LogError("Close Button is NULL! Vui lòng gắn button vào Inspector");
        }

        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        if (backgroundMusic != null)
            backgroundMusic.Pause();

        if (pauseButton != null)
            pauseButton.gameObject.SetActive(false);
    }

    public void ResumeGame()
    {
        Debug.Log("ResumeGame called!"); // Debug để biết function có chạy không

        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        if (backgroundMusic != null)
            backgroundMusic.UnPause();

        if (pauseButton != null)
            pauseButton.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (GameSession.Instance != null)
        {
            GameSession.Instance.ResetGame();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
        Debug.Log("Exit Button Clicked!");
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && !isPaused)
        {
            PauseGame();
        }
    }
}