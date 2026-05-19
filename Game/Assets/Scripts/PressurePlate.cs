using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public ActivationTracker[] targets;
    private int playersOnPP = 0;

    void NotifyTargets(bool activated)
    {
        foreach (var t in targets)
        {
            if (t != null)
            {
                ActivationTracker tracker = t.GetComponent<ActivationTracker>();
                if (tracker != null)
                    tracker.SetActivated(activated);
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playersOnPP++;
            if (playersOnPP > 0)
            {
                NotifyTargets(true);
            }
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    { 
        if (other.CompareTag("Player"))
        {
            playersOnPP--;
            if (playersOnPP == 0)
            {
                NotifyTargets(false);
            }
        }
    }

}
