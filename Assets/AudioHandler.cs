using UnityEngine;

public class AudioHandler : MonoBehaviour
{
    public AudioClip startSound;
    public AudioClip gameMusic;
    public AudioClip winNoise;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        audioSource.PlayOneShot(startSound);
        audioSource.clip = gameMusic;
        audioSource.loop = true;
        audioSource.Play();
    }

    // Update is called once per frame
    public void PlayWinMusic()
    {
        audioSource.Stop();
        audioSource.clip = winNoise;
        audioSource.loop = false;
        audioSource.Play();
    }
}
