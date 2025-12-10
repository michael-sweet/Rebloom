using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public List<AudioClip> AmbientList = new();
    public List<AudioClip> AmbientChaosList = new();
    public AudioClip Harvesting;
    public AudioClip Planting;
    public AudioClip Digging;
    public AudioClip MenuTransition;
    public AudioClip NewSeed;
    public AudioClip GameWon;
    public bool PlayHarvesting = false;
    public bool PlayPlanted = false;
    public bool PlayNewSeed = false;
    public bool PlayMenuTransition = false;
    public bool PlayGameWon = false;
    public float MusicVolume = .3f;
    public float SoundsVolume = 1;
    private AudioSource GeneralSource;
    private AudioSource AmbientSource;
    private AudioSource AmbientChaosSource;
    private AudioSource DiggingSource;
    private float AmbientDelay = 3;
    private float Cooldown = 0;
    private Queue<AudioClip> AmbientQueue = new();

    void Awake()
    {
        Instance = this;
        GeneralSource = gameObject.AddComponent<AudioSource>();
        GeneralSource.playOnAwake = false;
        GeneralSource.priority = 8;

        AmbientSource = gameObject.AddComponent<AudioSource>();
        AmbientSource.playOnAwake = false;
        AmbientSource.priority = 0;

        AmbientChaosSource = gameObject.AddComponent<AudioSource>();
        AmbientChaosSource.playOnAwake = false;
        AmbientChaosSource.priority = 0;

        DiggingSource = gameObject.AddComponent<AudioSource>();
        DiggingSource.playOnAwake = false;
        DiggingSource.clip = Digging;
        DiggingSource.priority = 6;

        SetMusicVolume(PlayerPrefs.GetFloat("music_volume", MusicVolume));
        SetSoundsVolume(PlayerPrefs.GetFloat("sound_volume", SoundsVolume));
    }

    void LateUpdate()
    {
        if (PlayHarvesting)
        {
            GeneralSource.PlayOneShot(Harvesting);
            PlayHarvesting = false;
        }

        if (PlayPlanted)
        {
            GeneralSource.PlayOneShot(Planting);
            PlayPlanted = false;
        }

        if (PlayNewSeed)
        {
            GeneralSource.PlayOneShot(NewSeed);
            PlayNewSeed = false;
        }

        if (PlayMenuTransition)
        {
            GeneralSource.PlayOneShot(MenuTransition);
            PlayMenuTransition = false;
        }

        if (PlayGameWon)
        {
            GeneralSource.PlayOneShot(GameWon);
            PlayGameWon = false;
        }

        PlayAmbient();

        Cooldown = Cooldown <= 0 ? 0 : Cooldown - Time.deltaTime;
    }

    private void PlayAmbient()
    {
        AmbientChaosSource.Stop();
        if (!AmbientSource.isPlaying)
        {
            if (AmbientQueue.Count == 0)
                AmbientQueue = new(AmbientList);

            AmbientDelay -= Time.deltaTime;
            if (AmbientDelay <= 0)
            {
                AmbientSource.clip = AmbientQueue.Dequeue();
                AmbientDelay = 30;
                AmbientSource.Play();
            }
        }
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = volume;
        AmbientSource.volume = volume;
        AmbientChaosSource.volume = volume;
    }

    public void SetSoundsVolume(float volume)
    {
        SoundsVolume = volume;
        GeneralSource.volume = volume;
        DiggingSource.volume = volume;
    }
}