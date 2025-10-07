using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource backgroundMusic;

    private bool isMusicOn = true;
    private bool isSFXOn = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved settings NGAY khi Awake
        isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        isSFXOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;

        Debug.Log($"[MusicManager] Settings loaded: Music={isMusicOn}, SFX={isSFXOn}");

        // Apply settings ngay lập tức
        if (backgroundMusic != null)
        {
            backgroundMusic.mute = !isMusicOn;
        }
    }

    public void ToggleMusic(bool state)
    {
        isMusicOn = state;

        Debug.Log($"[MusicManager] Music toggled: {state}");

        if (backgroundMusic != null)
            backgroundMusic.mute = !state;

        // Save setting
        PlayerPrefs.SetInt("MusicOn", state ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ToggleSFX(bool state)
    {
        isSFXOn = state;

        Debug.Log($"[MusicManager] SFX toggled: {state}");

        // Save setting
        PlayerPrefs.SetInt("SFXOn", state ? 1 : 0);
        PlayerPrefs.Save();

        // Các AudioSource sẽ tự động cập nhật trong Update() của chúng
    }

    public bool IsMusicOn()
    {
        return isMusicOn;
    }

    public bool IsSFXOn()
    {
        return isSFXOn;
    }

    public void PlaySFX(AudioClip clip, Vector3 position)
    {
        if (isSFXOn && clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, position);
        }
    }
}
