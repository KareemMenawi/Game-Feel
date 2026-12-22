using UnityEngine;

[CreateAssetMenu(fileName = "SoundSO", menuName = "Scriptable Objects/Sounds")]
public class SoundSO : ScriptableObject
{
    public enum AudioTypes
    {
        Sfx,
        Music
    }

    public AudioTypes audioTypes;
    public AudioClip audioClip;
    public bool Loop = false;
    public bool RandomizePitch = false;

    [Range(0,1)]
    public float RandomPitchRangeModifier = 0.1f;

    [Range(0, 1)]
    public float Volume= 1;

    [Range(0.1f, 3)]
    public float Pitch = 1;
}
