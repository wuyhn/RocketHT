using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LivesDisplay : MonoBehaviour
{
    public static LivesDisplay Instance;
    public TMP_Text livesText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        UpdateLivesText();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Tìm lại TMP_Text trong scene mới
        if (livesText == null)
        {
            livesText = FindObjectOfType<TMP_Text>();
        }

        UpdateLivesText();
    }

    public void UpdateLivesText()
    {
        if (livesText == null)
        {
            livesText = FindObjectOfType<TMP_Text>();
        }

        if (GameSession.Instance != null && livesText != null)
        {
            livesText.text = GameSession.Instance.currentLives + " / " + GameSession.Instance.totalLives;
        }
    }
}
