using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections; // Tambahkan ini

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Pengaturan Level")]
    public int totalCheckpoints = 2;
    public float timeLimit = 90f;
    public float checkpointTimeBonus = 10f;
    public float obstaclePenalty = 3f;
    public int obstacleHit = 0;
    public string nextSceneName = "Level2";

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text checkpointText;
    public TMP_Text notificationText;

    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;

    [Header("Kontrol Mobil")]
    public WheelCarController carController;

    private int currentCheckpoint = 0;
    private float currentTime;
    private bool gameEnded = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        currentTime = timeLimit;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);

        if (notificationText != null)
        {
            notificationText.gameObject.SetActive(true);
            notificationText.text = "";
            notificationText.color = Color.white;
            notificationText.fontSize = 70;
            notificationText.fontStyle = TMPro.FontStyles.Bold;
        }

        UpdateUI();
        // HAPUS: ShowNotification("GAME DIMULAI!"); // NOTIFIKASI DIPANGGIL DARI COUNTDOWN
    }
    void Update()
    {
        if (gameEnded)
        {
            return;
        }

        if (carController != null && carController.canDrive)
        {
            currentTime -= Time.deltaTime;
        }

        if (currentTime <= 0)
        {
            currentTime = 0;
            GameOver();
        }

        UpdateUI();
    }

    public void PassCheckpoint(int checkpointNumber)
    {
        if (gameEnded)
        {
            return;
        }

        if (checkpointNumber == currentCheckpoint + 1)
        {
            currentCheckpoint++;

            currentTime += checkpointTimeBonus;

            UpdateUI();

            ShowNotification("Checkpoint " + checkpointNumber + " dilewati! +" + checkpointTimeBonus + " detik");

            Debug.Log("Checkpoint " + checkpointNumber + " dilewati. Waktu bertambah " + checkpointTimeBonus + " detik");
        }
        else
        {
            ShowNotification("Checkpoint salah urutan!");
            Debug.Log("Checkpoint salah urutan");
        }
    }

    public void HitObstacle()
    {
        if (gameEnded)
            return;

        obstacleHit++;

        currentTime -= obstaclePenalty;

        if (currentTime < 0)
            currentTime = 0;

        UpdateUI();

        ShowNotification("KAMU MENABRAK RINTANGAN! (-3 DETIK)");

        Debug.Log("Jumlah tabrakan : " + obstacleHit);

        PenaltyPopup.Instance.ShowPenalty();
    }

    public bool AllCheckpointsPassed()
    {
        return currentCheckpoint >= totalCheckpoints;
    }

    public void FinishLevel()
    {
        if (gameEnded)
        {
            return;
        }

        if (AllCheckpointsPassed())
        {
            gameEnded = true;

            if (carController != null)
            {
                carController.canDrive = false;
            }

            ShowNotification("LEVEL SELESAI!");

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
            }

            // UBAH: Pakai Coroutine biar lebih lama
            StartCoroutine(LoadNextLevelWithDelay());
        }
        else
        {
            ShowNotification("Checkpoint belum lengkap!");
        }
    }

    // TAMBAHKAN COROUTINE INI
    IEnumerator LoadNextLevelWithDelay()
    {
        yield return new WaitForSeconds(3f); // TAMPIL 3 DETIK
        SceneManager.LoadScene(nextSceneName);
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene(nextSceneName);
    }

    void GameOver()
    {
        gameEnded = true;

        if (carController != null)
        {
            carController.canDrive = false;
        }

        ShowNotification("WAKTU HABIS!");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    void UpdateUI()
    {
        if (timerText != null)
        {
            timerText.text = "Time : " + Mathf.CeilToInt(currentTime);
        }

        if (checkpointText != null)
        {
            checkpointText.text = "CP : " + currentCheckpoint + " / " + totalCheckpoints;
        }
    }

    public void ShowNotification(string message)
    {
        if (notificationText == null)
        {
            Debug.LogWarning("NotificationText belum dimasukkan ke GameManager");
            return;
        }

        notificationText.gameObject.SetActive(true);
        notificationText.text = message;

        CancelInvoke(nameof(ClearNotification));
        Invoke(nameof(ClearNotification), 2f);
    }

    void ClearNotification()
    {
        if (notificationText != null)
        {
            notificationText.text = "";
        }
    }

    // ===== TOMBOL GAME OVER =====
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}