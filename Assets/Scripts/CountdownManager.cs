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
        // Sembunyikan countdown saat awal
        countdownText.gameObject.SetActive(false);

        // Mobil tidak boleh jalan sebelum countdown selesai
        if (car != null)
            car.canDrive = false;
    }

    public void StartCountdown()
    {
        // Tutup tutorial
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        // Mulai countdown
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        // Pastikan text aktif
        countdownText.gameObject.SetActive(true);

        // Pastikan tampil jelas
        countdownText.color = Color.white;
        countdownText.fontSize = 260;

        countdownText.text = "3";
        yield return new WaitForSecondsRealtime(1f);

        countdownText.text = "2";
        yield return new WaitForSecondsRealtime(1f);

        countdownText.text = "1";
        yield return new WaitForSecondsRealtime(1f);

        countdownText.text = "GO";
        countdownText.color = Color.green;

        // Baru mobil boleh jalan
        if (car != null)
            car.canDrive = true;

        yield return new WaitForSecondsRealtime(1f);

        countdownText.gameObject.SetActive(false);
    }
}