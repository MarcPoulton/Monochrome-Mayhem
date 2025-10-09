using UnityEngine;
using UnityEngine.UI;

public class UIImageColourChanger : MonoBehaviour
{
    // Reference to the UI Image to change its colour
    public Image targetImage;

    // Colour to switch between;
    public Color whiteColour = Color.white;
    public Color blackColour = Color.black;

    // Change the image's colour to black
    public void ChangeToBlack()
    {
        if (targetImage != null)
        {
            targetImage.color = blackColour;
            Debug.Log("Image colour changed to black.");
        }
        else
        {
            Debug.LogWarning("Target Image is not assigned");
        }
    }

    // Change the image's colour to white
    public void ChangeToWhite()
    {
        if (targetImage != null)
        {
            targetImage.color = whiteColour;
            Debug.Log("Image colour changed to white.");
        }
        else
        {
            Debug.LogWarning("Target Image is not assigned.");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
