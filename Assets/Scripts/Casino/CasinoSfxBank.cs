// COMP30019 - Graphics and Interaction
//
// Holds the casino minigame sound effects. The minigames are built in code at
// runtime, so they can't carry clips in the inspector; instead they call the
// static Play() here. Every call is a no-op when the bank or a clip is
// missing, so the editor test harness still runs without it.
//
// Lives on the CasinoFogController object in Ep3_Casino. Clips are assigned by
// COMP30019 > Wire Casino SFX (see Editor/CasinoSfxWiring.cs).

using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class CasinoSfxBank : MonoBehaviour
{
    public enum Sfx
    {
        ShellStart,
        ShellShuffle,
        Flip,
        ShuffleShort,
        ShuffleLong,
        HandWin,
        HandLose,
        SlotCrank,
        Payout,
        LoseMinigame,
        WinLevel,
        Chaching,
        Buzzer,
        GoodJobVoice,
        CongratsVoice
    }

    private const float TrimFade = 0.3f;

    private static CasinoSfxBank instance;

    [SerializeField] private AudioMixerGroup sfxGroup;
    [Range(0.0f, 1.0f)]
    [SerializeField] private float volume = 1.0f;

    [Header("Shell game")]
    [SerializeField] private AudioClip shellStart;
    [SerializeField] private AudioClip shellShuffle;

    [Header("Dealer's deck")]
    [SerializeField] private AudioClip flip1;
    [SerializeField] private AudioClip flip2;
    [SerializeField] private AudioClip shuffleShort;
    [SerializeField] private AudioClip shuffleLong;
    [SerializeField] private AudioClip handWin;
    [SerializeField] private AudioClip handLose;

    [Header("Rigged slot")]
    [SerializeField] private AudioClip slotCrank;
    [SerializeField] private AudioClip payout;

    [Header("General")]
    [SerializeField] private AudioClip loseMinigame;
    [SerializeField] private AudioClip winLevel;
    [SerializeField] private AudioClip chaching;
    [SerializeField] private AudioClip buzzer;
    [SerializeField] private AudioClip goodJobVoice;
    [SerializeField] private AudioClip congratsVoice;

    private AudioSource source;
    private AudioSource trimmedSource;
    private Coroutine trimRoutine;

    public static void Play(Sfx sfx)
    {
        if (instance != null) instance.PlayOneShot(sfx);
    }

    // For clips far longer than the moment they cover: plays for `seconds`,
    // then fades out.
    public static void PlayTrimmed(Sfx sfx, float seconds)
    {
        if (instance != null) instance.PlayCut(sfx, seconds);
    }

    private void Awake()
    {
        instance = this;
        source = MakeSource();
        trimmedSource = MakeSource();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private AudioSource MakeSource()
    {
        var made = gameObject.AddComponent<AudioSource>();
        made.playOnAwake = false;
        made.loop = false;
        made.spatialBlend = 0.0f;
        made.outputAudioMixerGroup = sfxGroup;
        return made;
    }

    private void PlayOneShot(Sfx sfx)
    {
        var clip = ClipFor(sfx);
        if (clip != null) source.PlayOneShot(clip, volume);
    }

    private void PlayCut(Sfx sfx, float seconds)
    {
        var clip = ClipFor(sfx);
        if (clip == null) return;

        if (trimRoutine != null) StopCoroutine(trimRoutine);
        trimRoutine = StartCoroutine(CutAfter(clip, seconds));
    }

    private IEnumerator CutAfter(AudioClip clip, float seconds)
    {
        trimmedSource.Stop();
        trimmedSource.clip = clip;
        trimmedSource.volume = volume;
        trimmedSource.Play();

        // Unscaled so a pause menu doesn't stall the fade-out of audio that
        // keeps playing.
        for (var t = 0.0f; t < seconds; t += Time.unscaledDeltaTime)
            yield return null;

        for (var t = 0.0f; t < TrimFade; t += Time.unscaledDeltaTime)
        {
            trimmedSource.volume = volume * (1.0f - t / TrimFade);
            yield return null;
        }

        trimmedSource.Stop();
        trimRoutine = null;
    }

    private AudioClip ClipFor(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.ShellStart: return shellStart;
            case Sfx.ShellShuffle: return shellShuffle;
            case Sfx.Flip: return Random.value < 0.5f ? flip1 : flip2;
            case Sfx.ShuffleShort: return shuffleShort;
            case Sfx.ShuffleLong: return shuffleLong;
            case Sfx.HandWin: return handWin;
            case Sfx.HandLose: return handLose;
            case Sfx.SlotCrank: return slotCrank;
            case Sfx.Payout: return payout;
            case Sfx.LoseMinigame: return loseMinigame;
            case Sfx.WinLevel: return winLevel;
            case Sfx.Chaching: return chaching;
            case Sfx.Buzzer: return buzzer;
            case Sfx.GoodJobVoice: return goodJobVoice;
            case Sfx.CongratsVoice: return congratsVoice;
            default: return null;
        }
    }
}
