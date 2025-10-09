using UnityEngine;

public class ColourChanger : MonoBehaviour
{
    public Renderer objectRenderer; // The object to change the color on.
    public Color startColour = Color.white; // Starting color.
    
    private float colourIncrement = 0.05f; // How much the color increases per key press.
    private Color currentColour;
    private KeybindManager keybindManager;

    void Start()
    {
        // Set the initial color of the object
        if (objectRenderer != null)
        {
            currentColour = startColour;
            objectRenderer.material.color = currentColour;
        }

        keybindManager = Object.FindAnyObjectByType<KeybindManager>(FindObjectsInactive.Exclude);
    }

    void FixedUpdate()
    {
        // Check if a specific key is pressed (e.g., the "Space" key)
        if (Input.GetKey(keybindManager.GetKey("LightenColourKey")))
        {
            IncreaseColour();
        }
        else if (Input.GetKey(keybindManager.GetKey("DarkenColourKey")))
        {
            DecreaseColour();
        }
    }

    void IncreaseColour()
    {
        // Increase the color intensity
        if (objectRenderer != null)
        {
            currentColour.r = Mathf.Clamp01(currentColour.r + colourIncrement); // Red component
            currentColour.g = Mathf.Clamp01(currentColour.g + colourIncrement); // Green component
            currentColour.b = Mathf.Clamp01(currentColour.b + colourIncrement); // Blue component

            objectRenderer.material.color = currentColour;
        }
    }
    void DecreaseColour()
    {
        // Decrease the color intensity
        if (objectRenderer != null)
        {
            currentColour.r = Mathf.Clamp01(currentColour.r - colourIncrement); // Red Component
            currentColour.g = Mathf.Clamp01(currentColour.g - colourIncrement); // Green Component
            currentColour.b = Mathf.Clamp01(currentColour.b - colourIncrement); // Blue Component

            objectRenderer.material.color = currentColour;
        }
    }
}

