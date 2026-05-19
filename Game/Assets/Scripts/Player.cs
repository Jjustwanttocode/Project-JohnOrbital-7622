using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private Vector3 faceLeft = new Vector3(-1f, 1f, 1f);
    private Vector3 faceRight = new Vector3(1f, 1f, 1f);

    //keycodes for two player
    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode jumpKey;
    public KeyCode interactKey;

    //groundcheck variables
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    //tells unity what layer counts as ground
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool jumpPressed;
    private bool isGrounded;

    void Start()
    {
        //getting rigidbody2d component attached to gameobjs
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            jumpPressed = true;
        }

        if (Input.GetKeyDown(interactKey))
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.5f, LayerMask.GetMask("Interactable"));  
            if (hit != null)
            {
                Lever lever = hit.GetComponent<Lever>();
                if (lever != null)
                {
                    lever.OnInteract();
                } 
                
            }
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