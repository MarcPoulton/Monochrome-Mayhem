using UnityEngine;
using UnityEngine.UI;

public class LevelSelectUI : MonoBehaviour
{
    public int levelIndex; // Assign in inspector
    public Image[] trophyIcons; // Assign 3 trophy ui images in inpector

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateTrophyUI();
    }

    void UpdateTrophyUI()
    {
        for (int i = 0; i < trophyIcons.Length; i++)
        {
            string key = $"Level{levelIndex}_Trophy{i}";
            bool collected = PlayerPrefs.GetInt(key, 0) == 1;

            trophyIcons[i].enabled = collected; // Show icon if collected, hide otherwise
        }
    }
}
