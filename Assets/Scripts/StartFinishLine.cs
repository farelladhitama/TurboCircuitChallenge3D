using UnityEngine;

public class StartFinishLine : MonoBehaviour
{
    private bool firstPass = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (firstPass)
        {
            firstPass = false;
            return;
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.FinishLevel();
        }
    }
}