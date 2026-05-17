using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/**
 * Verwaltung von Lautstärkeeinstellung
 * 
 * @author Martin Nguyen
 */
public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    /// <summary>
    /// Setzt die Musiklautstärke linear um
    /// </summary>
    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        audioMixer.SetFloat("Music", Mathf.Log10(volume)*20);
    }

    /// <summary>
    /// Setzt die Gesamtlautstärke linear um
    /// </summary>
    public void SetMasterVolume()
    {
        float volume = masterSlider.value;
        audioMixer.SetFloat("Master", Mathf.Log10(volume) * 20);
    }

    /// <summary>
    /// Setzt die SFX-Lautstärke linear um
    /// </summary>
    public void SetSFXVolume()
    {
        float volume = sfxSlider.value;
        audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);
    }
}
