using System;
// using Unity.VisualScripting;
using UnityEngine;

public class CollectItems : MonoBehaviour
{
    // AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip successAudioClip;
    public AudioClip failedAudioClip;
    void Start()
    {
        // audioSource = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            AudioSource audioSource = other.gameObject.AddComponent<AudioSource>();
            // AudioSource audioSource = other.AddComponent<AudioSource>();
            audioSource.PlayOneShot(successAudioClip);
            Destroy(gameObject);

        }

        // AudioClip clip = other.tag == "Player" ? successAudioClip : failedAudioClip;
        // AudioSource audioSource = other.AddComponent<AudioSource>();
        // audioSource.clip = clip;
        // audioSource.Play();
        // Destroy(gameObject);

    }
}
