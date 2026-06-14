using UnityEngine;
using UnityEngine.SceneManagement;
public abstract class MainUI : MonoBehaviour
{
    public virtual void OnSettingPressed()
    {
        Debug.Log("Settings Coming Soon!");
    }
    public virtual void OnExitPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
