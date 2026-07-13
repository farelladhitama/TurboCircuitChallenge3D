using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Rigidbody carRb;

    [Header("Position")]
    public Vector3 offset = new Vector3(0, 0.3f, -2.2f);
    public float followSpeed = 8f;

    [Header("Rotation")]
    public float rotationSpeed = 6f;

    [Header("Tilt")]
    public float maxTilt = 2f;

    [Header("FOV")]
    public Camera cam;
    public float normalFOV = 60f;
    public float maxFOV = 75f;

    [Header("Free Look")]
    public bool returnToCenter = true;
    public float lookSensitivity = 10f;
    public float returnSpeed = 8f;
    public float maxLookAngle = 80f;

    private float lookX = 0f;
    private float lookY = 0f;
    private float targetLookX = 0f;
    private float targetLookY = 0f;
    private bool isDragging = false;

    void LateUpdate()
    {
        if (target == null) return;

        // ===== INPUT PC: Klik Kanan + Drag =====
        if (Input.GetMouseButtonDown(1))
            isDragging = true;
        if (Input.GetMouseButtonUp(1))
            isDragging = false;

        if (isDragging)
        {
            targetLookX += Input.GetAxis("Mouse X") * lookSensitivity;
            targetLookY -= Input.GetAxis("Mouse Y") * lookSensitivity;
            targetLookY = Mathf.Clamp(targetLookY, -maxLookAngle, maxLookAngle);
        }

        // ===== BALIK KE POSISI SEMULA =====
        if (!isDragging && returnToCenter)
        {
            targetLookX = Mathf.Lerp(targetLookX, 0f, Time.deltaTime * returnSpeed);
            targetLookY = Mathf.Lerp(targetLookY, 0f, Time.deltaTime * returnSpeed);
        }

        lookX = Mathf.Lerp(lookX, targetLookX, Time.deltaTime * 10f);
        lookY = Mathf.Lerp(lookY, targetLookY, Time.deltaTime * 10f);

        // ===== POSITION =====
        Vector3 desiredPos = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);

        // ===== SPEED =====
        float speed = 0;
        if (carRb != null)
            speed = carRb.linearVelocity.magnitude;

        // ===== ROTASI KAMERA (TANPA PENGARUH STEER) =====
        Quaternion rot = target.rotation *
            Quaternion.Euler(
                lookY,
                lookX,
                0f
            );

        transform.rotation = Quaternion.Slerp(transform.rotation, rot, rotationSpeed * Time.deltaTime);

        // ===== FOV =====
        if (cam != null)
        {
            float fov = Mathf.Lerp(normalFOV, maxFOV, speed / 40f);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, 3f * Time.deltaTime);
        }
    }

    public void AddLookInput(float x, float y)
    {
        targetLookX += x * lookSensitivity * 0.1f;
        targetLookY += y * lookSensitivity * 0.1f;
        targetLookY = Mathf.Clamp(targetLookY, -maxLookAngle, maxLookAngle);
    }

    public void ResetLook()
    {
        targetLookX = 0f;
        targetLookY = 0f;
        isDragging = false;
    }
}