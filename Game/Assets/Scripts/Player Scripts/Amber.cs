using UnityEngine;

public class Amber : PlayerBase, IVolumeAdjustable
{
    [Header("Interact")]
    public float interactRange = 1f;
    public Myst myst;
    [SerializeField] private KeyCode flame;
    [SerializeField] private GameObject flamethrowerHitbox;
    [SerializeField] private Flamethrower flamethrower;
    private bool isPushing = false;
    private float currenSpeed;
    private Boulder currenBoulder;
    private AudioSource audioSource;
    public AudioClip JumpSFX;

    protected override void Start()
    {
        base.Start();
        currenSpeed = base.moveSpeed;
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    protected override void OnInteractPressed()
    {
        base.OnInteractPressed();

        //need to check again, because idw to change OnInteract to a boolean for defensive coding
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.5f, LayerMask.GetMask("Interactable"));
        if (hit != null) return;

        if (myst != null)
        {
            float dist = Vector2.Distance(transform.position, myst.transform.position);
            Debug.Log("Interact pressed");
            if (dist <= interactRange)
            {
                myst.ActivateSteam();
                return;
            }
        }
    }
    protected override void Update()
    {
        base.Update();
        anim.SetBool("fire", Input.GetKey(flame));
        if (Input.GetKeyDown(flame))
        {
            flamethrowerHitbox.SetActive(true);
            flamethrower.startFlame();
        }

        if (Input.GetKeyUp(flame))
        {
            flamethrowerHitbox.SetActive(false);
            flamethrower.stopFlame();
        }
    }

    protected override void FixedUpdate()
    {
        base.moveSpeed = isPushing ? 1f : currenSpeed;
        base.FixedUpdate();
        anim.SetBool("push", isPushing);
    }

    //Boulder pushing logic: Amber's script detects and pushes and Boulder just has its ownn move method
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Boulder"))
        {
            isPushing = true;
            currenBoulder = collision.gameObject.GetComponent<Boulder>();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Boulder"))
        {
            isPushing = false;
            
            if (currenBoulder != null)
            {
                currenBoulder.StopPush();
            }
            currenBoulder = null;
        }
    }
    
    //to ensue Amber doesn't move slowly on top of the boulder
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Boulder")) return;

        Boulder boulder = collision.gameObject.GetComponent<Boulder>();

        bool pushing = false;
        float pushSpeed = 0f;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.x < -0.5f && Input.GetKey(rightKey))
            {
                pushing = true;
                pushSpeed = base.moveSpeed;
                break;
            }

            if (contact.normal.x > 0.5f && Input.GetKey(leftKey))
            {
                pushing = true;
                pushSpeed = -base.moveSpeed;
                break;
            }
        }

        isPushing = pushing;

        if (pushing)
        {
            boulder.Push(pushSpeed);
        }
        else
        {
            boulder.StopPush();
        }
    }
    protected override void OnJumpPressed()
    {
        
        audioSource.pitch = 1f + Random.Range(-0.4f, -0.6f);
        audioSource.PlayOneShot(JumpSFX);
        base.OnJumpPressed();
        
        //SoundManager.instance.PlaySound(JumpSFX, -0.6f, -0.4f);
    }
    public void setVolume(float value)
    {
        audioSource.volume = value;
    }


    
    
}
