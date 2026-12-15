using UnityEngine;


[CreateAssetMenu(fileName = "AudioClipRefsSO", menuName = "ScriptableObjects/AudioClipRefsSO")]
public class AudioClipRefsSO : ScriptableObject
{
    public AudioClip[] choppingAudioClips;
    public AudioClip[] deliveryFailAudioClips;
    public AudioClip[] deliverySuccessAudioClips;
    public AudioClip[] footstepAudioClips;
    public AudioClip[] objectDropAudioClips;
    public AudioClip[] objectPickupAudioClips;
    public AudioClip stoveSizzle;
    public AudioClip[] trashAudioClips;
    public AudioClip[] warningAudioClips;

}
