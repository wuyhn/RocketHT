using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject settingsPanel;
    public Button musicButton;
    public Button sfxButton;
    public Button closeButton;
    public Image musicIcon;
    public Image sfxIcon;

    [Header("Sprites")]
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;
    public Sprite sfxOnSprite;
    public Sprite sfxOffSprite;

    private bool isMusicOn = true;
    private bool isSFXOn = true;

    void Start()
    {
        Debug.Log("SettingsController Start");

        // Kiểm tra references
        if (settingsPanel == null) Debug.LogError("Settings Panel is NULL!");
        if (musicButton == null) Debug.LogError("Music Button is NULL!");
        if (sfxButton == null) Debug.LogError("SFX Button is NULL!");
        if (musicIcon == null) Debug.LogError("Music Icon is NULL!");
        if (sfxIcon == null) Debug.LogError("SFX Icon is NULL!");

        // Ẩn panel settings khi bắt đầu
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Đăng ký các sự kiện click
        if (musicButton != null)
        {
            musicButton.onClick.RemoveAllListeners(); // Xóa listeners cũ
            musicButton.onClick.AddListener(ToggleMusic);
            Debug.Log("Music Button listener added");
        }

        if (sfxButton != null)
        {
            sfxButton.onClick.RemoveAllListeners(); // Xóa listeners cũ
            sfxButton.onClick.AddListener(ToggleSFX);
            Debug.Log("SFX Button listener added");
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseSettings);
        }

        // Load trạng thái từ MusicManager
        LoadSettings();
    }

    void LoadSettings()
    {
        Debug.Log("LoadSettings called");

        if (MusicManager.Instance == null)
        {
            Debug.LogWarning("MusicManager.Instance is NULL! Creating default settings.");
            // Sử dụng giá trị mặc định
            isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
            isSFXOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;
        }
        else
        {
            isMusicOn = MusicManager.Instance.IsMusicOn();
            isSFXOn = MusicManager.Instance.IsSFXOn();
            Debug.Log($"Loaded from MusicManager: Music={isMusicOn}, SFX={isSFXOn}");
        }

        // Cập nhật UI
        UpdateMusicIcon();
        UpdateSFXIcon();
    }

    public void OpenSettings()
    {
        Debug.Log("OpenSettings called");

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);

            // Cập nhật lại trạng thái khi mở
            LoadSettings();
        }
        else
        {
            Debug.LogError("Cannot open settings - panel is NULL!");
        }
    }

    public void CloseSettings()
    {
        Debug.Log("CloseSettings called");

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    void ToggleMusic()
    {
        Debug.Log("ToggleMusic called - Before: " + isMusicOn);

        isMusicOn = !isMusicOn;
        Debug.Log("ToggleMusic - After: " + isMusicOn);

        UpdateMusicIcon();

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ToggleMusic(isMusicOn);
            Debug.Log("Music toggled via MusicManager");
        }
        else
        {
            Debug.LogWarning("MusicManager.Instance is NULL!");
            // Lưu trực tiếp vào PlayerPrefs
            PlayerPrefs.SetInt("MusicOn", isMusicOn ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    void ToggleSFX()
    {
        Debug.Log("ToggleSFX called - Before: " + isSFXOn);

        isSFXOn = !isSFXOn;
        Debug.Log("ToggleSFX - After: " + isSFXOn);

        UpdateSFXIcon();

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ToggleSFX(isSFXOn);
            Debug.Log("SFX toggled via MusicManager");
        }
        else
        {
            Debug.LogWarning("MusicManager.Instance is NULL!");
            // Lưu trực tiếp vào PlayerPrefs
            PlayerPrefs.SetInt("SFXOn", isSFXOn ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    void UpdateMusicIcon()
    {
        if (musicIcon != null)
        {
            musicIcon.sprite = isMusicOn ? musicOnSprite : musicOffSprite;
            Debug.Log($"Music icon updated: {(isMusicOn ? "ON" : "OFF")} sprite");
        }
        else
        {
            Debug.LogError("Cannot update music icon - musicIcon is NULL!");
        }
    }

    void UpdateSFXIcon()
    {
        if (sfxIcon != null)
        {
            sfxIcon.sprite = isSFXOn ? sfxOnSprite : sfxOffSprite;
            Debug.Log($"SFX icon updated: {(isSFXOn ? "ON" : "OFF")} sprite");
        }
        else
        {
            Debug.LogError("Cannot update SFX icon - sfxIcon is NULL!");
        }
    }

    // Test function - có thể gọi từ Inspector hoặc button khác
    public void TestMusicToggle()
    {
        Debug.Log("TEST: Music Toggle");
        ToggleMusic();
    }

    public void TestSFXToggle()
    {
        Debug.Log("TEST: SFX Toggle");
        ToggleSFX();
    }
}
