using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    public void ReplayGame()
    {
        if (GameSession.Instance != null)
        {
            GameSession.Instance.ResetGame();
        }
        SceneManager.LoadScene("Pistons"); // thay bằng tên scene level đầu tiên của bạn
    }

    public void ExitGame()
    {
        SceneManager.LoadScene("Menu"); // thay bằng tên scene menu chính của bạn
    }
}


