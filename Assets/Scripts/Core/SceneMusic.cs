using UnityEngine;
using UnityEngine.Audio;

// Sets the music for this scene. Empty track = fade to silence.
public class SceneMusic : MonoBehaviour
{
    [SerializeField] private AudioClip track;
    [SerializeField] private AudioMixerGroup musicGroup;
    [Range(0.0f, 1.0f)]
    [SerializeField] private float volume = 0.6f;

    private void Start()
    {
        if (this.track == null) MusicPlayer.Stop();
        else MusicPlayer.Play(this.track, this.musicGroup, this.volume);
    }
}
