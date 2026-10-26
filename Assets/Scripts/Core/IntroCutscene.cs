// COMP30019 - Graphics and Interaction

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Plays one of the Milestone 3 trailer shots (Trailer_Intro*) as a short,
// skippable cutscene before an episode loads, then hands off to the episode.
//
// TrailerRig scenes were built for Editor-only recording (see
// TrailerSequencer), so this is a runtime-safe loader: it loads the shot
// scene for real (it must be in Build Settings), lets its TrailerRig run
// once, and covers the hard cut into and out of it with a black screen so
// the swap doesn't flash raw geometry for a frame.
public class IntroCutscene : MonoBehaviour
{
    // Above the episode's own HUD, below the story cards that bracket it.
    private const int SortingOrder = 540;

    private static IntroCutscene current;

    private CanvasGroup group;

    // Maps an episode scene to the trailer shot that introduces it. Episodes
    // not listed here load straight in, same as before this existed.
    public static string ForEpisode(string episodeScene)
    {
        switch (episodeScene)
        {
            case "Ep1_Office": return "Trailer_IntroOffice";
            case "Ep2_Train": return "Trailer_IntroTrain";
            case "Ep3_Casino": return "Trailer_IntroCasino";
            case "Ep4_House": return "Trailer_IntroHouse";
            default: return null;
        }
    }

    // Leo getting fired (the Trojan virus he walks out with) and Pen waiting
    // at home, asking when he's coming back. Played after the opening's
    // story cards and before Ep1's own intro shot.
    public static readonly string[] Opening =
    {
        "Trailer_Terminated",
        "Trailer_PenWaiting",
    };

    // The drone's final attack -- Leo dodges and destroys it. The one beat
    // of the ending that plays as a cutscene; everything after it is the
    // reunion, held as a backdrop rather than played as its own shot.
    private const string EndingAction = "Trailer_DroneBurst";
    private const string EndingBackdrop = "Trailer_Home";

    // introScene may be null, in which case this just calls `then`
    // immediately -- callers don't need to branch on ForEpisode's result.
    public static void Play(string introScene, System.Action then)
    {
        PlaySequence(string.IsNullOrEmpty(introScene) ? null : new[] { introScene }, then);
    }

    // Plays several shots back to back, covering every scene swap between
    // them with the same black scrim, then calls `then` once.
    public static void PlaySequence(string[] introScenes, System.Action then)
    {
        if (introScenes == null || introScenes.Length == 0)
        {
            then?.Invoke();
            return;
        }

        if (current == null) current = Build();
        current.StartCoroutine(current.Run(introScenes, then));
    }

    // Plays the drone's last attack, then loads the reunion shot and freezes
    // it on its final frame -- the full embrace -- as a backdrop that stays
    // up under the ending card, rather than cutting to black before it.
    public static void PlayEnding(System.Action then)
    {
        if (current == null) current = Build();
        current.StartCoroutine(current.RunEnding(then));
    }

    private static IntroCutscene Build()
    {
        var root = new GameObject("IntroCutscene");
        DontDestroyOnLoad(root);

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        var holder = new GameObject("Scrim", typeof(RectTransform));
        holder.transform.SetParent(root.transform, false);
        var rect = (RectTransform)holder.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var image = holder.AddComponent<Image>();
        image.color = Color.black;

        var player = root.AddComponent<IntroCutscene>();
        player.group = root.AddComponent<CanvasGroup>();
        player.group.alpha = 1.0f;
        player.group.blocksRaycasts = true;
        return player;
    }

    private IEnumerator Run(string[] introScenes, System.Action then)
    {
        this.group.alpha = 1.0f;
        this.group.blocksRaycasts = true;

        foreach (var introScene in introScenes)
        {
            yield return SceneManager.LoadSceneAsync(introScene, LoadSceneMode.Single);

            var rig = Object.FindFirstObjectByType<TrailerRig>();
            if (rig == null) continue;

            rig.loop = false;
            rig.time = 0.0f;

            yield return Fade(0.0f);

            // Space/Enter/click skips to the next shot, same keys the story
            // cards use to advance.
            while (rig != null && rig.time < rig.duration - 0.05f && !Skipped())
                yield return null;

            yield return Fade(1.0f);
        }

        // Loads while the screen is black, then fade back in over whatever
        // this hands off to -- an episode or, for the opening reel, the menu.
        then?.Invoke();
        yield return null;

        yield return Fade(0.0f);
        this.group.blocksRaycasts = false;
    }

    private IEnumerator RunEnding(System.Action then)
    {
        this.group.alpha = 1.0f;
        this.group.blocksRaycasts = true;

        yield return SceneManager.LoadSceneAsync(EndingAction, LoadSceneMode.Single);

        var rig = Object.FindFirstObjectByType<TrailerRig>();
        if (rig != null)
        {
            rig.loop = false;
            rig.time = 0.0f;

            yield return Fade(0.0f);

            while (rig != null && rig.time < rig.duration - 0.05f && !Skipped())
                yield return null;

            yield return Fade(1.0f);
        }

        yield return SceneManager.LoadSceneAsync(EndingBackdrop, LoadSceneMode.Single);

        var homeRig = Object.FindFirstObjectByType<TrailerRig>();
        if (homeRig != null)
        {
            // scrub stops TrailerRig's own clock, so the embrace holds
            // instead of looping or running out while the card is up.
            homeRig.scrub = true;
            homeRig.time = homeRig.duration;
        }

        // Reveals the backdrop, then `then` draws the ending card over it --
        // nothing here loads another scene, so there's no second fade needed.
        yield return Fade(0.0f);
        this.group.blocksRaycasts = false;

        then?.Invoke();
    }

    private static bool Skipped()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        return (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
            || (mouse != null && mouse.leftButton.wasPressedThisFrame);
    }

    private IEnumerator Fade(float to)
    {
        float from = this.group.alpha;
        for (var t = 0.0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            this.group.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0.0f, 1.0f, t / 0.4f));
            yield return null;
        }

        this.group.alpha = to;
    }
}
