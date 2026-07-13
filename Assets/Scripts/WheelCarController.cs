using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Tambahkan ini

public class WheelCarController : MonoBehaviour
{
    [Header("Wheel Collider")]
    public WheelCollider FL;
    public WheelCollider FR;
    public WheelCollider BL;
    public WheelCollider BR;

    [Header("Wheel Mesh")]
    public Transform FLMesh;
    public Transform FRMesh;
    public Transform BLMesh;
    public Transform BRMesh;

    [Header("Engine")]
    public float motorPower = 1800f;
    public float brakePower = 3000f;
    public float maxSteerAngle = 30f;

    [Header("Steering")]
    public MobileSteeringWheel steeringWheel;

    [Header("State")]
    public bool canDrive = false;

    [Header("UI")]
    public TMP_Text speedText;

    private Rigidbody carRigidbody;
    private float currentSpeed;

    void Start()
    {
        carRigidbody = GetComponent<Rigidbody>();

        // CEK NAMA SCENE
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "Level1")
        {
            canDrive = false; // TUNGGU TUTORIAL & COUNTDOWN
            Debug.Log("Level1: Mobil menunggu tutorial");
        }
        else // Level2, Level3, dll
        {
            canDrive = true; // LANGSUNG JALAN
            Debug.Log("Scene " + sceneName + ": Mobil langsung jalan");
        }

        if (MobileInput.Instance == null)
        {
            Debug.LogError("MOBILEINPUT INSTANCE NULL!");
        }
        else
        {
            Debug.Log("MOBILEINPUT INSTANCE OK: " + MobileInput.Instance.name);
        }
    }

    void Update()
    {
        if (carRigidbody != null)
        {
            currentSpeed = carRigidbody.linearVelocity.magnitude * 3.6f;

            if (speedText != null)
            {
                speedText.text = Mathf.RoundToInt(currentSpeed) + " km/h";
            }
        }
    }

    void FixedUpdate()
    {
        Move();
        UpdateWheels();
    }

    void Move()
    {
        if (!canDrive)
        {
            BL.motorTorque = 0;
            BR.motorTorque = 0;
            FL.brakeTorque = 0;
            FR.brakeTorque = 0;
            BL.brakeTorque = 0;
            BR.brakeTorque = 0;
            return;
        }

        float steer = 0;
        float gas = 0;
        float brake = 0;

        int mode = PlayerPrefs.GetInt("ControlType", 1);

        // ===== AMBIL STEER =====
        if (mode == 0) // STEERING WHEEL
        {
            if (steeringWheel != null)
            {
                steer = steeringWheel.steerInputOutput;
                Debug.Log("STEER DARI STEERING WHEEL = " + steer);
            }
        }
        else // TAP TAP atau GYRO
        {
            if (MobileInput.Instance != null)
            {
                steer = MobileInput.Instance.GetSteer();
                Debug.Log("STEER DARI MOBILEINPUT = " + steer);
            }
        }

        // ===== AMBIL GAS & BRAKE =====
        if (MobileInput.Instance != null)
        {
            gas = MobileInput.Instance.gasInput;
            brake = MobileInput.Instance.brakeInput;
            Debug.Log("GAS LANGSUNG = " + gas);
        }

        // ===== STEERING =====
        FL.steerAngle = steer * maxSteerAngle;
        FR.steerAngle = steer * maxSteerAngle;
        Debug.Log("STEER ANGLE = " + FL.steerAngle);

        // ===== ENGINE =====
        if (gas > 0)
        {
            Debug.Log("GAS MASUK, motorTorque = " + gas * motorPower);
            BL.motorTorque = gas * motorPower;
            BR.motorTorque = gas * motorPower;
            Debug.Log("BL Torque = " + BL.motorTorque);
            Debug.Log("BR Torque = " + BR.motorTorque);

            FL.brakeTorque = 0;
            FR.brakeTorque = 0;
            BL.brakeTorque = 0;
            BR.brakeTorque = 0;
        }
        else if (brake > 0)
        {
            BL.motorTorque = -brake * motorPower * 0.5f;
            BR.motorTorque = -brake * motorPower * 0.5f;
            FL.brakeTorque = 0;
            FR.brakeTorque = 0;
            BL.brakeTorque = 0;
            BR.brakeTorque = 0;
        }
        else
        {
            BL.motorTorque = 0;
            BR.motorTorque = 0;
            FL.brakeTorque = 0;
            FR.brakeTorque = 0;
            BL.brakeTorque = 0;
            BR.brakeTorque = 0;
        }
    }

    void UpdateWheels()
    {
        UpdateSingleWheel(FL, FLMesh);
        UpdateSingleWheel(FR, FRMesh);
        UpdateSingleWheel(BL, BLMesh);
        UpdateSingleWheel(BR, BRMesh);
    }

    void UpdateSingleWheel(WheelCollider col, Transform wheel)
    {
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        wheel.position = pos;
        wheel.rotation = rot;
    }

    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }
}