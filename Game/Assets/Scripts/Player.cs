using UnityEngine;


public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private Vector3 faceLeft = new Vector3(-0.5f, 1f, 1f);
    private Vector3 faceRight = new Vector3(0.5f, 1f, 1f);

    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode jumpKey;

    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool jumpPressed;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            jumpPressed = true;
        }
    }

    void FixedUpdate()
    {
        float moveInput = 0f;
        if (Input.GetKey(leftKey))
        {
            moveInput = -1f;
            transform.localScale = faceLeft;
        }
        
        if (Input.GetKey(rightKey))
        {
            moveInput = 1f;
            transform.localScale = faceRight;
        }
        
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            jumpPressed = false;
        }
    }
}