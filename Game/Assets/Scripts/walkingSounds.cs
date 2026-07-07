using UnityEngine;
using System.Collections;

public class walkingSounds : MonoBehaviour
{
    [Header("Walk Sounds")]
    public AudioClip[] walkSounds;

    [Header("Timing")]
    public float Delay = 0.5f;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float volume = 0.5f;

    private int previousIndex = -1;
    private int index;
    private bool walking;
    private Coroutine walkingCoroutine;
    

    private IEnumerator WalkLoop()
    {
        
        while (walking)
        {
            do
            {
                index = Random.Range(0, walkSounds.Length);
            }
            while (walkSounds.Length > 1 && index == previousIndex);

            previousIndex = index;

            SoundManager.instance.PlaySound(walkSounds[index], volume);
            
            Debug.Log($"Waiting {Delay} seconds");
            yield return new WaitForSeconds(Delay);
            Debug.Log($"Waited {Delay} seconds");
        }
        
    }
    
    public void walkStart()
    {
        Debug.Log($"walkStart");
        if (walking)
            return;

        walking = true;
        walkingCoroutine = StartCoroutine(WalkLoop());
    }
    public void walkStop()
    {
        Debug.Log($"walkStop");
        if (!walking)
            return;

        walking = false;
        
        if (walkingCoroutine != null)
        {
            StopCoroutine(walkingCoroutine);
            walkingCoroutine = null;
        }
        
    }
}
