using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//replacing ActivationTracker longrun wise
public class LevelManager : MonoBehaviour
{
    //didnt know C# can do this not like Java, like a struct?
    public static LevelManager Instance
    {
        get;
        private set;
    }

    [Header("Players")]
    public PlayerHealth player1HP;
    public PlayerHealth player2HP;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;
    public int currentCheckpointIndex = 0;

    [Header("Level Elements")]
    public BossWall levelBoss;

    private bool isGameOver = false;

    private Dictionary<IToggleable, int> activationCounts = new Dictionary<IToggleable, int>();

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void NotifyActivation(IToggleable target, bool activated)
    {
        if (!activationCounts.ContainsKey(target))
        {
            activationCounts[target] = 0;
        }

        if (activated)
        {
            activationCounts[target]++;
            //added testing
            Debug.Log($"[LevelManager] {target} activated - Count Now {activationCounts[target]}");

            if (activationCounts[target] == 1)
            {
                if (target != null)
                {
                    target.OnTurnOn();
                    Debug.Log($"[LevelManager] {target} turned on");
                }
            }
        } 
        else
        {
            activationCounts[target] = Mathf.Max(0, activationCounts[target] - 1);
            Debug.Log($"[LevelManager] {target} deactivated - Count Now {activationCounts[target]}");

            if (activationCounts[target] == 0)
            {
                if (target != null)
                {
                    target.OnTurnOff();
                    Debug.Log($"[LevelManager] {target} turned off");
                }    
            }
        }
    }

    public void OnPlayerDied()
    {
        if (isGameOver)
        {
            return;
        }

        Debug.Log("[LevelManager] Player died, starting respawn sequence...");
        isGameOver = true;
        StartCoroutine(RespawnSequence());
    }

    private IEnumerator RespawnSequence()
    {
        // wait for death animation + respawn delay
        yield return new WaitForSeconds(0.4f + 1.0f);
        Debug.Log("[LevelManager] Respawning players");
        Vector3 spawnPos = spawnPoints[currentCheckpointIndex].position;

        StartCoroutine(player1HP.Respawn(spawnPos - new Vector3(0.1f, 0f, 0f)));
        StartCoroutine(player2HP.Respawn(spawnPos));

        if (levelBoss != null)
        {
            levelBoss.ResetBoss();
        }

        isGameOver = false;

        BossTouchTrigger[] allTouchCircles = FindObjectsByType<BossTouchTrigger>(FindObjectsSortMode.None);
        foreach (BossTouchTrigger circle in allTouchCircles)
        {
            circle.ResetTrigger();
        }

        isGameOver = false;
    }

    public void ActivateCheckpoints(int index)
    {
        if (index < 0 || index >= spawnPoints.Length)
        {
            Debug.LogWarning($"[LevelManager] Checkpoint index {index} out of range (spawnPoints has {spawnPoints.Length} elements).");
            return;
        }
        if (index > currentCheckpointIndex)
        {
            currentCheckpointIndex = index;
        }
    }

    public bool AreAllPlayersAlive()
    {
        return !player1HP.isDead && !player2HP.isDead;
    }
}
