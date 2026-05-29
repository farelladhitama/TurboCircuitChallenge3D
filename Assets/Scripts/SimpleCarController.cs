using UnityEngine;

public class SimpleCarController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxForwardSpeed = 28f;
    public float maxReverseSpeed = 8f;
    public float acceleration = 14f;
    public float deceleration = 16f;
    public float turnSpeed = 75f;

    [Header("Smooth Settings")]
    public float turnSmoothness = 8f;
    public float fixedYPosition = -0.2f;

    [Header("Obstacle Settings")]
    public float obstacleStopTime = 1f;

    private Rigidbody rb;

    private float moveInput;
    private float turnInput;
    private float currentSpeed;
    private float targetSpeed;
    private float currentTurnInput;

    private bool canMove = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
    }

    void Update()
    {
        ReadInput();
    }

    void FixedUpdate()
    {
        LockCarHeight();

        if (!canMove)
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                0f,
                deceleration * Time.fixedDeltaTime
            );

            MoveCar();
            return;
        }

        CalculateSpeed();
        MoveCar();
        TurnCar();
    }

    void ReadInput()
    {
        moveInput = 0f;
        turnInput = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            moveInput = 1f;
        }
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            moveInput = -1f;
        }

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            turnInput = -1f;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            turnInput = 1f;
        }
    }

    void CalculateSpeed()
    {
        if (moveInput > 0)
        {
            targetSpeed = maxForwardSpeed;
        }
        else if (moveInput < 0)
        {
            targetSpeed = -maxReverseSpeed;
        }
        else
        {
            targetSpeed = 0f;
        }

        float speedRate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            speedRate * Time.fixedDeltaTime
        );

        currentTurnInput = Mathf.MoveTowards(
            currentTurnInput,
            turnInput,
            turnSmoothness * Time.fixedDeltaTime
        );
    }

    void MoveCar()
    {
        Vector3 newPosition =
            rb.position +
            transform.forward * currentSpeed * Time.fixedDeltaTime;

        newPosition.y = fixedYPosition;

        rb.MovePosition(newPosition);
    }

    void TurnCar()
    {
        if (Mathf.Abs(currentSpeed) > 0.3f)
        {
            float direction = currentSpeed >= 0 ? 1f : -1f;

            float speedFactor = Mathf.Clamp01(
                Mathf.Abs(currentSpeed) / maxForwardSpeed
            );

            float turnAmount =
                currentTurnInput *
                turnSpeed *
                speedFactor *
                direction *
                Time.fixedDeltaTime;

            Quaternion newRotation =
                rb.rotation *
                Quaternion.Euler(0f, turnAmount, 0f);

            rb.MoveRotation(newRotation);
        }
    }

    void LockCarHeight()
    {
        Vector3 pos = rb.position;
        pos.y = fixedYPosition;
        rb.position = pos;

        Vector3 rot = transform.eulerAngles;
        rot.x = 0f;
        rot.z = 0f;
        transform.eulerAngles = rot;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            Debug.Log("Mobil menabrak rintangan!");

            currentSpeed = 0f;
            targetSpeed = 0f;
            canMove = false;

            if (GameManager.instance != null)
            {
                GameManager.instance.ShowNotification("Menabrak rintangan!");
            }

            Invoke(nameof(EnableMove), obstacleStopTime);
        }
    }

    void EnableMove()
    {
        canMove = true;
    }
}