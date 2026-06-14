using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MainUI
{
    public string firstTutorialScene = "TestScene";

    public void OnStartPressed()
    {
        SceneManager.LoadScene(firstTutorialScene);
    }
    public override void OnExitPressed()
    {
        Debug.Log("Exiting Game!");
        Application.Quit();
    }
}
