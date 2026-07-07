using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public MonoBehaviour[] targets;
    private int playersOnPP = 0;
    public AudioClip SFX;

    void NotifyTargets(bool activated)
    {
        foreach (var t in targets)
        {
            if (t != null)
            {
                IToggleable tracker = t.GetComponent<IToggleable>();
                if (tracker != null)
                {
                    LevelManager.Instance.NotifyActivation(tracker, activated);
                }
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Boulder"))
        {
            playersOnPP++;
            Debug.Log($"[PressurePlate] Player entered plate, {playersOnPP} player(s) on plate");
            SoundManager.instance.PlaySound(SFX, -0.2f, 0.2f);
            if (playersOnPP == 1)
            {
                NotifyTargets(true);
            }
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    { 
        if (other.CompareTag("Player") || other.CompareTag("Boulder"))
        {
            playersOnPP--;
            Debug.Log($"[PressurePlate] Player left plate, {playersOnPP} player(s) on plate");
            SoundManager.instance.PlaySound(SFX, -0.2f, 0.2f);
            if (playersOnPP == 0)
            {
                NotifyTargets(false);
            }
        }
    }

}
