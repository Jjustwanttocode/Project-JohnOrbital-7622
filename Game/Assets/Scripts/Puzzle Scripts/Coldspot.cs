using UnityEngine;

public class Coldspot : MonoBehaviour
{
    public Myst myst;
    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerBase player = other.GetComponent<PlayerBase>();
        if (player == null)
            return;
        if (player is Myst)
        {
            Myst steam = other.GetComponent<Myst>();

            if (steam != null)
            {
                Debug.Log($"cooling now");
                steam.RevertToNormal();
            }
        }        
    }
}