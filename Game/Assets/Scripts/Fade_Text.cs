using UnityEngine;
using TMPro;
using System.Collections;

public class FadeText : MonoBehaviour
{
    private TextMeshProUGUI textComponent;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();

        Color c = textComponent.color;
        c.a = 0;
        textComponent.color = c;
    }

    public void FadeIn(float duration = 1f)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeTo(1f, duration));
    }

    public void FadeOut(float duration = 1f)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeTo(0f, duration));
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = textComponent.color.a;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            Color c = textComponent.color;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            textComponent.color = c;

            yield return null;
        }

        Color finalColor = textComponent.color;
        finalColor.a = targetAlpha;
        textComponent.color = finalColor;
    }
}
