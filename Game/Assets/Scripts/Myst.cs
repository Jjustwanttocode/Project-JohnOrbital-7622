using UnityEngine;

public class Myst : PlayerBase
{
    [Header("Steam Settings")]
    public float steamDuration = 3.3f;
    public float floatGravityScale = -0.4f;
    public float brakeForce = 4f;

    private float defaultGravityScale;
    private bool isSteam = false;
    private float steamTimer = 0f;

    protected override void Start()
    {
        base.Start();
        defaultGravityScale = rb.gravityScale;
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
        }
    }
    public void ActivateSteam()
    {
        isSteam = true;
        steamTimer = steamDuration;
        rb.gravityScale = floatGravityScale;
    }
    private void RevertToNormal()
    {
        isSteam = false;
        steamTimer = 0f;
        rb.gravityScale = defaultGravityScale;
    }

    protected override void OnJumpPressed()
    {
        if (isSteam)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -brakeForce);
        }
        else
        {
            base.OnJumpPressed();
        }

    }
}
