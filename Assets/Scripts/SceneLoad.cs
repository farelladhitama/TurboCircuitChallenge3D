using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    // Load scene berdasarkan nama
    public void LoadSceneBaru(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Keluar dari game
    public void OnExitGame()
    {
        Debug.Log("Keluar dari game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Restart scene yang sedang aktif
    public void OnRestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Kembali ke menu utama
    public void OnMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}