using UnityEngine;
using System.Collections;

public class AmbientSoundManager : MonoBehaviour
{    
    [Header("Bird Sounds")] //birds for now maybe when city will change
    public AudioClip[] birdCalls;

    [Header("Timing")]
    public float minDelay = 1f;
    public float maxDelay = 5f;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float volume = 0.5f;

    private AudioSource audioSource;

    private int previousIndex = -1;
    private int index;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        StartCoroutine(PlayBirdCalls());
    }

    IEnumerator PlayBirdCalls()
    {
        while (true)
        {
            float waitTime = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);

            do // just so the same sound isn't played twice in a row
            {
                index = Random.Range(0, birdCalls.Length);
            }
            while (birdCalls.Length > 1 && index == previousIndex);
            previousIndex = index;

            audioSource.pitch = Random.Range(0.9f, 1.1f);
            float randomVolume = Random.Range(0.4f, 0.7f);
            audioSource.PlayOneShot(birdCalls[index], randomVolume);
        }
    }
}
