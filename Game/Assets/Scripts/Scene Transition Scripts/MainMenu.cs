using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MainUI
{
    public string firstTutorialScene = "TestScene";
    [Header("Level Select")]
    public GameObject levelSelectPanel;
    public GameObject mainMenuPanel;
    public void OnStartPressed()
    {
        SceneManager.LoadScene(firstTutorialScene);
    }

    public void OnLevelSelectPressed()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }
    public override void OnExitPressed()
    {
        Debug.Log("Exiting Game!");
        Application.Quit();
    }
}
