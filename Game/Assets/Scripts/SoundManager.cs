using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance { //singleton pattern
        get; 
        private set;
    }
    private AudioSource source;
    private void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
        source.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        /* this is to make this object persist through scene changes, supposed to be for a song that plays through the level
        but I thought of making one or a few songs instead.
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        */
    }

    public void SetVolume(float value)
    {
        source.volume = value;
    }

    public void PlaySound(AudioClip _sound, float range1, float range2)
    {
        source.pitch = 1f + Random.Range(range1, range2);
        source.PlayOneShot(_sound);
    }
    public void PlaySound(AudioClip _sound, float vol)
    {
        source.pitch = 1f;
        source.PlayOneShot(_sound, vol);
    }
    public void PlaySound(AudioClip _sound)
    {
        source.pitch = 1f;
        source.PlayOneShot(_sound);
    }
    public void Stop()
    {
        source.Stop();
    }
}
