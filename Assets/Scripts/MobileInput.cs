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
        Instance = this;
    }


    void Update()
    {
        int mode = PlayerPrefs.GetInt("ControlType", 1);


        //====================
        // STEERING
        //====================

        if (mode == 0)
        {
            if (steeringWheel != null)
            {
                steerInput =
                    steeringWheel.steerInputOutput;
            }
        }


        //====================
        // TAP TAP
        //====================

        else if (mode == 1)
        {
            steerInput =
                leftValue + rightValue;
        }


        //====================
        // GYROSCOPE
        //====================

        else if (mode == 2)
        {
            steerInput =
                Input.acceleration.x;
        }

    }




    //==================
    // LEFT
    //==================

    public void LeftButtonDown()
    {
        leftValue = -1f;

        Debug.Log("LEFT");
    }

    public void LeftButtonUp()
    {
        leftValue = 0f;
    }




    //==================
    // RIGHT
    //==================

    public void RightButtonDown()
    {
        rightValue = 1f;

        Debug.Log("RIGHT");
    }

    public void RightButtonUp()
    {
        rightValue = 0f;
    }




    //==================
    // GAS
    //==================

    public void GasDown()
    {
        gasInput = 1f;
    }

    public void GasUp()
    {
        gasInput = 0f;
    }




    //==================
    // BRAKE
    //==================

    public void BrakeDown()
    {
        brakeInput = 1f;
    }

    public void BrakeUp()
    {
        brakeInput = 0f;
    }




    //==================
    // GETTER
    //==================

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

}