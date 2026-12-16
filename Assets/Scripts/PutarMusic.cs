using UnityEngine;

public class PutarMusic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioSource audioSource;
    public AudioClip clip;
    public float volume=0.5f;
    void Start()
    {
        audioSource.PlayOneShot(clip, volume);
    }
}
