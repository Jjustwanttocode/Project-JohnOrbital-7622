using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public static SettingsMenu Instance { get; private set; }

    [Header("Panels")]
    public GameObject settingsMenuObject;
    public GameObject previousMenu;

    [Header("Volume Controls")]
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public AudioClip SFX;

    void OnEnable()
    {
        SoundManager.instance.PlaySound(SFX);
        LoadCurrentVolumes();
    }

    private void LoadCurrentVolumes()
    {
        musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    public void OnMusicVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.SetMusicVolume(value);
        }
    }

    public void OnSFXVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("SFXVolume", value);
        if (SoundManager.instance != null)
        {
            SoundManager.instance.SetVolume(value);
            setVolume<Myst>(value);
            setVolume<Amber>(value);
            setVolume<Flamethrower>(value);
            setVolume<Watersprout>(value);
        }
    }

    private void setVolume<T>(float value) where T : MonoBehaviour, IVolumeAdjustable
    {
        foreach (T thing in FindObjectsOfType<T>())
            {
                thing.setVolume(value);
            }   
    }



    public void OnBackPressed()
    {
        PlayerPrefs.Save();
        settingsMenuObject.SetActive(false);
        SoundManager.instance.PlaySound(SFX);
        if (previousMenu != null)
        {
            previousMenu.SetActive(true);
        }
    }
    
}