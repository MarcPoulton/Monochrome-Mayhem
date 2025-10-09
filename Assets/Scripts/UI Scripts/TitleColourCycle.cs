using UnityEngine;
using TMPro;
public class TitleColourCycle : MonoBehaviour
{
    public TextMeshProUGUI titleText; // Reference to UI text component
    public float cycleDuration = 2.0f; // Time it takes to complete a colour cycle
    private float timer;

    // Colours to cycle through
    private Color[] colours = { Color.white, Color.grey, Color.black, Color.magenta, Color.blue, Color.cyan, Color.green, Color.yellow, Color.red };
    void Start()
    {
        if (titleText == null)
        {
            titleText = GetComponent<TextMeshProUGUI>(); // Automatically find the text component if not assigned
        }
    }
    void Update()
    {
        // Cycle through the colours based on time
        timer += Time.deltaTime;
        float t = Mathf.PingPong(timer / cycleDuration, 1.0f);

        // Determine which two colours to interpolate between
        int colorIndex = Mathf.FloorToInt((timer / cycleDuration) % colours.Length);
        int nextColorIndex = (colorIndex + 1) % colours.Length;

        // Lerp between the current and next colour
        titleText.color = Color.Lerp(colours[colorIndex], colours[nextColorIndex], t);
    }
}
