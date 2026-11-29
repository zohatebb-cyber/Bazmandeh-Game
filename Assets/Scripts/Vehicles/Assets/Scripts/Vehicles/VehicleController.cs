
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    public enum VehicleType
    {
        Car,
        Motorcycle,
        Motorboat,
        Ship,
        Helicopter
    }

    [Header("Vehicle")]
    public VehicleType vehicleType;
    public float acceleration = 15f;
    public float maxSpeed = 35f;
    public float steeringSpeed = 65f;
    public float brakePower = 20f;

    [Header("Helicopter")]
    public float liftPower = 18f;

    [Header("Physics")]
    public float dragOnGround = 0.5f;
    public float dragInWater = 2f;
    public float airDrag = 0.2f;

    private Rigidbody rb;
    private float throttle;
    private float steering;
    private float verticalInput;
    private bool braking;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = vehicleType == VehicleType.Ship
            ? 5000f : 1200f;
    }

    void FixedUpdate()
    {
        switch (vehicleType)
        {
            case VehicleType.Car:
            case VehicleType.Motorcycle:
                DriveLand();
                break;

            case VehicleType.Motorboat:
            case VehicleType.Ship:
                DriveWater();
                break;

            case VehicleType.Helicopter:
                FlyHelicopter();
                break;
        }

        if (braking)
            rb.linearVelocity *= 0.97f;
    }

    void DriveLand()
    {
        rb.AddForce(
            transform.forward * throttle * acceleration,
            ForceMode.Acceleration);

        float turn = steering * steeringSpeed *
            Time.fixedDeltaTime;

        if (rb.linearVelocity.magnitude > 1f)
            rb.MoveRotation(
                rb.rotation * Quaternion.Euler(0, turn, 0));

        rb.linearDamping = dragOnGround;

        LimitSpeed();
    }

    void DriveWater()
    {
        rb.AddForce(
            transform.forward * throttle * acceleration,
            ForceMode.Acceleration);

        float turn = steering * steeringSpeed *
            Time.fixedDeltaTime;

        rb.MoveRotation(
            rb.rotation * Quaternion.Euler(0, turn, 0));

        rb.linearDamping = dragInWater;

        LimitSpeed();
    }

    void FlyHelicopter()
    {
        rb.AddForce(
            transform.forward * throttle * acceleration,
            ForceMode.Acceleration);

        rb.AddForce(
            Vector3.up * verticalInput * liftPower,
            ForceMode.Acceleration);

        float turn = steering * steeringSpeed *
            Time.fixedDeltaTime;

        rb.MoveRotation(
            rb.rotation * Quaternion.Euler(0, turn, 0));

        rb.linearDamping = airDrag;

        LimitSpeed();
    }

    void LimitSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * maxSpeed;
        }
    }

    public void SetThrottle(float value)
    {
        throttle = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetSteering(float value)
    {
        steering = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetVerticalInput(float value)
    {
        verticalInput = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetBrake(bool value)
    {
        braking = value;
    }
}
