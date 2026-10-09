// COMP30019 - Graphics and Interaction
//
// One-click setup for the casino minigame sound effects. Open Ep3_Casino, then
// run COMP30019 > Wire Casino SFX. It adds a CasinoSfxBank to the scene's
// CasinoFogController object, routes it to the SFX mixer group and assigns
// each clip from Assets/Casino Assets/Sound by filename. Safe to run again.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;

public static class CasinoSfxWiring
{
    private const string SoundFolder = "Assets/Casino Assets/Sound/";
    private const string MixerPath = "Assets/Audio/GameMixer.mixer";

    // Serialized field on CasinoSfxBank -> file in SoundFolder.
    private static readonly string[,] Clips =
    {
        { "shellStart", "shellStart.mp3" },
        { "shellShuffle", "Shell.mp3" },
        { "flip1", "flip1.mp3" },
        { "flip2", "Flip2.mp3" },
        { "shuffleShort", "shuffle.mp3" },
        { "shuffleLong", "freesound_community-shuffling-cards-74757.mp3" },
        { "handWin", "winBlackJackHand.mp3" },
        { "handLose", "PlayerLoseBJ.mp3" },
        { "slotCrank", "SlotCrank.mp3" },
        { "payout", "Payout.mp3" },
        { "loseMinigame", "loseMinigame.mp3" },
        { "winLevel", "winWholeLevel.mp3" },
        { "chaching", "chaching.mp3" },
        { "buzzer", "eritnhut1992-buzzer-or-wrong-answer-20582.mp3" },
        { "goodJobVoice", "faespencer-youx27re-doing-a-good-job-femalespoken-212818.mp3" },
        { "congratsVoice", "voicebosch-congratulations-deep-voice-172193.mp3" }
    };

    [MenuItem("COMP30019/Wire Casino SFX")]
    private static void Wire()
    {
        var fog = Object.FindFirstObjectByType<CasinoFogController>();
        if (fog == null)
        {
            Debug.LogError("CasinoSfxWiring: no CasinoFogController in the open scene. Open Ep3_Casino first.");
            return;
        }

        var bank = fog.GetComponent<CasinoSfxBank>();
        if (bank == null) bank = Undo.AddComponent<CasinoSfxBank>(fog.gameObject);

        var serialized = new SerializedObject(bank);

        var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        var groups = mixer != null ? mixer.FindMatchingGroups("SFX") : null;
        if (groups != null && groups.Length > 0)
            serialized.FindProperty("sfxGroup").objectReferenceValue = groups[0];
        else
            Debug.LogWarning("CasinoSfxWiring: SFX mixer group not found; sounds will bypass the mixer.");

        var missing = 0;
        for (var i = 0; i < Clips.GetLength(0); i++)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + Clips[i, 1]);
            if (clip == null)
            {
                missing++;
                Debug.LogWarning($"CasinoSfxWiring: {Clips[i, 1]} not found or not imported yet.");
                continue;
            }

            serialized.FindProperty(Clips[i, 0]).objectReferenceValue = clip;
        }

        serialized.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(fog.gameObject.scene);

        Debug.Log(missing == 0
            ? "CasinoSfxWiring: all casino sound effects assigned. Save the scene."
            : $"CasinoSfxWiring: {missing} clip(s) missing; let Unity finish importing and run this again.");
    }
}
