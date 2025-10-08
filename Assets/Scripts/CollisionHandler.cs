using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip successSFX;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;

    AudioSource audioSource;
    bool isControllable = true;
    bool isCollidable = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateAudioState();
    }

    private void Update()
    {
        RespondToDebugKeys();
        UpdateAudioState();
    }

    void UpdateAudioState()
    {
        if (audioSource != null && MusicManager.Instance != null)
        {
            // Set volume từ MusicManager
            audioSource.volume = MusicManager.Instance.GetSFXVolume();

            // Set mute state
            audioSource.mute = !MusicManager.Instance.IsSFXOn();
        }
    }

    void RespondToDebugKeys()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            if (GameSession.Instance != null)
                GameSession.Instance.LevelCompleted(); // <-- dùng method có sẵn
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable || !isCollidable) { return; }

        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Everything is looking good!");
                break;
            case "Finish":
                StartSuccessSequence();
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    void StartSuccessSequence()
    {
        isControllable = false;
        audioSource.Stop();

        // Play success SFX nếu có và SFX đang bật
        if (successSFX != null && MusicManager.Instance != null && MusicManager.Instance.IsSFXOn())
        {
            audioSource.PlayOneShot(successSFX);
        }

        if (successParticles != null) successParticles.Play();

        GetComponent<Movement>().enabled = false;
        Invoke(nameof(HandleLevelWin), levelLoadDelay);
    }

    void HandleLevelWin()
    {
        if (GameSession.Instance != null)
            GameSession.Instance.LevelCompleted(); // Sửa từ LoadNextLevel() thành LevelCompleted()
    }

    void StartCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();

        // Play crash SFX nếu có và SFX đang bật
        if (crashSFX != null && MusicManager.Instance != null && MusicManager.Instance.IsSFXOn())
        {
            audioSource.PlayOneShot(crashSFX);
        }

        if (crashParticles != null) crashParticles.Play();

        GetComponent<Movement>().enabled = false;
        Invoke(nameof(HandlePlayerDeath), levelLoadDelay);
    }

    void HandlePlayerDeath()
    {
        if (GameSession.Instance != null)
        {
            GameSession.Instance.PlayerDied();
        }
    }
}
