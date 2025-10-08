using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject settingsControllerObject; // Kéo GameObject có SettingsController vào đây

    void Start()
    {
        Debug.Log("Menu script started");
    }

    public void PlayGame()
    {
        Debug.Log("PlayGame called");

        // Reset GameSession trước khi chơi mới
        if (GameSession.Instance != null)
        {
            GameSession.Instance.ResetGame();
        }

        SceneManager.LoadScene("Pistons");
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame called");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    public void OpenSettings()
    {
        Debug.Log("OpenSettings called from Menu");

        if (settingsControllerObject != null)
        {
            // Gọi method OpenSettings từ script
            settingsControllerObject.SendMessage("OpenSettings", SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            Debug.LogError("Settings Controller Object not assigned in Menu script!");
        }
    }
}