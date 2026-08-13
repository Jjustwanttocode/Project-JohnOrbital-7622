using UnityEngine;

public class BossTouchTrigger : MonoBehaviour
{
    [Header("Boss Here")]
    public BossWall advancingBoss;

    private bool hasBeenTouched = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasBeenTouched && other.CompareTag("Player"))
        {
            hasBeenTouched = true;
            if (advancingBoss != null)
            {
                advancingBoss.RevealNextWeakPoint();
                Debug.Log("puzzle complete weakpoint reveal!");
            }
        }
    }

    public void ResetTrigger()
    {
        hasBeenTouched = false;
    }
}
