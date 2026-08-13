using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public float delay = 2f;
    public string nextScene;

    public void Awake()
    {
        LoadLevelAfterDelay();
    }

    public void LoadLevelAfterDelay()
    {
        Debug.Log("method called");
        StartCoroutine(LoadAfterDelay());
    }

    IEnumerator LoadAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("scene loading");
        SceneManager.LoadScene(nextScene);
    }
}