using UnityEngine;
using UnityEngine.SceneManagement;

public class ChoosingLevel : MonoBehaviour
{
    public GameObject mainScreen;
    public GameObject level1;
    public GameObject level2;
    public GameObject level3;
    public GameObject level4;
    public GameObject level5;
    public GameObject level6;
    public GameObject level7;
    public GameObject level8;
    public GameObject level9;

    private void Start()
    {
        level1.SetActive(false);
        level2.SetActive(false);
        level3.SetActive(false);
        level4.SetActive(false);
        level5.SetActive(false);
        level6.SetActive(false);
        level7.SetActive(false);
        level8.SetActive(false);
        level9.SetActive(false);
    }

    public void MainScreen()
    {
        mainScreen.SetActive(true);
        level1.SetActive(false);
        level2.SetActive(false);
        level3.SetActive(false);
        level4.SetActive(false);
        level5.SetActive(false);
        level6.SetActive(false);
        level7.SetActive(false);
        level8.SetActive(false);
        level9.SetActive(false);
    }

    public void Level1()
    {
        level1.SetActive(true);
        mainScreen.SetActive(false);
        level2.SetActive(false);
    }

    public void Level2()
    {
        level2.SetActive(true);
        mainScreen.SetActive(false);
        level1.SetActive(false);
        level3.SetActive(false);
    }

    public void Level3()
    {
        level3.SetActive(true);
        mainScreen.SetActive(false);
        level2.SetActive(false);
        level4.SetActive(false);
    }

    public void Level4()
    {
        level4.SetActive(true);
        mainScreen.SetActive(false);
        level3.SetActive(false);
        level5.SetActive(false);
    }

    public void Level5()
    {
        level5.SetActive(true);
        mainScreen.SetActive(false);
        level4.SetActive(false);
        level6.SetActive(false);
    }

    public void Level6()
    {
        level6.SetActive(true);
        mainScreen.SetActive(false);
        level5.SetActive(false);
        level7.SetActive(false);
    }

    public void Level7()
    {
        level7.SetActive(true);
        mainScreen.SetActive(false);
        level6.SetActive(false);
        level8.SetActive(false);
    }

    public void Level8()
    {
        level8.SetActive(true);
        mainScreen.SetActive(false);
        level7.SetActive(false);
        level9.SetActive(false);
    }

    public void Level9()
    {
        level9.SetActive(true);
        mainScreen.SetActive(false);
        level8.SetActive(false);
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}