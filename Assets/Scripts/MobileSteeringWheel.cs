using UnityEngine;
using UnityEngine.EventSystems;

public class MobileSteeringWheel : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IDragHandler
{
    [Header("UI")]
    public RectTransform wheelRect;

    [Header("Settings")]
    public float maxWheelRotation = 180f;
    public float wheelReleaseSpeed = 700f;
    public float steeringSmooth = 15f;

    [Header("Output")]
    [Range(-1f, 1f)]
    public float steerInputOutput;

    bool isHoldingWheel = false;

    float wheelCurrentAngle;
    float targetAngle;
    float lastTouchAngle;


    void Update()
    {
        if (!isHoldingWheel)
        {
            targetAngle = Mathf.MoveTowards(
                targetAngle,
                0,
                wheelReleaseSpeed * Time.deltaTime
            );
        }


        wheelCurrentAngle = Mathf.Lerp(

            wheelCurrentAngle,

            targetAngle,

            steeringSmooth * Time.deltaTime

        );


        wheelCurrentAngle = Mathf.Clamp(

            wheelCurrentAngle,

            -maxWheelRotation,

            maxWheelRotation

        );


        wheelRect.localEulerAngles =
            new Vector3(

                0,

                0,

                wheelCurrentAngle

            );


        steerInputOutput =
            -wheelCurrentAngle /
            maxWheelRotation;
    }



    public void OnPointerDown(PointerEventData eventData)
    {
        isHoldingWheel = true;

        Vector2 pos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(

            wheelRect,

            eventData.position,

            eventData.pressEventCamera,

            out pos

        );


        lastTouchAngle =
            Mathf.Atan2(pos.y, pos.x) *
            Mathf.Rad2Deg;
    }



    public void OnDrag(PointerEventData eventData)
    {

        Vector2 pos;


        RectTransformUtility.ScreenPointToLocalPointInRectangle(

            wheelRect,

            eventData.position,

            eventData.pressEventCamera,

            out pos

        );


        float currentAngle =

            Mathf.Atan2(

                pos.y,

                pos.x

            ) *

            Mathf.Rad2Deg;



        float delta =

            Mathf.DeltaAngle(

                lastTouchAngle,

                currentAngle

            );



        targetAngle += delta;



        targetAngle = Mathf.Clamp(

            targetAngle,

            -maxWheelRotation,

            maxWheelRotation

        );



        lastTouchAngle = currentAngle;

    }



    public void OnPointerUp(PointerEventData eventData)
    {
        isHoldingWheel = false;
    }

}