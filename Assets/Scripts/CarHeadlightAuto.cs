using UnityEngine;

public class CarHeadlight : MonoBehaviour
{
    void Start()
    {
        // LAMPU KIRI
        CreateHeadlight("Headlight_L", new Vector3(0.7f, 0.2f, 2f));

        // LAMPU KANAN
        CreateHeadlight("Headlight_R", new Vector3(-0.7f, 0.2f, 2f));

        // LAMPU TENGAH (FAR)
        CreateHeadlight("Headlight_Far", new Vector3(0, 0.5f, 4f), 200f, 150f, 30f);

        // LAMPU BAWAH (BANTU JALAN)
        CreateHeadlight("Headlight_Ground", new Vector3(0, 0.05f, 3f), 200f, 80f, 70f);

        // LAMPU AMBIENT (MOBIL KILAP)
        CreateAmbientLight();
    }

    void CreateHeadlight(string name, Vector3 pos, float intensity = 200f, float range = 120f, float angle = 50f)
    {
        GameObject lightObj = new GameObject(name);
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = pos;
        lightObj.transform.localRotation = Quaternion.identity;

        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Spot;
        light.color = Color.white;
        light.intensity = intensity;
        light.range = range;
        light.spotAngle = angle;
        light.shadows = LightShadows.Hard;
        light.renderMode = LightRenderMode.Auto;
    }

    void CreateAmbientLight()
    {
        GameObject ambient = new GameObject("AmbientLight");
        ambient.transform.SetParent(transform);
        ambient.transform.localPosition = new Vector3(0, 2f, 0);

        Light light = ambient.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = Color.white;
        light.intensity = 30f;
        light.range = 25f;
        light.shadows = LightShadows.None;
    }
}