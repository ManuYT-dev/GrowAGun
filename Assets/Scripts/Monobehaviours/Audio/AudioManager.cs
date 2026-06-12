using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class AudioManager: MonoBehaviour
{
    private static float _songInterval = 60f;
    public static float SongInterval
    {
        get => _songInterval;
        set => _songInterval = Math.Clamp(value, 0f, float.PositiveInfinity);
    }
    public static AudioManager instance;

    private float currentSongVolume = 1f;
    private AudioDataScriptable[] audioDatabase;
    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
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

        this.audioDatabase = Resources.LoadAll<AudioDataScriptable>("Audio");
        if (audioDatabase == null)
        {
            Debug.LogError("[e] No AudioDataScriptable are found in the Audio folder.");
            return;
        }

        this.musicSource = this.gameObject.AddComponent<AudioSource>();
        this.sfxSource = this.gameObject.AddComponent<AudioSource>();

        this.UpdateVolumes();
        this.StartCoroutine(this.BackgroundMusicHandler());
    }

    public void PlaySound(string soundName)
    {
        AudioDataScriptable sound = Array.Find(this.audioDatabase, s => s.name == soundName);

        if (sound == null || sound.clip == null)
        {
            Debug.LogWarning("Sound: " + soundName + " not found!");
            return;
        }

        if (sound.VolumeType == VolumeType.Music)
        {
            this.musicSource.clip = sound.clip;
            this.currentSongVolume = sound.Volume;

            this.UpdateVolumes();
            this.musicSource.Play();
        }

        else if (sound.VolumeType == VolumeType.SFX)
        {
            this.sfxSource.PlayOneShot(sound.clip, sound.Volume);
        }

        else
            Debug.LogWarning("[w] Trying to load a VolumeType that isnt implemented yet.");
    }

    public void PlaySound(AudioDataScriptable sound)
    {
        if (sound == null)
        {
            Debug.LogWarning("Sound reference is null!");
            return;
        }

        this.PlaySound(sound.name);
    }

    public void UpdateVolumes()
    {
        float VolumeGeneral = PlayerPrefs.GetFloat(Enum_PlayerPrefs.General_Volume.ToString(), 100f) / 100;
        float VolumeMusic = PlayerPrefs.GetFloat(Enum_PlayerPrefs.Music_Volume.ToString(), 100f) / 100;
        float VolumeSFX = PlayerPrefs.GetFloat(Enum_PlayerPrefs.SFX_Volume.ToString(), 100f) / 100;

        this.musicSource.volume = VolumeMusic * VolumeGeneral * this.currentSongVolume;
        this.sfxSource.volume = VolumeSFX * VolumeGeneral;
    }

    private IEnumerator BackgroundMusicHandler()
    {
        AudioDataScriptable[] songs = this.audioDatabase.Where(s => s.VolumeType == VolumeType.Music).ToArray();

        if (songs.Length == 0)
        {
            Debug.LogWarning("No music tracks found in AudioManager!");
            yield break;
        }

        while (true)
        {
            int randomIndex = UnityEngine.Random.Range(0, songs.Length);
            AudioDataScriptable randomSong = songs[randomIndex];

            this.PlaySound(randomSong);

            if (randomSong.clip != null)
            {
                yield return new WaitForSeconds(AudioManager.SongInterval + randomSong.clip.length);
            }
            else
            {
                Debug.LogWarning("Music clip is missing on: " + randomSong.name);
                yield return new WaitForSeconds(1f);
            }
        }
    }
}