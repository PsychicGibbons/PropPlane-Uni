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

    float minSpeed = 40f; //in 10s of mph
    float maxSpeed = 240f;
    float currentSpeed = 400f;
    float dragCoef = 1f; //this amount will start at 1 and approach 0, as you get to max spped, this will be multiplied by accel to slow rate of acceleration over time
    float accel = 0.5f;

    void Start()
    {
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
        rb.linearVelocity = transform.forward * 400f;
    }

    void FixedUpdate(){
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
    }
}
