using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MainUI
{
    public GameObject pausePanel;
    private bool isPaused = false;
    //private int selectedSlot = 1;
    public AudioClip SFX;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            } 
            else
            {
                Pause();    
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        SoundManager.instance.PlaySound(SFX);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        SoundManager.instance.PlaySound(SFX);

        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }    

    public override void OnSettingPressed()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("[PauseMenu] Settings panel does not exist");
            return;
        }

        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);

        SettingsMenu sm = settingsPanel.GetComponent<SettingsMenu>();
        if (sm != null)
        {
            sm.previousMenu = pausePanel;
        }
    }

/*
    public void OnSavePressed()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogWarning("[PauseMenu] SaveSystem missing!");
            return;
        }

        string currentScene = SceneManager.GetActiveScene().name;
        int checkpoint = LevelManager.Instance != null
            ? LevelManager.Instance.currentCheckpointIndex
            : 0;

        SaveSystem.Instance.Save(selectedSlot, currentScene, checkpoint);
        Debug.Log($"[PauseMenu] Game saved to slot {selectedSlot}");
    }
*/
}
