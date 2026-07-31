using UnityEngine;

public class Flamethrower : MonoBehaviour, IVolumeAdjustable
{   public Myst myst;
    public AudioClip SFX;
    private AudioSource audioSource;
    private bool isFlaming;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void startFlame()
    {
        if (isFlaming)
            return;

        isFlaming = true;
        audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        audioSource.PlayOneShot(SFX);
    }

    public void stopFlame()
    {
        if (!isFlaming)
            return;

        isFlaming = false;
        audioSource.Stop();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Myst steam = other.GetComponent<Myst>();

        if (steam != null)
        {
            steam.ActivateSteam();
        }
    }
    public void setVolume(float value)
    {
        audioSource.volume = value;
    }

}
