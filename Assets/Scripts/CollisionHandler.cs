using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] AudioClip successSFX;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;
    [SerializeField] float levelLoadDelay = 2f;

    AudioSource audioSource;
    bool isControllable = true;
    bool isCollidable = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable || !isCollidable) return;

        switch (other.gameObject.tag)
        {
            case "Friendly":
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
            GameSession.Instance.PlayerDied();
    }
}