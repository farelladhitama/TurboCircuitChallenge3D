using UnityEngine;
using UnityEngine.SceneManagement;

public class StartFinishLine : MonoBehaviour
{
    private bool raceStarted = false;
    private float startTime; // Mencatat waktu kapan race dimulai
    [SerializeField] private float cooldownTime = 5.0f; // Minimal 5 detik baru bisa finish

    private void OnTriggerEnter(Collider other)
    {
        // 1. Validasi: Pastikan yang lewat adalah Player (menggunakan root agar tidak terpaku pada satu collider saja)
        if (!other.transform.root.CompareTag("Player")) return;

        // 2. LOGIKA START
        if (!raceStarted)
        {
            raceStarted = true;
            startTime = Time.time; // Catat waktu mulai
            Debug.Log("Race Dimulai!");
            return;
        }

        // 3. LOGIKA FINISH (Dengan proteksi waktu)
        // Kalau waktu sekarang - waktu mulai < 5 detik, anggap saja ini masih deteksi ban/bodi (abaikan)
        if (Time.time - startTime < cooldownTime)
        {
            Debug.Log("Masih dalam masa cooldown, abaikan...");
            return;
        }

        // Jika sudah lewat 5 detik, baru jalankan Finish
        Debug.Log("Finish!");
        if (GameManager.instance != null)
        {
            GameManager.instance.FinishLevel();
        }
        SceneManager.LoadScene("Level2");
    }
}