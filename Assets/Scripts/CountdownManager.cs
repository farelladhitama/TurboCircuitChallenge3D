using UnityEngine;
using TMPro;
using System.Collections;

public class CountdownManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text countdownText;
    public GameObject tutorialPanel;

    [Header("Car")]
    public WheelCarController car;

    void Start()
    {
        countdownText.gameObject.SetActive(false);

        if (car != null)
            car.canDrive = false;

        // ===== TAMBAHKAN: OTOMATIS START DI SCENE 2 =====
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (sceneName != "Level1")
        {
            // Scene 2 langsung jalan tanpa tutorial
            StartCountdown();
        }
        // ===== AKHIR TAMBAHAN =====
    }

    public void StartCountdown()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        countdownText.gameObject.SetActive(true);

        countdownText.color = Color.blue;
        countdownText.fontSize = 300;

        countdownText.text = "3";
        yield return new WaitForSecondsRealtime(1f);

        countdownText.text = "2";
        yield return new WaitForSecondsRealtime(1f);

        countdownText.text = "1";
        yield return new WaitForSecondsRealtime(1f);

        countdownText.text = "GO";
        countdownText.color = Color.green;

        yield return new WaitForSecondsRealtime(1f);

        if (car != null)
            car.canDrive = true;

        countdownText.gameObject.SetActive(false);

        // Tampilkan notifikasi "GAME DIMULAI!"
        if (GameManager.instance != null)
        {
            GameManager.instance.ShowNotification("GAME DIMULAI!");
        }

        yield return new WaitForSecondsRealtime(1f);

        countdownText.gameObject.SetActive(false);
    }
}