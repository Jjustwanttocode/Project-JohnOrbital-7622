using UnityEngine;

public class PuzzleCompleteTrigger : MonoBehaviour
{
    [Header("Link the Boss Here")]
    public BossWall advancingBoss;

    private bool puzzleSolved = false;

    public void CompletePuzzle()
    {
        if (!puzzleSolved && advancingBoss != null)
        {
            puzzleSolved = true;
            advancingBoss.RevealNextWeakPoint();

            Debug.Log("Puzzle Solved! Boss is vulnerable");
        }
    }
}
