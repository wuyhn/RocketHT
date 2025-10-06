using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void Retry()
    {
        if (GameSession.Instance != null)
        {
            GameSession.Instance.ResetGame();
        }

        SceneManager.LoadScene("Tunnel"); // màn chơi đầu tiên
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
