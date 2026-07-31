using UnityEngine;

public class Myst : PlayerBase, IVolumeAdjustable
{
    [Header("Steam Settings")]
    public float steamDuration = 3.3f;
    public float floatGravityScale = 0f;
    public float brakeForce = 4f;
    public KeyCode test;
    public KeyCode moveDown;
    public float steamSpeed;

    private float defaultGravityScale;
    private bool isSteam = false;
    private float steamTimer = 0f;
    public AudioSource audioSource;
    public AudioClip JumpSFX;
    [SerializeField] private KeyCode spray;
    [SerializeField] private Watersprout Watersprout;
    [SerializeField] private GameObject WatersproutObject;

    protected override void Start()
    {
        base.Start();
        defaultGravityScale = rb.gravityScale;
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    protected override void Update()
    {
        base.Update();
        if (isSteam)
        {
            steamTimer -= Time.deltaTime;
            if (steamTimer <= 0f)
            {
                RevertToNormal();
            }

            float moveInput = 0f;
            if (Input.GetKey(moveDown))
            {
                moveInput = -1f;
            }
            rb.linearVelocity = new Vector2(rb.linearVelocityX, steamSpeed * moveInput);

            if (Input.GetKey(base.jumpKey))
            {
                moveInput = 1f;
            }
            rb.linearVelocity = new Vector2(rb.linearVelocityX, steamSpeed * moveInput);

        }
        if (Input.GetKeyDown(test))
        {
            ActivateSteam();
        }

        anim.SetBool("WaterSprout", Input.GetKey(spray));
        if (Input.GetKeyDown(spray) && isSteam == false)
        {
            WatersproutObject.SetActive(true);
            Watersprout.startSpray();
        }
        if (Input.GetKeyUp(spray) || isSteam == true)
        {
            WatersproutObject.SetActive(false);
            Watersprout.stopSpray(); 
        }
    }

    public bool getSteam()
    {
        return isSteam;
    }

    public void setVolume(float value)
    {
        audioSource.volume = value;
    }

    public void ActivateSteam()
    {
        isSteam = true;
        anim.SetBool("steam", isSteam);
        steamTimer = steamDuration;
        rb.gravityScale = floatGravityScale;
        Debug.Log($"[Myst] Steam activated. Timer start at {steamTimer} secs");
    }
    public void RevertToNormal()
    {
        isSteam = false;
        anim.SetBool("steam", isSteam);
        steamTimer = 0f;
        rb.gravityScale = defaultGravityScale;
        Debug.Log("[Myst] Revert back to solid normal");
    }

    protected override void OnJumpPressed()
    {
        if (isSteam)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -brakeForce);
        }
        else
        {
            
            audioSource.pitch = 1f + Random.Range(0.6f, 0.8f);
            audioSource.PlayOneShot(JumpSFX);
            base.OnJumpPressed();
            
            //SoundManager.instance.PlaySound(JumpSFX, 0.6f, 0.8f);
        } 

    }

    protected override void FixedUpdate()
    {
        if (isSteam)
        {
            base.isGrounded = false;
        }
        base.FixedUpdate();
    }
}
