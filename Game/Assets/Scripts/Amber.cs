using UnityEngine;

public class Amber : PlayerBase
{
    [Header("Interact")]
    public float interactRange = 1f;
    public Myst myst;

    protected override void OnInteractPressed()
    {
        if (myst != null)
        {
            float dist = Vector2.Distance(transform.position, myst.transform.position);
            Debug.Log("Interact pressed");
            if (dist <= interactRange)
            {
                myst.ActivateSteam();
                return;
            }
        }

        base.OnInteractPressed();
    }
}
