using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject controlsPanel;
    public GameObject mainMenuPanel;

    private void Start()
    {
        controlsPanel.SetActive(false);
    }

    // This method will be called when the Play button is clicked
    public void PlayGame()
    {
        // Load the game scene
        SceneManager.LoadScene("Choose Level");
    }

    // This method wil be called when the Quit button is clicked
    public void QuitGame()
    {
        // Quit game
        Debug.Log("Quit Game");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OpenSettings()
    {
        controlsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
    }

    public void CloseSettings()
    {
        controlsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}
