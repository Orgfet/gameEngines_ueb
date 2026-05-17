using UnityEngine;
/**
 * Verwaltung der Audio
 * 
 * @author Martin Nguyen
 */
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip sfxClip;

    // Start is called before the first frame update
    void Start()
    {
        musicSource.clip = musicClip;
        musicSource.Play();
    }
    /// <summary>
    /// Spielt einen SOundeffekt ab beim Klicken
    /// </summary>
    public void OnClicked()
    {
        sfxSource.clip = sfxClip;
        sfxSource.Play();
    }

}
