using UnityEngine;

public class Door : MonoBehaviour, IToggleable
{
    private Collider2D doorCollider;
    private SpriteRenderer spriteRenderer;
    public bool isActivated;
    public AudioClip SFX;

    void Start()
    {
        doorCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        doorCollider.enabled = isActivated;
        spriteRenderer.enabled = isActivated;
    }
    
    public void OnTurnOn()
    {
        isActivated = !isActivated;
        doorCollider.enabled = isActivated;
        spriteRenderer.enabled = isActivated;
        SoundManager.instance.PlaySound(SFX, -0.2f, 0.2f);
    }

    public void OnTurnOff()
    {
        isActivated = !isActivated;
        doorCollider.enabled = isActivated;
        spriteRenderer.enabled = isActivated;
        SoundManager.instance.PlaySound(SFX, -0.2f, 0.2f);
    }
}
