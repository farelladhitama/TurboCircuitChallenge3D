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

    public void StartGame()
    {
        tutorialPanel.SetActive(false);

        Time.timeScale = 1f;

        countdownManager.StartCountdown();

        Debug.Log("Game Dimulai");
    }
}