using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public MonoBehaviour[] targets;
    private int playersOnPP = 0;

    public void NotifyTargets(bool activated)
    {
        /* This is an optimization of
        {
            IActivatable target = t as IActivatable;
            if (target != null)
            {
                target.SetActivated(isActivated);
            }
        }
        */
        foreach (var t in targets)
        {
            (t as IActivatable)?.SetActivated(activated);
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
