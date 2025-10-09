using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    [Header("Settings Canvases")]
    public GameObject settingsUI; // Assign the settings canvas in the inspector
    public GameObject controlsUI; // Assign the settings canvas in the inspector
    public GameObject pauseUI; // Assign the settings canvas in the inspector
    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f; // Ensure time is running normally
    }

    // Update is called once per frame
    void Update()
    {
        // Toggle the pause menu with the escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleSettings();
        }
    }

    // Toggles the settings menu (opens main settings if close, closes if open)
    public void ToggleSettings()
    {
        if (!isPaused)
        {
            OpenMainSettings();
        }
        else
        {
            CloseAllCanvases();
        }
    }

    // Opens the main settings canvas and pauses the game
    public void OpenMainSettings()
    {
        CloseAllCanvases();
        if (pauseUI != null)
            pauseUI.SetActive(true);
        isPaused = true;
        Time.timeScale = 0f;
    }

    // Opens the Main Settings Canvas
    public void OpenSettings()
    {
        CloseAllCanvases();
        if (settingsUI != null)
            settingsUI.SetActive(true);
        isPaused = true;
        Time.timeScale = 0f;
    }

    // Opens the Keybinds Canvas
    public void OpenControls()
    {
        CloseAllCanvases();
        if (controlsUI != null)
            controlsUI.SetActive(true);
        isPaused = true;
        Time.timeScale = 0f;
    }

    // Closes all settings canvases and resumes the game
    public void CloseAllCanvases()
    {
        if (pauseUI != null) pauseUI.SetActive(false);
        if (settingsUI != null) settingsUI.SetActive(false);
        if (controlsUI != null) controlsUI.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
