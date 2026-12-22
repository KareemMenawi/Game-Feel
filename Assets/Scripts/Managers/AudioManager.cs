using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private AudioCollectionSO _audioCollection;

   
    private void OnEnable()
    {
        PlayerController.OnPlayerJump += JumpSound;
    }

    private void OnDisable()
    {
        PlayerController.OnPlayerJump -= JumpSound;
    }
    private void SoundToPlay(SoundSO soundSo)
    {
        AudioClip clip = soundSo.audioClip;
        float pitch = soundSo.Pitch;
        float volume = soundSo.Volume * masterVolume;
        bool loop = soundSo.Loop;

        if (soundSo.RandomizePitch)
        {
            float randomPitchModifier = Random.Range(-soundSo.RandomPitchRangeModifier, soundSo.RandomPitchRangeModifier);
            pitch = soundSo.Pitch + randomPitchModifier;
        }

        PlaySound(clip, pitch, volume, loop);
    }
    private void PlaySound(AudioClip audioClip, float pitch, float volume, bool loop)
    {
        GameObject soundSourceObject = new GameObject("Temp audio source");
        AudioSource audioSource = soundSourceObject.AddComponent<AudioSource>();
        //var audioSource = _audioSource;
        audioSource.clip = audioClip;
        audioSource.pitch = pitch;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.Play();

        if (!loop)
        {
            Destroy(soundSourceObject, audioClip.length);
        }
    }

    private void JumpSound() => SoundToPlay(_audioCollection.playerJump);
    private void PlayerFireSound() => SoundToPlay(_audioCollection.playerFire); 

}
