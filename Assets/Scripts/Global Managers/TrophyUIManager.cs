using UnityEngine;
using UnityEngine.UI;

public class TrophyUIManager : MonoBehaviour
{
    public static TrophyUIManager instance; // Singleton reference
    public Image[] trophyImages; // Assign UI trophy icons in inspector
    public Sprite litTrophySprite; // Assign bright trophy sprite

    private void Awake()
    {
        // Ensure theres only one instance
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    // Function to light up the next trophy
    public void CollectTrophy(int index)
    {
        if (index >= 0 && index < trophyImages.Length)
        {
            trophyImages[index].sprite = litTrophySprite;
        }
        else
        {
            Debug.LogError("Trophy indext out of bounds.");
        }
    }
}
