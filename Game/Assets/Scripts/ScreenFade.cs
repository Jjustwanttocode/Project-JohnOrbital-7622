using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class ScreenFade : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 1.0f;

    void Start()
    {
        Color c = fadeImage.color;
        c.a = 0f;
        fadeImage.color = c;
    }
    //we overlap it to black basically.
    public IEnumerator FadeToBlack()
    {
        float elapsedTime = 0f;
        Color c = fadeImage.color;
        c.a = 1.0f;
        fadeImage.color = c;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            c.a = 1.0f - Mathf.Clamp01(elapsedTime / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
    }
}
