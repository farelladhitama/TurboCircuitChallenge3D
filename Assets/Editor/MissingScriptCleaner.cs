using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class MissingScriptCleaner
{
    [MenuItem("Tools/Cleanup Missing Scripts In Open Scene")]
    public static void CleanupMissingScripts()
    {
        int totalRemoved = 0;

        Scene activeScene = SceneManager.GetActiveScene();
        GameObject[] rootObjects = activeScene.GetRootGameObjects();

        foreach (GameObject rootObject in rootObjects)
        {
            totalRemoved += RemoveMissingScriptsRecursive(rootObject);
        }

        Debug.Log("Cleanup selesai. Missing Script yang dihapus: " + totalRemoved);
    }

    private static int RemoveMissingScriptsRecursive(GameObject gameObject)
    {
        int removedCount = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(gameObject);

        foreach (Transform child in gameObject.transform)
        {
            removedCount += RemoveMissingScriptsRecursive(child.gameObject);
        }

        return removedCount;
    }
}