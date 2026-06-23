using UnityEngine;

public class SimpleCarController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 20f;
    public float turnSpeed = 50f;
    public float deceleration = 7f;

    [Header("Smooth Settings (Biar Nggak Patah-patah)")]
    [Range(1f, 20f)]
    public float steerSmoothing = 5f; // Semakin kecil, makin lembut beloknya
    [Range(1f, 20f)]
    public float speedSmoothing = 5f; // Semakin kecil, makin lembut akselerasinya

    private Rigidbody rb;
    private float currentSpeed = 0f;
    private float targetSteer = 0f;
    private float smoothedSteer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1. BACA INPUT KEYBOARD LAPTOP (WASD)
        float keyboardMove = Input.GetAxis("Vertical");    // W / S
        float keyboardSteer = Input.GetAxis("Horizontal"); // A / D

        // 2. BACA INPUT DARI UI MOBILE (HP)
        float mobileMove = 0f;
        float mobileSteer = 0f;

        if (MobileInput.Instance != null)
        {
            if (MobileInput.Instance.gasInput > 0) mobileMove = 1f;
            else if (MobileInput.Instance.brakeInput > 0) mobileMove = -1f;

            mobileSteer = MobileInput.Instance.steerInput;
        }

        // 3. GABUNGKAN PRIORITAS (Jika WASD ditekan pakai itu, jika tidak pakai UI HP)
        float finalMoveInput = Mathf.Abs(keyboardMove) > 0.01f ? keyboardMove : mobileMove;
        targetSteer = Mathf.Abs(keyboardSteer) > 0.01f ? keyboardSteer : mobileSteer;

        // 4. HITUNG AKSELERASI MAJU/MUNDUR YANG SMOOTH
        float targetSpeed = finalMoveInput * moveSpeed;
        if (finalMoveInput == 0f)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, speedSmoothing * Time.deltaTime);
        }

        // 5. FILTER STIR BIAR BELOKNYA SUPER ALUS
        smoothedSteer = Mathf.Lerp(smoothedSteer, targetSteer, steerSmoothing * Time.deltaTime);
    }

    void FixedUpdate()
    {
        MoveCar();
        TurnCar();
    }

    void MoveCar()
    {
        Vector3 movement = transform.forward * currentSpeed * Time.fixedDeltaTime;
        if (rb != null)
        {
            rb.MovePosition(rb.position + movement);
        }
        else
        {
            transform.Translate(movement, Space.World);
        }
    }

    void TurnCar()
    {
        // Mobil hanya bisa belok kalau roda berputar/jalan
        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float directionModifier = currentSpeed >= 0 ? 1f : -1f;
            float turn = smoothedSteer * turnSpeed * directionModifier * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);

            if (rb != null)
            {
                rb.MoveRotation(rb.rotation * turnRotation);
            }
            else
            {
                transform.Rotate(0f, turn, 0f);
            }
        }
    }
}