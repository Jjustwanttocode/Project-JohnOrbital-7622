using UnityEngine;
using System.Collections;
public class BossWall : MonoBehaviour
{
    [Header("Movement")]
    public float advanceSpeed = 1f;
    public Transform[] weakPoints;

    [Header("Health")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("Exit Portal")]
    public GameObject exitPortal;
    private BossState state = BossState.Advancing;
    private BossWeakPoint[] weakPointScripts;
    private int currentWeakPointIndex = 0;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;

        if (exitPortal != null)
        {
            exitPortal.SetActive(false);
        }

        currentHealth = maxHealth;
        weakPointScripts = GetComponentsInChildren<BossWeakPoint>(true);

        foreach (var wp in weakPointScripts)
        {
            wp.gameObject.SetActive(false);
            wp.OnHit += HandleWeakPointHit;
        }
    }

    public void ResetBoss()
    {
        transform.position = startPosition;
        currentHealth = maxHealth;
        currentWeakPointIndex = 0;
        state = BossState.Advancing;

        if (exitPortal != null)
        {
            exitPortal.SetActive(false);
        }

        foreach (var wp in weakPointScripts)
        {
            wp.gameObject.SetActive(false);
        }

        Debug.Log("Boss reset to starting position");

    }

    public void RevealNextWeakPoint()
    {
        if (currentWeakPointIndex < weakPointScripts.Length)
        {
            weakPointScripts[currentWeakPointIndex].gameObject.SetActive(true);
            Debug.Log("Weakpoint Revealed");
        }
    }

    void Update()
    {
        if (state == BossState.Advancing)
        {
            transform.position += Vector3.right * advanceSpeed * Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            RevealNextWeakPoint();
        }
    }

    private void HandleWeakPointHit(BossWeakPoint hitPoint)
    {
        currentHealth--;
        Debug.Log("Weakpoint Hit! Current Health:" + currentHealth);

        hitPoint.gameObject.SetActive(false);
        currentWeakPointIndex++;
           
        if (currentHealth <= 0)
        {
            Defeat();
        } 
        else
        {
            StartCoroutine(StaggerSequence());
        }
    }

    private IEnumerator StaggerSequence()
    {
        state = BossState.Staggered;
        //stagger anim goes here.
        yield return new WaitForSeconds(1f);
        state = BossState.Advancing;
    }

    private void Defeat()
    {
        state = BossState.Defeated;
        if (exitPortal != null)
        {
            exitPortal.SetActive(true);
        }
        Debug.Log("Boss Defeated!");
        //Boss defeat anim here.
    }
}
