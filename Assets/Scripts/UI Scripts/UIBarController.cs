using UnityEngine;
using UnityEngine.UI;

public class UIBarController : MonoBehaviour
{
    public Image fillBar; // Assign the fillbard image
    public float decreaseRate = 0.1f; // Rate at which the bar decreases
    public float increaseRate = 0.01f; // Rate at which the bar refills

    // Private field to track the fill value
    private float currentValue = 1f; // Start full (1 = full 0 = empty)

    public static bool isGreyActive { get; set; } = true; // Flag to see if the colour is being shown
    public static float CurrentValue { get; private set; } = 1f;

    private KeybindManager keybindManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Use modern API to find any active KeybindManager instance
        keybindManager = Object.FindAnyObjectByType<KeybindManager>(FindObjectsInactive.Exclude);

        // Make sure to start full
        currentValue = 1f;
        CurrentValue = 1f;
    }

    void FixedUpdate()
    {
        // Check for initial input and start decreasing the bar
        if (Input.GetKey(keybindManager.GetKey("RestoreColourKey")))
        {
            isGreyActive = false;
        }

        else if (Input.GetKey(keybindManager.GetKey("GreyColourKey")))
        {
            isGreyActive = true;
        }

        else if (isGreyActive)
        {
            currentValue += increaseRate * Time.deltaTime;
        }

        else if (!isGreyActive && AdjustGreyscale.restoreActive)
        {
            currentValue -= decreaseRate * Time.deltaTime;
        }

        currentValue = Mathf.Clamp01(currentValue);
        fillBar.fillAmount = currentValue;
        CurrentValue = currentValue;
    }
}
