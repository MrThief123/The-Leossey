using UnityEngine;
using UnityEngine.Audio;

// Plays music across the whole game. Survives scene loads so tracks
// crossfade instead of cutting out.
public class MusicPlayer : MonoBehaviour
{
    private const float FadeTime = 1.5f;

    private static MusicPlayer current;

    // Two sources so one can fade out while the other fades in.
    private AudioSource playing;
    private AudioSource spare;

    private float fadeTimer = FadeTime;
    private float spareStartVolume;
    private float targetVolume;

    public static void Play(AudioClip clip, AudioMixerGroup group, float volume)
    {
        if (current == null)
        {
            var root = new GameObject("MusicPlayer");
            DontDestroyOnLoad(root);
            current = root.AddComponent<MusicPlayer>();
            current.playing = current.MakeSource();
            current.spare = current.MakeSource();
        }

        current.CrossfadeTo(clip, group, volume);
    }

    public static void Stop()
    {
        if (current != null) current.CrossfadeTo(null, null, 0.0f);
    }

    private AudioSource MakeSource()
    {
        var source = this.gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        return source;
    }

    private void CrossfadeTo(AudioClip clip, AudioMixerGroup group, float volume)
    {
        // Don't restart the song when a scene reloads after dying.
        if (clip != null && this.playing.clip == clip && this.playing.isPlaying) return;

        this.spare.Stop();

        var old = this.playing;
        this.playing = this.spare;
        this.spare = old;

        this.playing.clip = clip;
        this.playing.outputAudioMixerGroup = group;
        this.playing.volume = 0.0f;
        if (clip != null) this.playing.Play();

        this.spareStartVolume = this.spare.volume;
        this.targetVolume = volume;
        this.fadeTimer = 0.0f;
    }

    private void Update()
    {
        if (this.fadeTimer >= FadeTime) return;

        // Unscaled so it still fades while paused (timeScale = 0).
        this.fadeTimer += Time.unscaledDeltaTime;
        float t = this.fadeTimer / FadeTime;

        this.spare.volume = Mathf.Lerp(this.spareStartVolume, 0.0f, t);
        this.playing.volume = Mathf.Lerp(0.0f, this.targetVolume, t);

        if (t >= 1.0f) this.spare.Stop();
    }
}
