using UnityEngine;

public class ColourAllowedManager : MonoBehaviour
{
    public static ColourAllowedManager Instance; // Singleton instance
    public bool IsBlackAllowed { get; private set; } = true; // Default to Black allowed

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Toggle the allowed colour to white
    public void AllowedColourWhite()
    {
        IsBlackAllowed = false;
        Debug.Log("Allowed colour toggled to white");
    }

    // Toggle the allowed colour to black
    public void AllowedColourBlack()
    {
        IsBlackAllowed = true;
        Debug.Log("Allowed colour toggle to black");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
