using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int checkpointNumber = 1;
    private bool hasPassed = false;

    private void OnTriggerEnter(Collider other)
    {
        // Debug ini membantu kamu melihat di console object apa yang sebenarnya menyentuh checkpoint
        Debug.Log("Ada object masuk checkpoint: " + other.name);

        if (hasPassed)
        {
            return;
        }

        // PERBAIKAN: Menggunakan transform.root agar script mengecek Tag "Player" 
        // pada objek paling induk (mobil utama), bukan pada objek anak/child.
        if (other.transform.root.CompareTag("Player"))
        {
            Debug.Log("Player melewati Checkpoint " + checkpointNumber);

            if (GameManager.instance != null)
            {
                GameManager.instance.PassCheckpoint(checkpointNumber);
            }
            else
            {
                Debug.LogWarning("GameManager instance tidak ditemukan");
            }

            hasPassed = true;

            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }
        }
    }
}