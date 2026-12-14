using UnityEngine;

public class UpgradeParticles : MonoBehaviour
{
    [Header("Частицы")]
    [SerializeField] private ParticleSystem particles;

    [Header("Звук")]
    [SerializeField] private AudioClip upgradeSound;

    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 0.6f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.ignoreListenerPause = true;
    }

    public void PlayEffect()
    {
        if (particles != null)
        {
            particles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            particles.Play();
        }

        if (upgradeSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(upgradeSound, soundVolume);
        }
    }
}