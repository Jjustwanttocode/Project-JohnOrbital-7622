using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    [Header("Panels")]
    public GameObject levelSelectPanel;
    public GameObject mainMenuPanel;
    public AudioClip SFX;

    [System.Serializable]
    public class LevelEntry
    {
        public string levelName;
        public Button button;
    }

    public LevelEntry[] levels;

    void Start()
    {
        RefreshButtons();
    }

    void OnEnable()
    {
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.Log("[LevelSelect] SaveSystem missing!");
            return;
        }

        for (int i = 0; i < levels.Length; i++)
        {
            var entry = levels[i];
            bool unlocked = i == 0 || SaveSystem.Instance.IsLevelCleared(levels[i - 1].levelName);

            entry.button.interactable = unlocked;

            Image img = entry.button.GetComponent<Image>();
            Color c = img.color;
            c.a = unlocked ? 1f : 0.3f;
            img.color = c;
        }
    }

    public void OnLevelButtonPressed(string levelName)
    {
        SoundManager.instance.PlaySound(SFX);
        SceneManager.LoadScene(levelName);
    }

    public void OnBackPressed()
    {
        SoundManager.instance.PlaySound(SFX);
        levelSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}
