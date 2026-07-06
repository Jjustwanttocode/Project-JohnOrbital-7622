using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public bool isDead
    {
        get;
        private set;
    } = false;

    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    private Rigidbody2D rb;
    public AudioClip SFX;

    public void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Die()
    {
        //if dead dont die again.
        if (isDead)
        {
            return;
        }
        Debug.Log("[PlayerHealth] player has died.");
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        isDead = true;

        yield return new WaitForSeconds(0.4f);

        spriteRenderer.enabled = false;
        playerCollider.enabled = false;
        rb.simulated = false;
        SoundManager.instance.PlaySound(SFX);

        if (LevelManager.Instance == null)
        {
            Debug.LogWarning("[PlayerHealth] LevelManager missing from scene!");
            yield break;
        }

        LevelManager.Instance.OnPlayerDied();
    }

    //must change from transform to vector3 to prevent player merging on respawn
    public IEnumerator Respawn(Vector3 spawnPoint)
    {
        yield return null;

        isDead = false;
        transform.position = spawnPoint;

        //im gonna force them to look right upon respawn
        transform.localScale = new Vector3(4f, 4f, 4f);
        rb.linearVelocity = Vector2.zero;

        spriteRenderer.enabled = true;
        playerCollider.enabled = true;
        rb.simulated = true;
        Debug.Log($"[PlayerHealth] Player respawned at {spawnPoint}");
    }
}
