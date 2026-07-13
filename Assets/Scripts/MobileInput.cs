using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance;

    [Header("Steering Wheel")]
    public MobileSteeringWheel steeringWheel;

    [Header("Input")]
    public float steerInput;
    public float gasInput;
    public float brakeInput;

    float leftValue;
    float rightValue;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        int mode = PlayerPrefs.GetInt("ControlType", 1);

        // ===== STEERING =====
        if (mode == 0) // STEERING WHEEL
        {
            if (steeringWheel != null)
            {
                steerInput = steeringWheel.steerInputOutput;
            }
        }
        else if (mode == 1) // TAP TAP
        {
            steerInput = leftValue + rightValue;
            steerInput = Mathf.Clamp(steerInput, -1f, 1f);
        }
        else if (mode == 2) // GYROSCOPE
        {
            steerInput = Input.acceleration.x;
            steerInput = Mathf.Clamp(steerInput, -1f, 1f);
        }
    }

    // LEFT
    public void LeftButtonDown()
    {
        leftValue = -1f;
        Debug.Log("LEFT");
    }

    public void LeftButtonUp()
    {
        leftValue = 0f;
    }

    // RIGHT
    public void RightButtonDown()
    {
        rightValue = 1f;
        Debug.Log("RIGHT");
    }

    public void RightButtonUp()
    {
        rightValue = 0f;
    }

    // GAS
    public void GasDown()
    {
        gasInput = 1f;
        Debug.Log("GAS DOWN");
    }

    public void GasUp()
    {
        gasInput = 0f;
        Debug.Log("GAS UP");
    }

    // BRAKE
    public void BrakeDown()
    {
        brakeInput = 1f;
        Debug.Log("BRAKE DOWN");
    }

    public void BrakeUp()
    {
        brakeInput = 0f;
        Debug.Log("BRAKE UP");
    }

    // GETTER
    public float GetSteer()
    {
        return steerInput;
    }

    public float GetGas()
    {
        return gasInput;
    }

    public float GetBrake()
    {
        return brakeInput;
    }
    public float GetSpeed()
    {
        return FindObjectOfType<WheelCarController>().GetCurrentSpeed();
    }

    // ===== SET CONTROL MODE =====
    public void SetControlMode(int mode)
    {
        PlayerPrefs.SetInt("ControlType", mode);
        PlayerPrefs.Save();
        Debug.Log("Mode diganti ke: " + mode);
    }
}