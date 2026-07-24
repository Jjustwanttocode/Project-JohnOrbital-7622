using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int checkpointIndex;
    private bool activated = false;
    private Animator anim;
    public AudioClip SFX;

    public void Start()
    {
        anim = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[Checkpoint] Trigger entered by: {other.name}, tag: {other.tag}");

        if (activated)
        {
            return;
        }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (LevelManager.Instance == null)
        {
            Debug.LogWarning("[Checkpoint] LevelManager missing!");
            return;
        }

        LevelManager.Instance.ActivateCheckpoints(checkpointIndex);
        activated = true;
        anim.SetBool("Activated", activated);
        SoundManager.instance.PlaySound(SFX, 0.25f);

        Debug.Log("Checkpoint Activated");
        //GetComponent<SpriteRenderer>().color = Color.green;
    }
}
