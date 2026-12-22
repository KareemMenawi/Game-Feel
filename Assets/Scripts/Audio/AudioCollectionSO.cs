using UnityEngine;

[CreateAssetMenu(fileName = "AudioCollectionSO", menuName = "Scriptable Objects/AudioCollectionSO")]
public class AudioCollectionSO : ScriptableObject
{
    public SoundSO playerJump;
    public SoundSO playerFire;
    public SoundSO splatter;
}
