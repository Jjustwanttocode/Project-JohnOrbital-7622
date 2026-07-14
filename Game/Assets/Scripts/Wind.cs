using UnityEngine;

public class Wind : MonoBehaviour
{
    [SerializeField] private float windStrength = 15f;
    public Myst myst;
    public Amber amber;
    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerBase player = other.GetComponent<PlayerBase>();
        if (player == null)
            return;
        if (player is Myst)
        {
            Myst temp = other.GetComponent<Myst>();
            if (!temp.getSteam())
                return;
            Rigidbody2D rb = temp.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Debug.Log($"pushing now");
                rb.AddForce(-(Vector2)transform.right * windStrength, ForceMode2D.Force);
            }
        }
        else
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.Die();
            }
        }
        
    }
}
