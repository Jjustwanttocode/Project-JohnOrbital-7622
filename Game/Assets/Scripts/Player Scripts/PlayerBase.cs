using UnityEngine;

public class PlayerBase : MonoBehaviour
{

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private Vector3 faceLeft = new Vector3(-4f, 4f, 4f);
    private Vector3 faceRight = new Vector3(4f, 4f, 4f);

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
    protected Animator anim;
    protected bool jumpPressed;
    protected bool isGrounded;
    public walkingSounds walkingSounds;

    protected virtual void Start()
    {
        //getting rigidbody2d component attached to gameobjs
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKeyDown(jumpKey) && isGrounded)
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

        if (moveInput != 0 && isGrounded)
        {
            walkingSounds.walkStart();
        }
        else 
        {
            walkingSounds.walkStop();
        }

        /*
        if (jumpPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            jumpPressed = false;
        }
        */
        anim.SetBool("walk", Input.GetKey(leftKey) || Input.GetKey(rightKey));
        anim.SetBool("grounded", isGrounded);
    }

    protected virtual void OnJumpPressed()
    {
        //if (isGrounded){ jumpPressed = true; }
        rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
        isGrounded = false;
    }

    protected virtual void OnInteractPressed()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 1.0f, LayerMask.GetMask("Interactable"));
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