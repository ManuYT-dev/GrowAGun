using UnityEngine;

[CreateAssetMenu(fileName = "AudioDataScriptable", menuName = "Scriptable Objects/AudioDataScriptable")]
public class AudioDataScriptable : ScriptableObject
{
    public string audioName;
    public AudioClip clip;
    public VolumeType VolumeType;

    [Range(0f, 1f)]
    public float Volume = 1f;
}
