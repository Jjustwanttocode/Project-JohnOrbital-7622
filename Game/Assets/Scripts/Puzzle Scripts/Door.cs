using UnityEngine;

public class Door : MonoBehaviour, IToggleable
{
    private Collider2D doorCollider;
    private SpriteRenderer spriteRenderer;
    public bool isActivated;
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
    }

    public void OnTurnOff()
    {
        isActivated = !isActivated;
        doorCollider.enabled = isActivated;
        spriteRenderer.enabled = isActivated;
    }
}
