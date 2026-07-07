using UnityEngine;

public class EngineAudio : MonoBehaviour
{
    public Rigidbody carRb;

    public AudioSource idle;
    public AudioSource low;
    public AudioSource med;
    public AudioSource high;
    public AudioSource maxrpm;



    void Start()
    {

        idle.Play();
        low.Play();
        med.Play();
        high.Play();
        maxrpm.Play();

    }



    void Update()
    {

        float speed =
            carRb.linearVelocity.magnitude;



        float t =
            Mathf.Clamp01(
                speed / 40f
            );




        idle.volume =
            Mathf.Lerp(
                1f,
                0f,
                t
            );



        low.volume =
            Mathf.Clamp01(
                1f -
                Mathf.Abs(
                    t - 0.25f
                ) * 4f
            );




        med.volume =
            Mathf.Clamp01(
                1f -
                Mathf.Abs(
                    t - 0.5f
                ) * 4f
            );




        high.volume =
            Mathf.Clamp01(
                1f -
                Mathf.Abs(
                    t - 0.75f
                ) * 4f
            );




        maxrpm.volume =
            Mathf.Clamp01(
                (t - 0.8f)
                * 5f
            );



    }


}