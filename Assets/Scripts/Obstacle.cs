using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private bool sudahDitabrak = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (sudahDitabrak)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        sudahDitabrak = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.HitObstacle();
        }
    }
}