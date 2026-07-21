using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int checkpointIndex;
    private bool activated = false;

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

        Debug.Log("Checkpoint Activated");
        GetComponent<SpriteRenderer>().color = Color.green;
    }
}
