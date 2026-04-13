using UnityEngine;

public class RockAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip golpeSound;
    public AudioClip rotaSound;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // Sonido 2D
    }

    public void PlayGolpe()
    {
        if (golpeSound != null)
            audioSource.PlayOneShot(golpeSound);
    }

    public void PlayRota()
    {
        if (rotaSound != null)
            audioSource.PlayOneShot(rotaSound);
    }
}