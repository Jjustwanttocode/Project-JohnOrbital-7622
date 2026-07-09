using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    [Header("Panels")]
    public GameObject levelSelectPanel;
    public GameObject mainMenuPanel;

    [System.Serializable]
    public class LevelEntry
    {
        public string levelName;
        public Button button;
    }

    public LevelEntry[] levels;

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

        foreach (var entry in levels)
        {
            bool cleared = SaveSystem.Instance.IsLevelCleared(entry.levelName);

            entry.button.interactable = cleared;

            //fade
            var colors = entry.button.colors;
            Image img = entry.button.GetComponent<Image>();
            Color c = img.color;
            c.a = cleared ? 1f : 0.3f;
            img.color = c;
        }
    }

    public void OnLevelButtonPressed(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }

    public void OnBackPressed()
    {
        levelSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}
