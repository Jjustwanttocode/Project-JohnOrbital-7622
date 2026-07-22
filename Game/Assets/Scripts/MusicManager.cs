using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance
    {
        get;
        private set;
    }
    public AudioClip[] musicTracks;

    private AudioSource audioSource;
    private int previousIndex = -1;
    public float minDelay = 5f;
    public float maxDelay = 15f;
    private int index;

    //change this to singleton
    void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);
        

        audioSource = GetComponent<AudioSource>();
        audioSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        //LoadVolume();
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

    
    public void SetMusicVolume(float volume)
    {
        audioSource.volume = volume;
        //PlayerPrefs.SetFloat("MusicVolume", volume);
        //PlayerPrefs.Save();
    }

    /*

    private void LoadVolume()
    {
        float saved = PlayerPrefs.GetFloat("MusicVolume", 1f);
        audioSource.volume = saved;
    }

    public void OnMusicVolumeChanged(float value)
    {
        Debug.Log("Slider moved: " + value);
        if (MusicManager.Instance != null)
        {
            Debug.Log("MusicManager found, setting volume");
            MusicManager.Instance.SetMusicVolume(value);
        }
        else
        {
            Debug.LogWarning("Music Manager is NULL");
        }
    }
    */
}
