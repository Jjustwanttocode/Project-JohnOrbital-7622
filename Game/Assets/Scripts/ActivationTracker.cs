using UnityEngine;

public class ActivationTracker : MonoBehaviour, IActivatable
{
    private int activeCount = 0;
    private IToggleable target;

    void Awake()
    {
        target = GetComponent<IToggleable>();
    }

    public void SetActivated(bool activated)
    {
        if (activated)
        {
            activeCount++;

            if (activeCount == 1)
            {
                //only turn on when crossing from 0 to 1, so basically when we have 
                //at least 1 person on the pressure plate.
                if (target != null)
                {
                    target.OnTurnOn();
                }
            }

        } else
        {
            activeCount = Mathf.Max(0, activeCount - 1);

            if (activeCount == 0)
            {
                //defensive check
                if (target != null)
                {
                    target.OnTurnOff();
                } 
            }
        }
    }
}
