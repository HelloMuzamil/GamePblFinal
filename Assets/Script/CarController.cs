using UnityEngine;

public class CarController : MonoBehaviour
{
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

    [SerializeField] private UIManager uiManager;

    private bool isGameOver = false; // 🔥 DOUBLE CALL ROKNE KE LIYE

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.centerOfMass = carCenterofmasstransform.localPosition;
        
        // 🔥 AGAR UI MANAGER NULL HAI TO FIND KARO
        if (uiManager == null)
            uiManager = FindObjectOfType<UIManager>();
    }

    void FixedUpdate()
    {
        if (isGameOver) return; // 🔥 GAME OVER HONE KE BAAD CONTROL BAND

        GetInput();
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

    // 🔥 COLLISION DETECTION - SIRF TRAFFIC SE
    private void OnCollisionEnter(Collision collision)
    {
        if (isGameOver) return; // Agar pehle hi game over ho gaya to skip

        // 🔥 CHECK KARO KE TRAFFIC SE TAKRAYA HAI
        if (collision.gameObject.CompareTag("Traffic"))
        {
            Debug.Log("💥 COLLISION WITH TRAFFIC: " + collision.gameObject.name);
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        isGameOver = true;
        
        if (uiManager != null)
        {
            uiManager.GameOver();
        }
        else
        {
            Debug.LogError("❌ UIManager NULL hai!");
        }
    }
}