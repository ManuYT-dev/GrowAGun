using UnityEngine;
using System;
using System.Linq;

public class AudioManager: MonoBehaviour
{
    public static AudioManager instance;
    public Sound[] sounds;

    void Awake()
    {
        if (AudioManager.instance == null)
        {
            AudioManager.instance = this;
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }

        DontDestroyOnLoad(this.gameObject);

        foreach (Sound s in this.sounds)
        {
            s.source = this.gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
        }

        this.PlaySound(this.sounds.First().name);
    }

    public void PlaySound(string soundName)
    {
        Sound s = Array.Find(this.sounds, sound => sound.name == soundName);

        if (s == null)
        {
            Debug.LogWarning("Sound: " + soundName + " not found!");
            return;
        }

        s.source.Play();
    }

    public void UpdateVolumes()
    {
        float VolumeGeneral = PlayerPrefs.GetFloat("General_Volume", 100f) / 100;
        float VolumeMusic = PlayerPrefs.GetFloat("Music_Volume", 100f) / 100;
        float VolumeVFX = PlayerPrefs.GetFloat("VFX_Volume", 100f) / 100;

        float finalVolume = 0f;

        foreach (Sound sound in this.sounds)
        {
            switch (sound.volumeType)
            {
                case VolumeType.VFX:
                    finalVolume = VolumeGeneral * VolumeVFX;
                    break;
                case VolumeType.Music:
                    finalVolume = VolumeGeneral * VolumeMusic;
                    break;
            }
            sound.volume = finalVolume;

            if (sound.source != null)
            {
                sound.source.volume = finalVolume;
            }
        }
    }
}