using UnityEngine;

public class WaterTrapBeta : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        Amber amber = other.GetComponent<Amber>();
        if (amber == null)
        {
            return;
        }

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.Die();
        }

    }
}
