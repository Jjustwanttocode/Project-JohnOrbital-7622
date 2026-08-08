using UnityEngine;
using System;
public class BossWeakPoint : MonoBehaviour
{
    public enum RequiredAttack {Fire, Water};
    public RequiredAttack requiredAttack;

    public event Action<BossWeakPoint> OnHit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (requiredAttack == RequiredAttack.Fire)
        {
            Flamethrower fireAttack = other.GetComponent<Flamethrower>();
            if (fireAttack != null)
            {
                OnHit?.Invoke(this);

                GetComponent<Collider2D>().enabled = false;
            }
        }
        else if (requiredAttack == RequiredAttack.Water)
        {
            Watersprout waterAttack = other.GetComponent<Watersprout>();
            if (waterAttack != null)
            {
                OnHit?.Invoke(this);

                GetComponent<Collider2D>().enabled = false;
            }
        }
    }
}
