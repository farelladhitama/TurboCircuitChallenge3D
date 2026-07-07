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

        steeringImage.localScale = Vector3.one * normalScale;
        tapTapImage.localScale = Vector3.one * normalScale;
    }

    void Update()
    {
        int control = PlayerPrefs.GetInt("ControlType", 0);

        Vector3 steeringScale =
            (control == 0)
            ? Vector3.one * selectedScale
            : Vector3.one * normalScale;

        Vector3 tapScale =
            (control == 1)
            ? Vector3.one * selectedScale
            : Vector3.one * normalScale;

        steeringImage.localScale =
            Vector3.Lerp(
                steeringImage.localScale,
                steeringScale,
                Time.deltaTime * animationSpeed);

        tapTapImage.localScale =
            Vector3.Lerp(
                tapTapImage.localScale,
                tapScale,
                Time.deltaTime * animationSpeed);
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
    }

    public void SetTapTap()
    {
        PlayerPrefs.SetInt("ControlType", 1);
        PlayerPrefs.Save();

        Debug.Log("TAPTAP DIPILIH");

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