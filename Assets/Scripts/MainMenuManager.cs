using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject mainPanel;
    public GameObject settingPanel;

    [Header("Controller")]
    public RectTransform steeringImage;
    public RectTransform tapTapImage;
    public RectTransform gyroImage;

    [Header("Animation")]
    public float selectedScale = 1.3f;
    public float normalScale = 1f;
    public float animationSpeed = 12f;

    [Header("Scene")]
    public string playScene = "Level1";

    void Start()
    {
        mainPanel.SetActive(true);
        settingPanel.SetActive(false);

        // SET AWAL SEMUA NORMAL
        steeringImage.localScale = Vector3.one * normalScale;
        tapTapImage.localScale = Vector3.one * normalScale;
        gyroImage.localScale = Vector3.one * normalScale;

        // TERAPKAN MODE TERSIMPAN
        UpdateUI();
    }

    void Update()
    {
        int control = PlayerPrefs.GetInt("ControlType", 0);

        Vector3 steeringScale = (control == 0) ? Vector3.one * selectedScale : Vector3.one * normalScale;
        Vector3 tapScale = (control == 1) ? Vector3.one * selectedScale : Vector3.one * normalScale;
        Vector3 gyroScale = (control == 2) ? Vector3.one * selectedScale : Vector3.one * normalScale;

        steeringImage.localScale = Vector3.Lerp(steeringImage.localScale, steeringScale, Time.deltaTime * animationSpeed);
        tapTapImage.localScale = Vector3.Lerp(tapTapImage.localScale, tapScale, Time.deltaTime * animationSpeed);
        gyroImage.localScale = Vector3.Lerp(gyroImage.localScale, gyroScale, Time.deltaTime * animationSpeed);
    }

    void UpdateUI()
    {
        int control = PlayerPrefs.GetInt("ControlType", 0);

        steeringImage.localScale = (control == 0) ? Vector3.one * selectedScale : Vector3.one * normalScale;
        tapTapImage.localScale = (control == 1) ? Vector3.one * selectedScale : Vector3.one * normalScale;
        gyroImage.localScale = (control == 2) ? Vector3.one * selectedScale : Vector3.one * normalScale;
    }

    public void Play()
    {
        SceneManager.LoadScene(playScene);
    }

    public void OpenSetting()
    {
        mainPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    public void CloseSetting()
    {
        settingPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void SetSteering()
    {
        PlayerPrefs.SetInt("ControlType", 0);
        PlayerPrefs.Save();
        Debug.Log("STEERING DIPILIH");
        UpdateUI();
    }

    public void SetTapTap()
    {
        PlayerPrefs.SetInt("ControlType", 1);
        PlayerPrefs.Save();
        Debug.Log("TAPTAP DIPILIH");
        UpdateUI();
    }

    public void SetGyro()
    {
        PlayerPrefs.SetInt("ControlType", 2);
        PlayerPrefs.Save();
        Debug.Log("GYRO DIPILIH");
        UpdateUI();
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}