using UnityEngine;

public class Flamethrower : MonoBehaviour
{    public Myst myst;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Myst steam = other.GetComponent<Myst>();

        if (steam != null)
        {
            steam.ActivateSteam();
        }
    }
}
