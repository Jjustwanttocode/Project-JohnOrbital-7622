using UnityEngine;

public class Lever : MonoBehaviour
{
    public MonoBehaviour[] targets;
    private bool isActivated = false;

    public void OnInteract()
    {
        isActivated = !isActivated;
        foreach (var t in targets)
        {
            if (t != null)
            {
                ActivationTracker tracker = t.GetComponent<ActivationTracker>();
                if (tracker != null)
                    tracker.SetActivated(isActivated);
            }
        }
    }
}
