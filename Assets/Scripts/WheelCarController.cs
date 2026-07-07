using UnityEngine;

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


    [Header("State")]
    public bool canDrive = true;

    void Start()
    {
        canDrive = true;
    }



    void FixedUpdate()
    {

        Move();

        UpdateWheels();

    }



    void Move()
    {

        // Countdown support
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



        if (MobileInput.Instance != null)
        {

            steer = MobileInput.Instance.steerInput;

            gas = MobileInput.Instance.gasInput;

            brake = MobileInput.Instance.brakeInput;

        }



        //------------------
        // Steering
        //------------------

        FL.steerAngle =
            steer * maxSteerAngle;

        FR.steerAngle =
            steer * maxSteerAngle;


        //==================
        // ENGINE & REVERSE
        //==================

        if (gas > 0)
        {
            BL.motorTorque = gas * motorPower;
            BR.motorTorque = gas * motorPower;

            FL.brakeTorque = 0;
            FR.brakeTorque = 0;
            BL.brakeTorque = 0;
            BR.brakeTorque = 0;
        }
        else if (brake > 0)
        {
            // Mundur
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

        UpdateSingleWheel(

            FL,
            FLMesh

        );


        UpdateSingleWheel(

            FR,
            FRMesh

        );


        UpdateSingleWheel(

            BL,
            BLMesh

        );


        UpdateSingleWheel(

            BR,
            BRMesh

        );


    }




    void UpdateSingleWheel(
        WheelCollider col,
        Transform wheel)
    {

        Vector3 pos;

        Quaternion rot;


        col.GetWorldPose(

            out pos,

            out rot

        );



        wheel.position = pos;


        wheel.rotation = rot;

    }


}