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
            IActivatable target = t as IActivatable;
            if (target != null)
            {
                target.SetActivated(isActivated);
            }
        }
    }
}
