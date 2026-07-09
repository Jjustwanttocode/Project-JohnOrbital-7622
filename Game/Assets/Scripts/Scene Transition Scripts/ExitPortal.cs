using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class ExitPortal : MonoBehaviour
{
    [Header("Scene")]
    public string nextScene;

    [Header("References")]
    public ScreenFade sFade;

    private bool isChangingScene = false;
    public AudioClip SFX;

    public void TryEnterPortal()
    {
        if (isChangingScene)
        {
            return;
        }

        if (!LevelManager.Instance.AreAllPlayersAlive()) 
        {
            Debug.Log("[ExitPortal] Cannot transition, Both players need to be alive!");
            return;
        }

        string currentLevel = SceneManager.GetActiveScene().name;
        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.MarkLevelCleared(currentLevel);
        }
        
        Debug.Log("[ExitPortal] Both players alive, starting transition...");
        SoundManager.instance.PlaySound(SFX);
        StartCoroutine(FadeAndLoadScene());
    }
    
    //Coroutinue is a method that can pause mid execution and resume later
    //normal methods run in 1frame, yield return allows the routine to 
    //spread across multiple frames. IEnum is like Java iterator.
    private IEnumerator FadeAndLoadScene()
    {
        isChangingScene = true;
        if (sFade != null)
        {
            yield return StartCoroutine(sFade.FadeToBlack());
        }
        else
        {
            //this is actually a pretty good fallback, for testing
            //thank you random individual online this by right shldnt run
            yield return new WaitForSeconds(0.5f);
        }
        SceneManager.LoadScene(nextScene);
    }
    
}
