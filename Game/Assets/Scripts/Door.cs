using UnityEngine;

public class Door : MonoBehaviour, IToggleable
{
    private Collider2D doorCollider;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        doorCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    public void OnTurnOn()
    {
        doorCollider.enabled = false;
        spriteRenderer.enabled = false;
    }

    public void OnTurnOff()
    {
        doorCollider.enabled = true;
        spriteRenderer.enabled = true;
    }
}
