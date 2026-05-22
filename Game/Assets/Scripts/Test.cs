// SceneIntro.cs
using UnityEngine;
using System.Collections;

public class SceneIntro : MonoBehaviour
{
    public ScreenFade screenFade;

    IEnumerator Start()
    {
        if (screenFade != null)
            yield return StartCoroutine(screenFade.FadeToBlack());
    }
}