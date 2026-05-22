using UnityEngine;

public class PlayerBase : MonoBehaviour
{

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private Vector3 faceLeft = new Vector3(-1f, 1f, 1f);
    private Vector3 faceRight = new Vector3(1f, 1f, 1f);

    //keycodes for two player
    [Header("Input")]
    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode jumpKey;
    public KeyCode interactKey;

    [Header("Ground Check")]
    //groundcheck variables
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    //tells unity what layer counts as ground
    public LayerMask groundLayer;

    protected Rigidbody2D rb;
    protected bool jumpPressed;
    protected bool isGrounded;

    protected virtual void Start()
    {
        //getting rigidbody2d component attached to gameobjs
        rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKeyDown(jumpKey))
        {
            OnJumpPressed();
        }

        if (Input.GetKeyDown(interactKey))
        {
            OnInteractPressed();
        }
    }

    protected virtual void FixedUpdate()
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

    protected virtual void OnJumpPressed()
    {
        if (isGrounded)
        {
            jumpPressed = true;
        }
    }

    protected virtual void OnInteractPressed()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.5f, LayerMask.GetMask("Interactable"));
        if (hit != null)
        {
            Lever lever = hit.GetComponent<Lever>();
            if (lever != null)
            {
                lever.OnInteract();
            }

            ExitPortal portal = hit.GetComponent<ExitPortal>();
            if (portal != null)
            {
                portal.TryEnterPortal();
                return;
            }
        }
    }

}