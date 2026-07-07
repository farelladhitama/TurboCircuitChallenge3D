using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform target;
    public Rigidbody carRb;


    [Header("Position")]
    public Vector3 offset = new Vector3(0, 2.2f, -5.5f);

    public float followSpeed = 8f;



    [Header("Rotation")]
    public float rotationSpeed = 6f;

    public float steerLook = 12f;



    [Header("Tilt")]
    public float maxTilt = 5f;



    [Header("FOV")]
    public Camera cam;

    public float normalFOV = 60f;
    public float maxFOV = 75f;





    void LateUpdate()
    {

        if (target == null)
            return;




        //--------------------
        // POSITION
        //--------------------

        Vector3 desiredPos =

            target.TransformPoint(

                offset

            );




        transform.position =

            Vector3.Lerp(

                transform.position,

                desiredPos,

                followSpeed *

                Time.deltaTime

            );







        //--------------------
        // SPEED
        //--------------------

        float speed = 0;


        if (carRb != null)
            speed = carRb.linearVelocity.magnitude;






        //--------------------
        // STEER
        //--------------------

        float steer = 0;


        if (MobileInput.Instance != null)
        {

            steer =

                MobileInput.Instance
                .steerInput;

        }





        //--------------------
        // LOOK
        //--------------------


        Quaternion rot =

            target.rotation *

            Quaternion.Euler(

                0,

                steer *

                steerLook,

                steer *

                -maxTilt

            );






        transform.rotation =

            Quaternion.Slerp(

                transform.rotation,

                rot,

                rotationSpeed *

                Time.deltaTime

            );






        //--------------------
        // FOV
        //--------------------


        if (cam != null)
        {


            float fov =

                Mathf.Lerp(

                    normalFOV,

                    maxFOV,

                    speed / 40f

                );



            cam.fieldOfView =

                Mathf.Lerp(

                    cam.fieldOfView,

                    fov,

                    3f *

                    Time.deltaTime

                );



        }



    }


}
