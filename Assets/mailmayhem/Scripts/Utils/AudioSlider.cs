using UnityEngine;

public class AudioSlider : MonoBehaviour
{
    private AudioSource[] audioSources;
    public float globalVolume = 0.4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSources = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach(AudioSource audioSource in audioSources) {
            audioSource.volume = globalVolume;
        }
    }

    // Update is called once per frame
    public void UpdateVolume(float newVolume)
    {
        globalVolume = newVolume;
        foreach(AudioSource audioSource in audioSources) {
            audioSource.volume = globalVolume;
        }
    }
}
