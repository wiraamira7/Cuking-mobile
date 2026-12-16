using UnityEngine;

public class PutarAudio : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioSource audioSource;
    void Start()
    {
        audioSource.Play();
    }
}
