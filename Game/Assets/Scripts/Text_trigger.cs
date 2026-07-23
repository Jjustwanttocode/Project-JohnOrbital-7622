using UnityEngine;

public class Tutorial_trigger : MonoBehaviour
{
    public GameObject tutorialText;

    private void Start()
    {
        if (tutorialText == null) return;
        tutorialText.GetComponent<FadeText>().FadeOut();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (tutorialText == null || other == null) return;

        Debug.Log("Entered: " + other.name);
        if (other.CompareTag("Player"))
        {
            tutorialText.GetComponent<FadeText>().FadeIn();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (tutorialText == null || other == null) return;

        Debug.Log("Exited: " + other.name);
        if (other.CompareTag("Player"))
        {
            tutorialText.GetComponent<FadeText>().FadeOut();
        }
    }
}
