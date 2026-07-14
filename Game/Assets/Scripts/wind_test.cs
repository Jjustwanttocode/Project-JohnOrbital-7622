using UnityEngine;

public class wind_test : MonoBehaviour
{
    [SerializeField] private float windStrength = 15f;
    public Myst myst;

    private void OnTriggerStay2D(Collider2D other)
    {
        Myst player = other.GetComponent<Myst>();

        if (player == null)
            return;

        if (!player.getSteam())
            return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Debug.Log($"pushing now");
            rb.AddForce((Vector2)transform.right * windStrength, ForceMode2D.Force);
        }
    }
}
