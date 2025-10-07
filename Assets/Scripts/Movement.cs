
//using UnityEngine;

//public class Movement : MonoBehaviour
//{
//    [Header("Movement Settings")]
//    [SerializeField] float thrustStrength = 3000f;
//    [SerializeField] float rotationStrength = 190f;

//    [Header("Audio & Particles")]
//    [SerializeField] AudioSource thrustAudioSource;
//    [SerializeField] AudioClip mainEngineSFX;
//    [SerializeField] ParticleSystem[] mainEngineParticles;

//    Rigidbody rb;

//    // Biến điều khiển từ button mobile
//    private bool isThrusting = false;
//    private float rotationInput = 0f;

//    private void Start()
//    {
//        rb = GetComponent<Rigidbody>();
//    }

//    private void FixedUpdate()
//    {
//        ProcessThrust();
//        ProcessRotation();
//    }

//    private void ProcessThrust()
//    {
//        if (isThrusting)
//            StartThrusting();
//        else
//            StopThrusting();
//    }

//    private void StartThrusting()
//    {
//        rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

//        // Chỉ phát âm thanh nếu SFX đang bật
//        if (MusicManager.Instance != null && MusicManager.Instance.IsSFXOn())
//        {
//            if (!thrustAudioSource.isPlaying)
//                thrustAudioSource.PlayOneShot(mainEngineSFX);
//        }

//        foreach (ParticleSystem ps in mainEngineParticles)
//        {
//            if (!ps.isPlaying)
//                ps.Play();
//        }
//    }

//    private void StopThrusting()
//    {
//        thrustAudioSource.Stop();
//        foreach (ParticleSystem ps in mainEngineParticles)
//            ps.Stop();
//    }

//    private void ProcessRotation()
//    {
//        if (rotationInput < 0)
//            ApplyRotation(rotationStrength);
//        else if (rotationInput > 0)
//            ApplyRotation(-rotationStrength);
//    }

//    private void ApplyRotation(float rotationThisFrame)
//    {
//        rb.freezeRotation = true;
//        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
//        rb.freezeRotation = false;
//    }

//    // ===== CÁC HÀM GỌI TỪ BUTTON UI (MOBILE) =====

//    public void OnFlyButtonDown()
//    {
//        isThrusting = true;
//        Debug.Log("FLY Button Pressed");
//    }

//    public void OnFlyButtonUp()
//    {
//        isThrusting = false;
//        Debug.Log("FLY Button Released");
//    }

//    public void OnLeftButtonDown()
//    {
//        rotationInput = 1f;
//        Debug.Log("LEFT Button Pressed");
//    }

//    public void OnLeftButtonUp()
//    {
//        rotationInput = 0f;
//        Debug.Log("LEFT Button Released");
//    }

//    public void OnRightButtonDown()
//    {
//        rotationInput = -1f;
//        Debug.Log("RIGHT Button Pressed");
//    }

//    public void OnRightButtonUp()
//    {
//        rotationInput = 0f;
//        Debug.Log("RIGHT Button Released");
//    }
//}

//using Mono.Cecil.Cil;
//using UnityEngine;

//public class Movement : MonoBehaviour
//{
//    [Header("Thrust & Rotation")]
//    public float thrustStrength = 100f;
//    public float rotationStrength = 100f;

//    [Header("Audio & Particles")]
//    public AudioSource audioSource;
//    public AudioClip mainEngineSFX;
//    public ParticleSystem[] mainEngineParticles;

//    private Rigidbody rb;

//    // trạng thái input
//    private bool isFlying = false;
//    private bool moveLeft = false;
//    private bool moveRight = false;

//    void Start()
//    {
//        rb = GetComponent<Rigidbody>();
//        if (audioSource == null)
//            audioSource = GetComponent<AudioSource>();
//    }


//    void FixedUpdate()
//    {
//        HandleThrust();
//        HandleRotation();
//    }

//    private void HandleThrust()
//    {
//        if (isFlying)
//        {
//            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

//            // Audio liên tục
//            if (audioSource != null && mainEngineSFX != null)
//            {
//                if (!audioSource.isPlaying)
//                {
//                    audioSource.clip = mainEngineSFX;
//                    audioSource.loop = true;
//                    audioSource.Play();
//                }
//            }

//            // Particle
//            foreach (ParticleSystem ps in mainEngineParticles)
//            {
//                if (!ps.isPlaying) ps.Play();
//            }
//        }
//        else
//        {
//            // Stop audio + particle
//            if (audioSource != null && audioSource.isPlaying)
//                audioSource.Stop();

//            foreach (ParticleSystem ps in mainEngineParticles)
//            {
//                if (ps.isPlaying) ps.Stop();
//            }
//        }
//    }

//    private void HandleRotation()
//    {
//        if (moveLeft) ApplyRotation(rotationStrength);
//        else if (moveRight) ApplyRotation(-rotationStrength);
//    }

//    void ApplyRotation(float rotationThisFrame)
//    {
//        rb.freezeRotation = true;
//        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
//        rb.freezeRotation = false;
//    }

//    // ----- FUNCTIONS DÙNG CHO EVENTTRIGGER BUTTON -----

//    // Fly
//    public void OnFlyButtonDown() { isFlying = true; }
//    public void OnFlyButtonUp() { isFlying = false; }

//    // Left
//    public void OnLeftButtonDown() { moveLeft = true; }
//    public void OnLeftButtonUp() { moveLeft = false; }

//    // Right
//    public void OnRightButtonDown() { moveRight = true; }
//    public void OnRightButtonUp() { moveRight = false; }
//}


//using UnityEngine;

//[RequireComponent(typeof(Rigidbody))]
//public class Movement : MonoBehaviour
//{
//    [Header("Thrust & Rotation")]
//    public float thrustStrength = 100f;
//    public float rotationStrength = 100f;

//    [Header("Audio & Particles")]
//    public AudioSource audioSource;
//    public AudioClip mainEngineSFX;
//    public ParticleSystem[] mainEngineParticles;

//    private Rigidbody rb;

//    // trạng thái input
//    private bool isFlying = false;
//    private bool moveLeft = false;
//    private bool moveRight = false;

//    private void Start()
//    {
//        rb = GetComponent<Rigidbody>();
//        if (audioSource == null)
//            audioSource = GetComponent<AudioSource>();
//    }

//    private void FixedUpdate()
//    {
//        HandleMovement();
//    }

//    private void HandleMovement()
//    {
//        // Bay lên
//        if (isFlying)
//        {
//            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

//            // âm thanh
//            if (!audioSource.isPlaying && mainEngineSFX != null)
//                audioSource.PlayOneShot(mainEngineSFX);

//            // particle
//            foreach (ParticleSystem ps in mainEngineParticles)
//            {
//                if (!ps.isPlaying)
//                    ps.Play();
//            }
//        }
//        else
//        {
//            if (audioSource.isPlaying) audioSource.Stop();

//            foreach (ParticleSystem ps in mainEngineParticles)
//                ps.Stop();
//        }

//        // Quay trái / phải
//        if (moveLeft)
//            ApplyRotation(rotationStrength);  // quay trái
//        else if (moveRight)
//            ApplyRotation(-rotationStrength); // quay phải
//    }

//    private void ApplyRotation(float rotationThisFrame)
//    {
//        rb.freezeRotation = true;
//        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
//        rb.freezeRotation = false;
//    }

//    // ----- FUNCTIONS DÙNG CHO UI BUTTON -----
//    public void OnFlyButtonDown() { isFlying = true; }
//    public void OnFlyButtonUp() { isFlying = false; }

//    public void OnLeftButtonDown() { moveLeft = true; }
//    public void OnLeftButtonUp() { moveLeft = false; }

//    public void OnRightButtonDown() { moveRight = true; }
//    public void OnRightButtonUp() { moveRight = false; }
//}

//}
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [Header("Thrust & Rotation")]
    public float thrustStrength = 1000f;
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
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

            if (!audioSource.isPlaying && mainEngineSFX != null)
                audioSource.PlayOneShot(mainEngineSFX);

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
        float rotationThisFrame = 0f;

        if (moveLeft) rotationThisFrame = rotationStrength;
        if (moveRight) rotationThisFrame = -rotationStrength;

        if (rotationThisFrame != 0f)
        {
            rb.freezeRotation = true;
            transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
            rb.freezeRotation = false;
        }
    }

    // ===== EventTrigger Functions =====
    public void OnFlyButtonDown() => isFlying = true;
    public void OnFlyButtonUp() => isFlying = false;

    public void OnLeftButtonDown() => moveLeft = true;
    public void OnLeftButtonUp() => moveLeft = false;

    public void OnRightButtonDown() => moveRight = true;
    public void OnRightButtonUp() => moveRight = false;
}
