using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [Header("Thrust & Rotation")]
    public float thrustStrength = 100000f; // Phải rất lớn khi dùng Time.fixedDeltaTime
    public float rotationStrength = 200f;

    [Header("Audio & Particles")]
    public AudioSource audioSource;
    public AudioClip mainEngineSFX;
    public ParticleSystem[] mainEngineParticles;

    private Rigidbody rb;

    private bool isFlying = false;
    private bool moveLeft = false;
    private bool moveRight = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        Debug.Log("Movement Start - Rigidbody found: " + (rb != null));
    }

    void FixedUpdate()
    {
        HandleThrust();
        HandleRotation();
    }

    void HandleThrust()
    {
        if (isFlying)
        {
            Debug.Log("Flying! Adding force...");

            // ✅ Bay theo hướng rocket đang chỉ + Time.fixedDeltaTime
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

            // Kiểm tra SFX có bật không trước khi phát âm thanh
            if (MusicManager.Instance != null && MusicManager.Instance.IsSFXOn())
            {
                if (!audioSource.isPlaying && mainEngineSFX != null)
                {
                    audioSource.clip = mainEngineSFX;
                    audioSource.loop = true;
                    audioSource.volume = MusicManager.Instance.GetSFXVolume();
                    audioSource.Play();
                }
            }
            else
            {
                if (audioSource.isPlaying)
                    audioSource.Stop();
            }

            // Particle effects
            foreach (var ps in mainEngineParticles)
            {
                if (!ps.isPlaying) ps.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying) audioSource.Stop();
            foreach (var ps in mainEngineParticles) ps.Stop();
        }
    }

    void HandleRotation()
    {
        if (moveLeft)
        {
            Debug.Log("Rotating LEFT");
            rb.freezeRotation = true; // Tạm khóa rotation của physics
            transform.Rotate(Vector3.forward * rotationStrength * Time.fixedDeltaTime);
            rb.freezeRotation = false; // Mở khóa lại
        }
        else if (moveRight)
        {
            Debug.Log("Rotating RIGHT");
            rb.freezeRotation = true;
            transform.Rotate(Vector3.forward * -rotationStrength * Time.fixedDeltaTime);
            rb.freezeRotation = false;
        }
    }

    // ===== EventTrigger Functions =====
    public void OnFlyButtonDown()
    {
        isFlying = true;
        Debug.Log("OnFlyButtonDown called - isFlying = true");
    }

    public void OnFlyButtonUp()
    {
        isFlying = false;
        Debug.Log("OnFlyButtonUp called - isFlying = false");
    }

    public void OnLeftButtonDown()
    {
        moveLeft = true;
        Debug.Log("OnLeftButtonDown called - moveLeft = true");
    }

    public void OnLeftButtonUp()
    {
        moveLeft = false;
        Debug.Log("OnLeftButtonUp called - moveLeft = false");
    }

    public void OnRightButtonDown()
    {
        moveRight = true;
        Debug.Log("OnRightButtonDown called - moveRight = true");
    }

    public void OnRightButtonUp()
    {
        moveRight = false;
        Debug.Log("OnRightButtonUp called - moveRight = false");
    }
}