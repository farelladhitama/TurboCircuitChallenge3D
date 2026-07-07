using UnityEngine;

public class MobileVehicleBridge : MonoBehaviour
{
    public GameObject carObject;
    public MobileInput mobileInput;

    Rigidbody rb;

    void Start()
    {
        rb = carObject.GetComponent<Rigidbody>();

        if (mobileInput == null)
            mobileInput = MobileInput.Instance;
    }

    void Update()
    {
        if (rb == null) return;
        if (mobileInput == null) return;

        float gas = mobileInput.GetGas();
        float brake = mobileInput.GetBrake();
        float steer = mobileInput.GetSteer();

        Debug.Log("Gas : " + gas);
        Debug.Log("Brake : " + brake);
        Debug.Log("Steer : " + steer);
    }
}