//using System;
//using UnityEngine;
//using UnityEngine.InputSystem;
//using UnityEngine.SceneManagement;

//public class CollisionHandler : MonoBehaviour
//{   
//    [SerializeField] float levelLoadDelay = 2f;
//    [SerializeField] AudioClip successSFX;
//    [SerializeField] AudioClip crashSFX;
//    [SerializeField] ParticleSystem successParticles;
//    [SerializeField] ParticleSystem crashParticles;

//    AudioSource audioSource;

//    bool isControllable = true;
//    bool isCollidable = true;

//    private void Start() 
//    {
//        audioSource = GetComponent<AudioSource>();
//    }

//    private void Update() 
//    {
//        RespondToDebugKeys();        
//    }

//    void RespondToDebugKeys()
//    {

//        //if (Keyboard.current.lKey.wasPressedThisFrame)
//        //{
//        //    LoadNextLevel();
//        //}
//        //else if (Keyboard.current.cKey.wasPressedThisFrame)
//        //{
//        //    isCollidable = !isCollidable;
//        //}

//        // tu code
//        if (Keyboard.current.lKey.wasPressedThisFrame)
//        {
//            // ✅ gọi qua GameSession
//            if (GameSession.Instance != null)
//                GameSession.Instance.LoadNextLevel();
//        }
//        else if (Keyboard.current.cKey.wasPressedThisFrame)
//        {
//            isCollidable = !isCollidable;
//        }
//    }

//    private void OnCollisionEnter(Collision other) 
//    {
//        if (!isControllable || !isCollidable) { return; }

//        switch (other.gameObject.tag)
//        {
//            case "Friendly":
//                Debug.Log("Everything is looking good!");
//                break;
//            case "Finish":
//                StartSuccessSequence();
//                break;
//            default:
//                StartCrashSequence();
//                break;
//        }
//    }

//    void StartSuccessSequence()
//    {
//        isControllable = false;
//        audioSource.Stop();
//        audioSource.PlayOneShot(successSFX);
//        successParticles.Play();
//        GetComponent<Movement>().enabled = false;
//        //Invoke("LoadNextLevel", levelLoadDelay);
//        Invoke(nameof(HandleLevelWin), levelLoadDelay);
//    }

//    // tu code
//    void HandleLevelWin()
//    {
//        GameSession.Instance.LoadNextLevel();
//    }

//    void StartCrashSequence()
//    {
//        isControllable = false;
//        audioSource.Stop();
//        audioSource.PlayOneShot(crashSFX);
//        crashParticles.Play();
//        GetComponent<Movement>().enabled = false;
//        //Invoke("ReloadLevel", levelLoadDelay); 
//        // tu code
//        Invoke(nameof(HandlePlayerDeath), levelLoadDelay);
//    }

//    void HandlePlayerDeath()
//    {
//        if(GameSession.Instance != null)
//            GameSession.Instance.PlayerDied();
//    }

//    //void LoadNextLevel()
//    //{
//    //    int currentScene = SceneManager.GetActiveScene().buildIndex;
//    //    int nextScene = currentScene + 1;

//    //    //if (nextScene == SceneManager.sceneCountInBuildSettings)
//    //    //{
//    //    //    nextScene = 0;
//    //    //}

//    //    //SceneManager.LoadScene(nextScene);

//    //    // tu code

//    //    if (nextScene >= UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
//    //        nextScene = 0;

//    //    UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
//    //}

//    // ban dau 
//    //void ReloadLevel()
//    //{
//    //    int currentScene = SceneManager.GetActiveScene().buildIndex;
//    //    SceneManager.LoadScene(currentScene);
//    //}

//}
//using UnityEngine;

//public class CollisionHandler : MonoBehaviour
//{
//    [Header("Settings")]
//    [SerializeField] float levelLoadDelay = 2f;

//    [Header("Audio")]
//    [SerializeField] AudioClip successSFX;
//    [SerializeField] AudioClip crashSFX;

//    [Header("Particles")]
//    [SerializeField] ParticleSystem successParticles;
//    [SerializeField] ParticleSystem crashParticles;

//    private AudioSource audioSource;
//    private bool isControllable = true;
//    private bool isCollidable = true;

//    private void Start()
//    {
//        audioSource = GetComponent<AudioSource>();
//        if (audioSource == null)
//        {
//            audioSource = gameObject.AddComponent<AudioSource>();
//        }

//        // Không loop cho âm thanh va chạm / finish
//        audioSource.loop = false;
//    }

//    private void Update()
//    {
//        // debug keys có thể thêm nếu muốn
//    }

//    private void OnCollisionEnter(Collision other)
//    {
//        if (!isControllable || !isCollidable) return;

//        switch (other.gameObject.tag)
//        {
//            case "Friendly":
//                Debug.Log("Friendly hit - nothing happens.");
//                break;
//            case "Finish":
//                StartSuccessSequence();
//                break;
//            default:
//                StartCrashSequence();
//                break;
//        }
//    }

//    private void StartSuccessSequence()
//    {
//        isControllable = false;

//        // dừng Movement
//        Movement movement = GetComponent<Movement>();
//        if (movement != null) movement.enabled = false;

//        // particle
//        if (successParticles != null) successParticles.Play();

//        // audio
//        if (successSFX != null)
//        {
//            audioSource.PlayOneShot(successSFX, 1f); // volume = 1
//        }

//        // load level tiếp theo
//        Invoke(nameof(HandleLevelWin), levelLoadDelay);
//    }

//    private void HandleLevelWin()
//    {
//        if (GameSession.Instance != null)
//        {
//            GameSession.Instance.LoadNextLevel();
//        }
//    }

//    private void StartCrashSequence()
//    {
//        isControllable = false;

//        // dừng Movement
//        Movement movement = GetComponent<Movement>();
//        if (movement != null) movement.enabled = false;

//        // particle
//        if (crashParticles != null) crashParticles.Play();

//        // audio
//        if (crashSFX != null)
//        {
//            audioSource.PlayOneShot(crashSFX, 1f);
//        }

//        // reload level / xử lý chết
//        Invoke(nameof(HandlePlayerDeath), levelLoadDelay);
//    }

//    private void HandlePlayerDeath()
//    {
//        if (GameSession.Instance != null)
//        {
//            GameSession.Instance.PlayerDied();
//        }
//    }
//}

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
        if (successSFX != null) audioSource.PlayOneShot(successSFX);
        if (successParticles != null) successParticles.Play();
        GetComponent<Movement>().enabled = false;

        Invoke(nameof(HandleLevelWin), levelLoadDelay);
    }

    void HandleLevelWin()
    {
        if (GameSession.Instance != null)
            GameSession.Instance.LoadNextLevel();
    }

    void StartCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();
        if (crashSFX != null) audioSource.PlayOneShot(crashSFX);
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
