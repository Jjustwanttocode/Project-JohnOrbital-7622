using UnityEngine;

public class Watersprout : MonoBehaviour, IVolumeAdjustable
{
    public Amber amber;
    public Myst myst;
    public AudioClip SFX;
    private AudioSource audioSource;
    private bool isSpraying;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void startSpray()
    {
        if (isSpraying)
            return;

        isSpraying = true;
        audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        audioSource.PlayOneShot(SFX);
    }

    public void stopSpray()
    {
        if (!isSpraying)
            return;

        isSpraying = false;
        audioSource.Stop();
    }
    public void setVolume(float value)
    {
        audioSource.volume = value;
    }
/*
    private void OnTriggerEnter2D(Collider2D other)
    {
        Amber brother = other.GetComponent<Amber>();
        

        if (brother != null)
        {
            myst.ActivateSteam();
        }
    }
    */
}
