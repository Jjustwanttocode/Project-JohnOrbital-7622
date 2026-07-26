using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MainUI
{
    public string firstTutorialScene = "TestScene";
    [Header("Level Select")]
    public GameObject levelSelectPanel;
    public GameObject mainMenuPanel;
    public AudioClip SFX;
    public void OnStartPressed()
    {
        SoundManager.instance.PlaySound(SFX);
        SceneManager.LoadScene(firstTutorialScene);
    }

    public void OnLevelSelectPressed()
    {
        SoundManager.instance.PlaySound(SFX);
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }
    public override void OnExitPressed()
    {
        SoundManager.instance.PlaySound(SFX);
        Debug.Log("Exiting Game!");
        Application.Quit();
    }
}
