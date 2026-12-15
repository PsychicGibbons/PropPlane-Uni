using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    InputAction roll;
    InputAction pitch;
    InputAction yaw;
    InputAction thrust;
    InputAction shootGun;
    InputAction shootMissile;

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
    void Start()
    {
        levelManager = FindAnyObjectByType<LevelManagerScript>();
        // Get InputAction references from Project-wide input actions.
        if (InputSystem.actions)
        {
            roll = InputSystem.actions.FindAction("Roll"); //this method of setting up input actions from the project wide ones was sourced at https://docs.unity3d.com/Packages/com.unity.inputsystem@1.10/api/UnityEngine.InputSystem.InputSystem.html
            pitch = InputSystem.actions.FindAction("Pitch");
            yaw = InputSystem.actions.FindAction("Yaw");
            thrust = InputSystem.actions.FindAction("Thrust");
            shootGun = InputSystem.actions.FindAction("Shoot Gun");
            shootMissile = InputSystem.actions.FindAction("Shoot Missile");
        }
        roll.Enable();
        pitch.Enable();
        yaw.Enable();
        thrust.Enable();
        shootGun.Enable();
        shootMissile.Enable();

        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate(){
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
        if (shootGun.IsPressed() && shotDelay <= 0)
        {
            shotDelay = 0.2f;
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
        }
    }
}
