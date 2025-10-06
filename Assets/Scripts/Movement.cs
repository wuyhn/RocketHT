using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{   
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength = 100f;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] AudioClip mainEngineSFX;
    //[SerializeField] ParticleSystem mainEngineParticles;
    [SerializeField] ParticleSystem[] mainEngineParticles; // sửa theo chat 
    //[SerializeField] ParticleSystem rightThrustParticles;
    //[SerializeField] ParticleSystem leftThrustParticles;

    Rigidbody rb;
    AudioSource audioSource;

    private void Start() 
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();    
    }

    private void OnEnable() 
    {
        thrust.Enable(); 
        rotation.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    private void StartThrusting()
    {
        //rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
        //if (!audioSource.isPlaying)
        //{
        //    audioSource.PlayOneShot(mainEngineSFX);
        //}
        //if (!mainEngineParticles.isPlaying)
        //{
        //    mainEngineParticles.Play();
        //}
        // tu code
        rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngineSFX);
        }

        foreach (ParticleSystem ps in mainEngineParticles)
        {
            if (!ps.isPlaying)
            {
                ps.Play();
            }
        }
    }

    private void StopThrusting()
    {
        //audioSource.Stop();
        //mainEngineParticles.Stop();

        // tu code
        audioSource.Stop();

        // 🚀 Tắt tất cả exhaust
        foreach (ParticleSystem ps in mainEngineParticles)
        {
            ps.Stop();
        }
    }

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if(rotationInput < 0)
        {
            RotateRight();
        }
        else if(rotationInput > 0)
        {
            RotateLeft();
        }
        else
        {
            StopRotating();
        }
    }

    private void RotateRight()
    {
        ApplyRotation(rotationStrength);
        //if (!rightThrustParticles.isPlaying)
        //{
        //    leftThrustParticles.Stop();
        //    rightThrustParticles.Play();
        //}
    }

    private void RotateLeft()
    {
        ApplyRotation(-rotationStrength);
        //if (!leftThrustParticles.isPlaying)
        //{
        //    rightThrustParticles.Stop();
        //    leftThrustParticles.Play();
        //}
    }

    private void StopRotating()
    {
        // nguyên bản
        //rightThrustParticles.Stop();
        //leftThrustParticles.Stop();
    }

    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }
}
