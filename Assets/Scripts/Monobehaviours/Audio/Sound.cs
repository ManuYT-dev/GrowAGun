using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    public VolumeType volumeType;

    [Range(0f, 1f)]
    public float volume = 1f;
    
    [HideInInspector]
    public AudioSource source;
}

[JsonConverter(typeof(StringEnumConverter))]
public enum VolumeType
{
    VFX,
    Music
}