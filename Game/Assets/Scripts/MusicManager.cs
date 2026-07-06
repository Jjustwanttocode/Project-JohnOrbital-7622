using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public AudioClip[] musicTracks;

    private AudioSource audioSource;
    private int previousIndex = -1;
    public float minDelay = 5f;
    public float maxDelay = 15f;
    private int index;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        StartCoroutine(PlayMusic());
    }

    IEnumerator PlayMusic()
    {
        while (true)
        {
            float waitTime = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);

            do
            {
                index = Random.Range(0, musicTracks.Length);
            }
            while (musicTracks.Length > 1 && index == previousIndex);
            previousIndex = index;

            audioSource.clip = musicTracks[index];
            audioSource.Play();

            yield return new WaitWhile(() => audioSource.isPlaying);
        }
    }
}
