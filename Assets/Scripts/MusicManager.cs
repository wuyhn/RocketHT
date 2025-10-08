using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio Sources")]
    public AudioSource backgroundMusic;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float musicVolume = 0.3f;
    [Range(0f, 1f)]
    public float sfxVolume = 1.0f;

    private bool isMusicOn = true;
    private bool isSFXOn = true;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load saved settings
            isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
            isSFXOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;
            musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.3f);
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1.0f);

            Debug.Log($"[MusicManager] Settings loaded: Music={isMusicOn} (Vol:{musicVolume}), SFX={isSFXOn} (Vol:{sfxVolume})");

            // Apply settings cho background music
            if (backgroundMusic != null)
            {
                backgroundMusic.volume = musicVolume;
                if (isMusicOn)
                {
                    if (!backgroundMusic.isPlaying)
                    {
                        backgroundMusic.Play();
                    }
                }
                else
                {
                    backgroundMusic.Stop();
                }
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ToggleMusic(bool state)
    {
        isMusicOn = state;
        Debug.Log($"[MusicManager] Music toggled: {state}");

        if (backgroundMusic != null)
        {
            if (state)
            {
                backgroundMusic.volume = musicVolume;
                if (!backgroundMusic.isPlaying)
                {
                    backgroundMusic.Play();
                }
            }
            else
            {
                backgroundMusic.Stop();
            }
        }

        PlayerPrefs.SetInt("MusicOn", state ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ToggleSFX(bool state)
    {
        isSFXOn = state;
        Debug.Log($"[MusicManager] SFX toggled: {state}");

        PlayerPrefs.SetInt("SFXOn", state ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = musicVolume;
        }

        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.Save();
    }

    // Thêm method này
    public bool IsMusicOn()
    {
        return isMusicOn;
    }

    public bool IsSFXOn()
    {
        return isSFXOn;
    }

    public float GetMusicVolume()
    {
        return musicVolume;
    }

    public float GetSFXVolume()
    {
        return sfxVolume;
    }

    public void PlaySFX(AudioClip clip, Vector3 position)
    {
        if (isSFXOn && clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, position, sfxVolume);
        }
    }
}
