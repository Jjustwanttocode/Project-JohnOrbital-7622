using UnityEngine;

public class Lever : MonoBehaviour
{
    public MonoBehaviour[] targets;
    private bool isActivated = false;
    public AudioClip SFX;
    public Sprite activeSprite;
    public Sprite deactivatedSprite;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void OnInteract()
    {
        isActivated = !isActivated;
        Debug.Log($"[Lever] Toggled and isActivated = {isActivated}");

        SoundManager.instance.PlaySound(SFX, -0.2f, 0.2f);
        if (activeSprite != null )
        {
            if (spriteRenderer.sprite == deactivatedSprite)
            {
                spriteRenderer.sprite = activeSprite;
            }
            else
            {
                spriteRenderer.sprite = deactivatedSprite;
            }
            
        }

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
