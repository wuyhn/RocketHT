//using UnityEngine;
//using System.Collections;

//[RequireComponent(typeof(Rigidbody))]
//public class Movement : MonoBehaviour
//{
//    [Header("Thrust & Rotation")]
//    public float thrustStrength = 42000f;
//    public float rotationStrength = 400f;
//    public float flyDuration = 0.5f; // Thời gian bay hoặc di chuyển sau mỗi click
//    public float maxFallSpeed = 2f;

//    [Header("Audio & Particles")]
//    public AudioSource audioSource;
//    public AudioClip mainEngineSFX;
//    public ParticleSystem[] mainEngineParticles;

//    private Rigidbody rb;

//    private bool isFlying = false;
//    private bool moveLeft = false;
//    private bool moveRight = false;

//    void Start()
//    {
//        rb = GetComponent<Rigidbody>();
//        Physics.gravity = new Vector3(0, -4.5f, 0);

//        rb.linearDamping = 0.3f;
//        rb.angularDamping = 0.8f;
//        if (audioSource == null)
//            audioSource = GetComponent<AudioSource>();

//        if (mainEngineParticles == null || mainEngineParticles.Length == 0)
//            mainEngineParticles = GetComponentsInChildren<ParticleSystem>();

//        foreach (var ps in mainEngineParticles)
//            if (ps != null) ps.Stop();
//    }

//    void FixedUpdate()
//    {
//        HandleThrust();
//        HandleRotation();
//        LimitFallSpeed();
//    }

//    void HandleThrust()
//    {
//        if (isFlying)
//        {
//            Vector3 thrustDirection = Vector3.up + Vector3.forward * 1.5f; // bay chếch lên phía trước
//            rb.AddRelativeForce(thrustDirection.normalized * thrustStrength * Time.fixedDeltaTime, ForceMode.Force);

//            if (!audioSource.isPlaying && mainEngineSFX != null)
//                audioSource.PlayOneShot(mainEngineSFX);

//            foreach (var ps in mainEngineParticles)
//                if (!ps.isPlaying) ps.Play();
//        }
//        else
//        {
//            if (audioSource.isPlaying) audioSource.Stop();
//            foreach (var ps in mainEngineParticles)
//                if (ps.isPlaying) ps.Stop();
//        }
//    }

//    void HandleRotation()
//    {
//        float rotationThisFrame = 0f;
//        if (moveLeft) rotationThisFrame = rotationStrength;
//        if (moveRight) rotationThisFrame = -rotationStrength;

//        if (rotationThisFrame != 0f)
//        {
//            rb.freezeRotation = true;
//            transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
//            rb.freezeRotation = false;
//        }
//    }

//    void LimitFallSpeed()
//    {
//        // Giới hạn tốc độ rơi tối đa
//        if (rb.linearVelocity.y < -maxFallSpeed)
//        {
//            rb.linearVelocity = new Vector3(
//                rb.linearVelocity.x,
//                -maxFallSpeed,
//                rb.linearVelocity.z
//            );
//        }
//    }


//    // ================= OnClick Methods =================
//    public void Fly()
//    {
//        StartCoroutine(MoveForDuration("Fly"));
//    }

//    public void MoveLeft()
//    {
//        StartCoroutine(MoveForDuration("Left"));
//    }

//    public void MoveRight()
//    {
//        StartCoroutine(MoveForDuration("Right"));
//    }

//    private IEnumerator MoveForDuration(string action)
//    {
//        switch (action)
//        {
//            case "Fly":
//                isFlying = true;
//                yield return new WaitForSeconds(flyDuration);
//                isFlying = false;
//                break;
//            case "Left":
//                moveLeft = true;
//                yield return new WaitForSeconds(flyDuration);
//                moveLeft = false;
//                break;
//            case "Right":
//                moveRight = true;
//                yield return new WaitForSeconds(flyDuration);
//                moveRight = false;
//                break;
//        }
//    }
//}

using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [Header("Thrust & Rotation")]
    public float thrustStrength = 15f;
    public float rotationStrength = 4f;
    public float flyDuration = 0.01f; // Thời gian bay hoặc di chuyển sau mỗi click
    public float maxFallSpeed = 5f;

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
        Physics.gravity = new Vector3(0, -2.5f, 0);

        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.5f;
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (mainEngineParticles == null || mainEngineParticles.Length == 0)
            mainEngineParticles = GetComponentsInChildren<ParticleSystem>();

        foreach (var ps in mainEngineParticles)
            if (ps != null) ps.Stop();
    }

    void Update()
    {
        // CHỈ set mute, KHÔNG thay đổi volume
        if (audioSource != null && MusicManager.Instance != null)
        {
            bool sfxOn = MusicManager.Instance.IsSFXOn();
            audioSource.mute = !sfxOn;

            // Nếu tắt SFX và đang phát, dừng lại
            if (!sfxOn && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }

    void FixedUpdate()
    {
        HandleThrust();
        HandleRotation();
        LimitFallSpeed();
    }

    void HandleThrust()
    {
        if (isFlying)
        {
            Vector3 thrustDirection = Vector3.up * 0.12f; // giảm cực nhiều
            rb.AddRelativeForce(thrustDirection * thrustStrength * Time.fixedDeltaTime, ForceMode.Force);

            if (!audioSource.isPlaying && mainEngineSFX != null)
            {
                audioSource.PlayOneShot(mainEngineSFX);
            }

            foreach (var ps in mainEngineParticles)
                if (!ps.isPlaying) ps.Play();
        }
        else
        {
            if (audioSource.isPlaying) audioSource.Stop();
            foreach (var ps in mainEngineParticles)
                if (ps.isPlaying) ps.Stop();
        }
    }

    void HandleRotation()
    {
        //float rotationThisFrame = 0f;
        //if (moveLeft) rotationThisFrame = rotationStrength;
        //if (moveRight) rotationThisFrame = -rotationStrength;
        float targetZ = transform.eulerAngles.z; // giữ góc hiện tại
        if (moveLeft) targetZ += 5f;    // nghiêng trái
        if (moveRight) targetZ -= 5f;   // nghiêng phải

        Vector3 newRotation = transform.eulerAngles;
        newRotation.z = Mathf.LerpAngle(newRotation.z, targetZ, Time.fixedDeltaTime * 5f);
        transform.eulerAngles = newRotation;

        //if (rotationThisFrame != 0f)
        //{
        //    rb.freezeRotation = true;
        //    transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        //    rb.freezeRotation = false;
        //}
    }

    void LimitFallSpeed()
    {
        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                -maxFallSpeed,
                rb.linearVelocity.z
            );
        }
    }

    public void Fly()
    {
        StartCoroutine(MoveForDuration("Fly"));
    }

    public void MoveLeft()
    {
        StartCoroutine(MoveForDuration("Left"));
    }

    public void MoveRight()
    {
        StartCoroutine(MoveForDuration("Right"));
    }

    private IEnumerator MoveForDuration(string action)
    {
        switch (action)
        {
            case "Fly":
                isFlying = true;
                yield return new WaitForSeconds(flyDuration);
                isFlying = false;
                break;
            case "Left":
                moveLeft = true;
                yield return new WaitForSeconds(flyDuration);
                moveLeft = false;
                break;
            case "Right":
                moveRight = true;
                yield return new WaitForSeconds(flyDuration);
                moveRight = false;
                break;
        }
    }
}