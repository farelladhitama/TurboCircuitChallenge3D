using UnityEngine;

public class MobileKeyboardBridge : MonoBehaviour
{
    public static float Vertical;
    public static float Horizontal;

    void Update()
    {
        Vertical = 0;
        Horizontal = 0;

        if (MobileInput.Instance == null) return;

        if (MobileInput.Instance.GetGas() > 0)
            Vertical = 1;

        if (MobileInput.Instance.GetBrake() > 0)
            Vertical = -1;

        Horizontal = MobileInput.Instance.GetSteer();
    }
}