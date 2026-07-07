using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public GameObject tutorialPanel;
    public Button okButton;

    public CountdownManager countdownManager;

    void Start()
    {
        tutorialPanel.SetActive(true);

        Time.timeScale = 0f;

        okButton.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        // lanjutkan waktu
        Time.timeScale = 1f;

        // mulai countdown
        countdownManager.StartCountdown();

        Debug.Log("Game Dimulai");
    }
}