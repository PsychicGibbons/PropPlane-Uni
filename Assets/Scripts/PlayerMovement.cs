using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    InputAction roll;
    InputAction pitch;
    InputAction yaw;
    InputAction thrust;
    InputAction shootGun;
    InputAction shootMissile;
    InputAction restart;
    InputAction toggleRadio;

    private float minSpeed = 30f;
    private float maxSpeed = 100f;
    private float currentSpeed;
    private float dragCoef = 1f; //this amount will start at 1 and approach 0, as you get to max spped, this will be multiplied by accel to slow rate of acceleration over time
    private float accel = 1f; //amount to increase speed by per frame (multiply by drag coef and thrust and whatnot)
    private float decellRate = 0.5f;

    private float rollRate = 120f; //these will be multiplied by Time.deltaTime 
    private float pitchRate = 90f;
    private float yawRate = 45f;

    private float shotDelay = 0f;
    private float missileDelay = 0f;

    public GameObject bullet;
    public GameObject missile;
    public Transform bulletSpawnPoint;
    public Transform missileSpawnPoint;

    private LevelManagerScript levelManager;
    Vector3 posLastFrame = new Vector3(0,0,0);
    [SerializeField] private GameObject PlayerDeathParticleSystem;

    private AudioSource engineAudio;
    private float minPitch = 0.5f;
    private float maxPitch = 1.5f;
    private float targetPitch;
    private AudioSource gunAudio;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioSource radio;

    private MeshRenderer meshRenderer;

    void Start()
    {
        levelManager = FindAnyObjectByType<LevelManagerScript>();
        engineAudio = GetComponent<AudioSource>();
        gunAudio = bulletSpawnPoint.GetComponent<AudioSource>();
        meshRenderer = GetComponent<MeshRenderer>();
        // Get InputAction references from Project-wide input actions.
        if (InputSystem.actions)
        {
            roll = InputSystem.actions.FindAction("Roll"); //this method of setting up input actions from the project wide ones was sourced at https://docs.unity3d.com/Packages/com.unity.inputsystem@1.10/api/UnityEngine.InputSystem.InputSystem.html
            pitch = InputSystem.actions.FindAction("Pitch");
            yaw = InputSystem.actions.FindAction("Yaw");
            thrust = InputSystem.actions.FindAction("Thrust");
            shootGun = InputSystem.actions.FindAction("Shoot Gun");
            shootMissile = InputSystem.actions.FindAction("Shoot Missile");
            restart = InputSystem.actions.FindAction("Restart");
            toggleRadio = InputSystem.actions.FindAction("Radio");
            
        }
        roll.Enable();
        pitch.Enable();
        yaw.Enable();
        thrust.Enable();
        shootGun.Enable();
        shootMissile.Enable();
        toggleRadio.Enable();

        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate(){
        if (restart.IsPressed())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        currentSpeed = rb.linearVelocity.magnitude; //improve efficiency slightly so calculation doesnt have to run multiple times a frame
        dragCoef = 1-((currentSpeed-minSpeed)/(maxSpeed-minSpeed)); //should be 1 at 40 and 0 at 240
        /*
        if (roll.ReadValue<float>() != 0){
            Debug.Log("Rolling");
        }
        if (pitch.ReadValue<float>() != 0)
        {
            Debug.Log("Pitching");
        }
        if (yaw.ReadValue<float>() != 0)
        {
            Debug.Log("Yawing");
        }
        if (thrust.ReadValue<float>() != 0)
        {
            Debug.Log("Thrusting " + thrust.ReadValue<float>()*100 + "%");
        }
        if (shootGun.IsPressed())
        {
            Debug.Log("Shooting Gun");
        }
        if (shootMissile.IsPressed())
        {
            Debug.Log("Shooting Missiles");
        }
        */
        Accelerate();
        RotatePlane();
        ShootWeapons();
        SpeedLogic();
        EngineAudioControl();
        
    }
    void Update()
    {
        RadioControl();
    }

    private void Accelerate()
    {
        if (thrust.ReadValue<float>() >= 0.05 && currentSpeed <= maxSpeed) //min 0.05 so if controller trigger has "drift" it wont accelerate
        {
            rb.linearVelocity += accel*dragCoef*thrust.ReadValue<float>() * transform.forward;
        }
        else if (currentSpeed >= minSpeed)
        {
            rb.linearVelocity -= decellRate*transform.forward;
        }
    }

    private void RotatePlane()
    {
        transform.Rotate(pitchRate*-pitch.ReadValue<float>()*Time.deltaTime,yawRate*yaw.ReadValue<float>()*Time.deltaTime,rollRate*-roll.ReadValue<float>()*Time.deltaTime, Space.Self); //rotate based on pitch roll and yaw inputs
    }

    private void ShootWeapons() 
    {
        if (shootGun.IsPressed() && shotDelay <= 0) //shot delay set to what delay should be (magic number ew) and is decreased in update
        {
            shotDelay = 0.2f;
            gunAudio.Play(); //make gunshot sound
            Instantiate(bullet, bulletSpawnPoint.position, transform.rotation);
        }
        if (shootMissile.IsPressed() && missileDelay <= 0)
        {
            missileDelay = 1f;
            Instantiate(missile, missileSpawnPoint.position, transform.rotation);
        }
    }

    private void SpeedLogic()
    {
        currentSpeed = rb.linearVelocity.magnitude; //improve efficiency slightly so calculation doesnt have to run multiple times a frame
        dragCoef = 1-((currentSpeed-minSpeed)/(maxSpeed-minSpeed)); //should be 1 at 40 and 0 at 240
        Vector3 dirOfMovement = transform.position - posLastFrame;
        currentSpeed = Mathf.Clamp(currentSpeed, minSpeed, maxSpeed);
        rb.linearVelocity = (currentSpeed*transform.forward*0.5f)+(currentSpeed*dirOfMovement.normalized*0.5f); //this line is so that speed is bled on sharp turnsss
        posLastFrame = transform.position;
        shotDelay-=Time.deltaTime;
        missileDelay-=Time.deltaTime;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Finish"))
        {
            levelManager.finished = true;
            Destroy(gameObject);
        }
        else if (other.CompareTag("Terrain") || other.CompareTag("Wall"))
        {
            engineAudio.clip = explosionClip;
            engineAudio.loop = false;
            engineAudio.Play();
            Debug.Log("Dying");
            Instantiate(PlayerDeathParticleSystem, transform.position, quaternion.identity);
            levelManager.Death();
            rb.isKinematic = true;
            meshRenderer.enabled = false;
        }
    }

    private void EngineAudioControl()
    {
        targetPitch = minPitch + thrust.ReadValue<float>();
        targetPitch = Mathf.Clamp(targetPitch,minPitch,maxPitch);
        engineAudio.pitch = Mathf.Lerp(engineAudio.pitch, targetPitch, 1*Time.deltaTime);
    }

    private void RadioControl()
    {
        if (toggleRadio.WasPerformedThisDynamicUpdate())
        {
            if (radio.volume == 0)
            {
                radio.volume = 1;
            }
            else
            {
                radio.volume = 0;
            }
        }
    }
}
