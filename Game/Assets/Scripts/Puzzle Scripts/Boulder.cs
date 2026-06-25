using UnityEngine;

public class Boulder : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Push(float horizontalSpeed)
    {
        rb.linearVelocity = new Vector2(horizontalSpeed, rb.linearVelocity.y);
    }

    public void StopPush()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }
    
}
