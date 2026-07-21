using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class MainUI : MonoBehaviour
{
    [Header("Settings")]
    public GameObject settingsPanel;
    public GameObject callerPanel;

    public virtual void OnSettingPressed()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("[MainUI] Settings panel not assigned!");
            return;
        }

        callerPanel.SetActive(false);
        settingsPanel.SetActive(true);

        SettingsMenu sm = settingsPanel.GetComponent<SettingsMenu>(); 
        if (sm != null)
            sm.previousMenu = callerPanel; 
    }

    public virtual void OnExitPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}