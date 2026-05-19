using UnityEngine;
using UnityEngine.UI;

public class Door : MonoBehaviour, IActivatable
{
    private Collider2D doorCollider;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        doorCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    public void SetActivated(bool activated)
    {
        //activated = open = collider/sprite off
        doorCollider.enabled = !activated;   // true = open = collider OFF
        spriteRenderer.enabled = !activated;
    }   
   
}
