using UnityEngine;

public class Lever : MonoBehaviour
{
    public MonoBehaviour[] targets;
    private bool isActivated = false;
    public AudioClip SFX;

    public void OnInteract()
    {
        isActivated = !isActivated;
        Debug.Log($"[Lever] Toggled and isActivated = {isActivated}");

        SoundManager.instance.PlaySound(SFX, -0.2f, 0.2f);

        foreach (var t in targets)
        {
            if (t != null)
            {
                IToggleable tracker = t.GetComponent<IToggleable>();
                if (tracker != null)
                    LevelManager.Instance.NotifyActivation(tracker, isActivated);
            }
        }
    }
}
