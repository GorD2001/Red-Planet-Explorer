using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip droneExplosion;
    [SerializeField] private AudioClip crystalPickup;
    [SerializeField] private AudioClip crystalUnload;
    [SerializeField] private AudioClip droneFlight;

    private AudioSource flightSource;

    private void Awake()
    {
        Instance = this;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();

        flightSource = gameObject.AddComponent<AudioSource>();
        flightSource.clip = droneFlight;
        flightSource.loop = true;
        flightSource.playOnAwake = false;
    }

    public void PlayButtonClick()
    {
        sfxSource.PlayOneShot(buttonClick);
    }

    public void PlayDroneExplosion()
    {
        sfxSource.PlayOneShot(droneExplosion);
    }

    public void PlayCrystalPickup()
    {
        sfxSource.PlayOneShot(crystalPickup);
    }

    public void PlayCrystalUnload()
    {
        sfxSource.PlayOneShot(crystalUnload);
    }

    public void StartFlightSound()
    {
        if (!flightSource.isPlaying)
            flightSource.Play();
    }

    public void StopFlightSound()
    {
        if (flightSource.isPlaying)
            flightSource.Stop();
    }
}