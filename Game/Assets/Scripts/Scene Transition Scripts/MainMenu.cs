using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MainUI
{
    public string firstTutorialScene = "TestScene";

    public void OnStartPressed()
    {
        SceneManager.LoadScene(firstTutorialScene);
    }

    public void OnLoadPressed(int slot)
    {
        if (SaveSystem.Instance == null)
        {
            Debug.Log("[MainMenu] SaveSystem missing");
            return;
        }

        SaveData data = SaveSystem.Instance.Load(slot);

        if (data == null)
        {
            Debug.Log("[MainMenu] No Save found in slot" + slot);
            return;
        }

        SceneManager.LoadScene(data.sceneName);

    }
    public override void OnExitPressed()
    {
        Debug.Log("Exiting Game!");
        Application.Quit();
    }
}
