using UnityEngine;
using UnityEngine.SceneManagement; // Scene reload ke liye

public class CarController : MonoBehaviour
{
    // ==== EXISTING VARIABLES ====
    public WheelCollider frontRightWheelCollider;
    public WheelCollider backRightWheelCollider;
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider backLeftWheelCollider;

    public Transform frontRightWheelTransform;
    public Transform backRightWheelTransform;
    public Transform frontLeftWheelTransform;
    public Transform backLeftWheelTransform;

    public Transform carCenterofmasstransform;
    public Rigidbody rigidbody;

    public float motorForce = 100f;
    public float steeringAngle = 30f;
    public float breakforce = 1000f;
    float verticalInput;
    float horizontalInput;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.centerOfMass = carCenterofmasstransform.localPosition;
    }

    void FixedUpdate()
    {
        GetInput();        // ✅ INPUT FIRST
        MotorForce();
        steering();
        applyBrakes();
        UpdateWheel();
        PowerSteering();
    }

    void GetInput()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }

    void applyBrakes()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            frontRightWheelCollider.brakeTorque = breakforce;
            backRightWheelCollider.brakeTorque = breakforce;
            frontLeftWheelCollider.brakeTorque = breakforce;
            backLeftWheelCollider.brakeTorque = breakforce;
            rigidbody.linearDamping = 1f;
        }
        else
        {
            frontRightWheelCollider.brakeTorque = 0f;
            backRightWheelCollider.brakeTorque = 0f;
            frontLeftWheelCollider.brakeTorque = 0f;
            backLeftWheelCollider.brakeTorque = 0f;
            rigidbody.linearDamping = 0f;
        }
    }

    void MotorForce()
    {
        frontRightWheelCollider.motorTorque = motorForce * verticalInput;
        frontLeftWheelCollider.motorTorque = motorForce * verticalInput;
    }

    void steering()
    {
        frontRightWheelCollider.steerAngle = steeringAngle * horizontalInput;
        frontLeftWheelCollider.steerAngle = steeringAngle * horizontalInput;
    }

    void PowerSteering()
    {
        if (horizontalInput == 0)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, 0f, 0f), Time.deltaTime);
    }

    void UpdateWheel()
    {
        RotateWheel(frontRightWheelCollider, frontRightWheelTransform);
        RotateWheel(backRightWheelCollider, backRightWheelTransform);
        RotateWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        RotateWheel(backLeftWheelCollider, backLeftWheelTransform);
    }

    void RotateWheel(WheelCollider wheelCollider, Transform transform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        transform.position = pos;
        transform.rotation = rot;
    }

    public float CarSpeed()
    {
        return rigidbody.linearVelocity.magnitude * 3.6f;
    }

    // ==================== COLLISION DETECTION ====================
    private void OnCollisionEnter(Collision collision)
    {
        // Agar car ka tag "Player" hai aur kisi bhi collider se touch hua
        if (this.CompareTag("Player") ||
        collision.gameObject.CompareTag("Railing"))
        {

            // Option 1: Pause the game
            Time.timeScale = 0f;

            // Option 2: Reload scene (comment above line if using this)
            // SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
