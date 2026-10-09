// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
//     Tools > Leossey > Wire Ep2 Audio
//
// Episode 2 shipped silent. The code hooks were already there -- TrainEpisode
// has grabbedClip and completeClip, CarriageDoor has openingClip and
// openedClip -- they were stubbed when the audio ticket (GRA-66) was still
// open, and nothing ever filled them in.
//
// Rather than assigning thirty-odd AudioSources by hand in the Inspector (and
// re-assigning them every time the crowd tool regenerates passengers), this
// does the wiring. Everything is routed through the GameMixer's SFX group so
// the pause-menu volume sliders control it, same as Ep1 and Ep4.
//
// Idempotent: re-running clears its own previous output and re-wires.

using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public static class TrainAudio
{
    private const string Dir = "Assets/Audio/Ep2";
    private const string MixerPath = "Assets/Audio/GameMixer.mixer";
    private const string RootName = "EpisodeAudio";

    // How often a passenger's phone chirps when it is NOT about to lunge. The
    // warning ping on the telegraph is the one that matters; these are only
    // texture, so they are sparse. Turn them up if the carriage feels dead,
    // down if 26 phones start nagging.
    private const float IdleMin = 14.0f;
    private const float IdleMax = 30.0f;

    [MenuItem("Tools/Leossey/Wire Ep2 Audio")]
    public static void Wire()
    {
        var sfxGroup = SfxGroup();
        if (sfxGroup == null)
        {
            Debug.LogError($"No SFX group found in {MixerPath} -- is the mixer still there?");
            return;
        }

        var grab = Clip("grab");
        var complete = Clip("complete");
        var doorForce = Clip("door_force");
        var doorOpen = Clip("door_open");
        var ping = Clip("phone_ping");

        if (grab == null || ping == null)
        {
            Debug.LogError($"Clips missing from {Dir} -- did they import yet?");
            return;
        }

        var existing = GameObject.Find(RootName);
        if (existing != null) Undo.DestroyObjectImmediate(existing);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Wire Ep2 Audio");

        // --- the episode's own one-shots, heard from anywhere -------------
        var episodeSource = Source(root, "EpisodeSfx", sfxGroup, spatial: false);

        var episode = Object.FindFirstObjectByType<TrainEpisode>();
        if (episode != null)
        {
            var so = new SerializedObject(episode);
            so.FindProperty("sfx").objectReferenceValue = episodeSource;
            so.FindProperty("grabbedClip").objectReferenceValue = grab;
            so.FindProperty("completeClip").objectReferenceValue = complete;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(episode);
        }

        // --- doors, positional so you hear which one you are at -----------
        var doors = Object.FindObjectsByType<CarriageDoor>(FindObjectsSortMode.None);
        foreach (var door in doors)
        {
            var source = door.GetComponent<AudioSource>();
            if (source == null) source = Undo.AddComponent<AudioSource>(door.gameObject);

            Configure(source, sfxGroup, spatial: true);

            var so = new SerializedObject(door);
            so.FindProperty("sfx").objectReferenceValue = source;
            so.FindProperty("openingClip").objectReferenceValue = doorForce;
            so.FindProperty("openedClip").objectReferenceValue = doorOpen;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(door);
        }

        // --- passengers' phones -------------------------------------------
        var passengers = Object.FindObjectsByType<ContactHazard>(FindObjectsSortMode.None)
            .Where(h => h.name.StartsWith("Passenger"))
            .ToList();

        foreach (var passenger in passengers)
        {
            var source = passenger.GetComponent<AudioSource>();
            if (source == null) source = Undo.AddComponent<AudioSource>(passenger.gameObject);

            Configure(source, sfxGroup, spatial: true);

            // Tight rolloff. A phone two carriages away is not a warning about
            // anything, it is just noise competing with the one next to you.
            source.minDistance = 1.5f;
            source.maxDistance = 11.0f;

            var chatter = passenger.GetComponent<PhoneChatter>();
            if (chatter == null) chatter = Undo.AddComponent<PhoneChatter>(passenger.gameObject);

            var so = new SerializedObject(chatter);
            so.FindProperty("ping").objectReferenceValue = ping;
            so.FindProperty("idleMin").floatValue = IdleMin;
            so.FindProperty("idleMax").floatValue = IdleMax;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(chatter);
        }

        Debug.Log($"Ep2 audio wired: episode one-shots, {doors.Length} doors, "
                  + $"{passengers.Count} passenger phones. All on the SFX group. "
                  + "Save the scene to keep it.");
    }

    private static AudioSource Source(GameObject parent, string name, AudioMixerGroup group,
        bool spatial)
    {
        var holder = new GameObject(name);
        holder.transform.SetParent(parent.transform, false);

        var source = holder.AddComponent<AudioSource>();
        Configure(source, group, spatial);

        Undo.RegisterCreatedObjectUndo(holder, "Wire Ep2 Audio");
        return source;
    }

    private static void Configure(AudioSource source, AudioMixerGroup group, bool spatial)
    {
        source.outputAudioMixerGroup = group;
        source.playOnAwake = false;
        source.loop = false;

        // 1 is fully positional, 0 is heard the same from anywhere.
        source.spatialBlend = spatial ? 1.0f : 0.0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.dopplerLevel = 0.0f;
    }

    private static AudioMixerGroup SfxGroup()
    {
        var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        if (mixer == null) return null;

        return mixer.FindMatchingGroups("SFX").FirstOrDefault();
    }

    private static AudioClip Clip(string name)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>($"{Dir}/{name}.wav");
    }
}
