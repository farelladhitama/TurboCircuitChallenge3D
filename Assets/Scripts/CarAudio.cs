using UnityEngine;

public class CarAudio : MonoBehaviour
{
    public Rigidbody carRb;
    public AudioSource engine;

    [Header("Pitch")]
    public float idlePitch = 0.9f;
    public float maxPitch = 1.4f;

    [Header("Speed")]
    public float maxSpeed = 40f;


    void Update()
    {
        if (carRb == null || engine == null)
            return;


        // Ambil kecepatan mobil
        float speed = carRb.linearVelocity.magnitude;


        // Ubah jadi 0-1
        float normalized =
            Mathf.Clamp01(speed / maxSpeed);


        // Pitch target
        float targetPitch =
            Mathf.Lerp(
                idlePitch,
                maxPitch,
                normalized
            );


        // Smooth
        engine.pitch =
            Mathf.Lerp(
                engine.pitch,
                targetPitch,
                5f * Time.deltaTime
            );
    }
}