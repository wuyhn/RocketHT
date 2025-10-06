using System;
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
    }
    
    private void Update() 
    {
        RespondToDebugKeys();        
    }

    void RespondToDebugKeys()
    {

        //if (Keyboard.current.lKey.wasPressedThisFrame)
        //{
        //    LoadNextLevel();
        //}
        //else if (Keyboard.current.cKey.wasPressedThisFrame)
        //{
        //    isCollidable = !isCollidable;
        //}

        // tu code
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            // ✅ gọi qua GameSession
            if (GameSession.Instance != null)
                GameSession.Instance.LoadNextLevel();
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
        audioSource.PlayOneShot(successSFX);
        successParticles.Play();
        GetComponent<Movement>().enabled = false;
        //Invoke("LoadNextLevel", levelLoadDelay);
        Invoke(nameof(HandleLevelWin), levelLoadDelay);
    }

    // tu code
    void HandleLevelWin()
    {
        GameSession.Instance.LoadNextLevel();
    }

    void StartCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSFX);
        crashParticles.Play();
        GetComponent<Movement>().enabled = false;
        //Invoke("ReloadLevel", levelLoadDelay); 
        // tu code
        Invoke(nameof(HandlePlayerDeath), levelLoadDelay);
    }

    void HandlePlayerDeath()
    {
        if(GameSession.Instance != null)
            GameSession.Instance.PlayerDied();
    }

    //void LoadNextLevel()
    //{
    //    int currentScene = SceneManager.GetActiveScene().buildIndex;
    //    int nextScene = currentScene + 1;

    //    //if (nextScene == SceneManager.sceneCountInBuildSettings)
    //    //{
    //    //    nextScene = 0;
    //    //}

    //    //SceneManager.LoadScene(nextScene);

    //    // tu code

    //    if (nextScene >= UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
    //        nextScene = 0;

    //    UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
    //}

    // ban dau 
    //void ReloadLevel()
    //{
    //    int currentScene = SceneManager.GetActiveScene().buildIndex;
    //    SceneManager.LoadScene(currentScene);
    //}

}
