using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject pausePanel;
    public GameObject settingPanel;
    public GameObject overlay;

    [Header("Control")]
    public TMP_Text controlStatus;

    [Header("Music")]
    public AudioSource bgm;
    public GameObject musicButton;
    public GameObject muteButton;

    [Header("Control UI")]
    public GameObject steeringUI;
    public GameObject tapTapUI;

    void Start()
    {
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        settingPanel.SetActive(false);
        overlay.SetActive(false);

        //====================
        // MUSIC
        //====================

        int music = PlayerPrefs.GetInt("Music", 1);

        if (music == 1)
        {
            bgm.volume = 0.4f;

            musicButton.SetActive(true);
            muteButton.SetActive(false);
        }
        else
        {
            bgm.volume = 0f;

            musicButton.SetActive(false);
            muteButton.SetActive(true);
        }

        //====================
        // CONTROL
        //====================

        int control = PlayerPrefs.GetInt("ControlType", 0);

        switch (control)
        {
            case 0:
                controlStatus.text = "Current :\nSteering";
                break;

            case 1:
                controlStatus.text = "Current :\nTap Tap";
                break;

            case 2:
                controlStatus.text = "Current :\nGyroscope";
                break;
        }

        ApplyControlUI();
    }

    void ApplyControlUI()
    {
        int control = PlayerPrefs.GetInt("ControlType", 0);

        steeringUI.SetActive(false);
        tapTapUI.SetActive(false);

        switch (control)
        {
            case 0:
                steeringUI.SetActive(true);
                break;

            case 1:
                tapTapUI.SetActive(true);
                break;

            case 2:
                break;
        }
    }

    //====================
    // PAUSE
    //====================

    public void Pause()
    {
        pausePanel.SetActive(true);
        overlay.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        settingPanel.SetActive(false);
        overlay.SetActive(false);

        Time.timeScale = 1f;
    }

    //====================
    // SETTING
    //====================

    public void OpenSetting()
    {
        pausePanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    public void Back()
    {
        settingPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    //====================
    // CONTROL MODE
    //====================

    public void SetSteering()
    {
        PlayerPrefs.SetInt("ControlType", 0);
        PlayerPrefs.Save();

        controlStatus.text = "Current :\nSteering";

        ApplyControlUI();
    }

    public void SetTapTap()
    {
        PlayerPrefs.SetInt("ControlType", 1);
        PlayerPrefs.Save();

        controlStatus.text = "Current :\nTap Tap";

        ApplyControlUI();
    }

    public void SetGyro()
    {
        PlayerPrefs.SetInt("ControlType", 2);
        PlayerPrefs.Save();

        controlStatus.text = "Current :\nGyroscope";

        ApplyControlUI();
    }

    //====================
    // MUSIC
    //====================

    public void MusicOff()
    {
        bgm.volume = 0f;

        PlayerPrefs.SetInt("Music", 0);
        PlayerPrefs.Save();

        musicButton.SetActive(false);
        muteButton.SetActive(true);
    }

    public void MusicOn()
    {
        bgm.volume = 0.4f;

        PlayerPrefs.SetInt("Music", 1);
        PlayerPrefs.Save();

        musicButton.SetActive(true);
        muteButton.SetActive(false);
    }

    //====================
    // RESTART
    //====================

    public void Restart()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    //====================
    // MAIN MENU
    //====================

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}