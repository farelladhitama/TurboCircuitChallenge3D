using UnityEngine;
using UnityEngine.SceneManagement;

public class StartFinishLine : MonoBehaviour
{
    private bool raceStarted = false;
    private float startTime;
    [SerializeField] private float cooldownTime = 5.0f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag("Player")) return;

        if (!raceStarted)
        {
            raceStarted = true;
            startTime = Time.time;
            Debug.Log("Race Dimulai!");
            return;
        }

        if (Time.time - startTime < cooldownTime)
        {
            Debug.Log("Masih dalam masa cooldown, abaikan...");
            return;
        }

        Debug.Log("Finish!");
        if (GameManager.instance != null)
        {
            GameManager.instance.FinishLevel();
        }
        // SceneManager.LoadScene("Level2"); → HAPUS! biar pake Coroutine di GameManager
    }
}