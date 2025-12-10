using System.Collections.Generic;
using UnityEngine;

public class CharacterAudio : MonoBehaviour
{
    public List<AudioClip> Sounds;
    public bool PlayWalking = false;
    private AudioSource Source;
    private float IdleNoiseCooldown = 0;
    private AudioSource WalkingSource;
    public enum Sound
    {
        Footsteps,
        Attack,
        Hurt,
        Idle,
        Eat
    }

    void Awake()
    {
        Source = gameObject.AddComponent<AudioSource>();
        Source.playOnAwake = false;
        Source.spatialBlend = 1;
        Source.rolloffMode = AudioRolloffMode.Linear;
        Source.minDistance = 1;
        Source.maxDistance = 10;

        if (TryGetClip(Sound.Footsteps, out AudioClip clip))
        {
            WalkingSource = gameObject.AddComponent<AudioSource>();
            WalkingSource.playOnAwake = false;
            WalkingSource.clip = clip;
            WalkingSource.volume = AudioManager.Instance.SoundsVolume;
            WalkingSource.spatialBlend = 1;
            WalkingSource.rolloffMode = AudioRolloffMode.Linear;
            WalkingSource.minDistance = 1;
            WalkingSource.maxDistance = 10;
        }
    }

    void Update()
    {
        Source.volume = AudioManager.Instance.SoundsVolume;
        WalkingSource.volume = AudioManager.Instance.SoundsVolume;

        if (IdleNoiseCooldown > 0)
            IdleNoiseCooldown -= Time.deltaTime;
        else
        {
            PlayOnce(Sound.Idle);
            IdleNoiseCooldown = Random.value * 5 + 15;
        }
    }

    void LateUpdate()
    {
        PlayWalking = HandleContinuousSound(PlayWalking, WalkingSource);
    }

    private bool TryGetClip(Sound sound, out AudioClip clip)
    {
        clip = null;
        int index = (int)sound;
        if (Sounds.Count > index && Sounds[index] != null)
        {
            clip = Sounds[index];
            return true;
        }

        return false;
    }

    public void PlayOnce(Sound sound)
    {
        if (TryGetClip(sound, out AudioClip clip))
        {
            if (Source != null)
                Source.PlayOneShot(clip);
        }
    }

    private bool HandleContinuousSound(bool play, AudioSource source)
    {
        if (play)
        {
            source.loop = true;
            if (!source.isPlaying)
            {
                source.Play();
            }
        }
        else
        {
            source.loop = false;
        }

        return false;
    }
}