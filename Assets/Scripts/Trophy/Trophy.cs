using UnityEngine;

public class Trophy : MonoBehaviour
{
    public int levelIndex; // Assign in inspector: the level number this trophy belongs to
    public int trophyID; // Assign a unique ID for each trophy in the level

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (TrophyUIManager.instance != null)
            {
                TrophyUIManager.instance.CollectTrophy(trophyID);
                Destroy(gameObject); // Remove trophy after collection
            }
            else
            {
                Debug.LogError("TrophyUIManager instance not found.");
            }

            CollectTrophy();
            Destroy(gameObject); // Remove trophy after collection
        }
    }

    void CollectTrophy()
    {
        string key = $"Level{levelIndex}_Trophy{trophyID}";
        PlayerPrefs.SetInt(key, 1); // Save that this specific trophy is collected
        PlayerPrefs.Save();
    }
}
