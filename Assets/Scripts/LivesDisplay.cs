//using TMPro;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class LivesDisplay : MonoBehaviour
//{
//    public TMP_Text livesText;

//    private void Awake()
//    {
//        LivesDisplay[] existing = FindObjectsOfType<LivesDisplay>();
//        if (existing.Length > 1)
//        {
//            Destroy(gameObject);
//            return;
//        }

//        DontDestroyOnLoad(gameObject);

//        SceneManager.sceneLoaded += OnSceneLoaded;
//        UpdateLivesText();
//    }

//    private void OnDestroy()
//    {
//        SceneManager.sceneLoaded -= OnSceneLoaded;
//    }

//    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//    {
//        UpdateLivesText();
//    }

//    public void UpdateLivesText()
//    {
//        if (GameSession.Instance != null && livesText != null)
//        {
//            int usedLives = GameSession.Instance.totalLives - GameSession.Instance.currentLives;
//            livesText.text = usedLives + " / " + GameSession.Instance.totalLives;
//        }
//    }
//}

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LivesDisplay : MonoBehaviour
{
    public TMP_Text livesText;

    private void Awake()
    {
        // Chỉ giữ một instance duy nhất
        LivesDisplay[] existing = FindObjectsOfType<LivesDisplay>();
        if (existing.Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateLivesText();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateLivesText();
    }

    public void UpdateLivesText()
    {
        if (GameSession.Instance != null && livesText != null)
        {
            int usedLives = GameSession.Instance.totalLives - GameSession.Instance.currentLives;
            livesText.text = usedLives + " / " + GameSession.Instance.totalLives;
        }
    }
}

