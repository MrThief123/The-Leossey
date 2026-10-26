// COMP30019 - Graphics and Interaction
// GRA-62: UI and HUD across the game

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The reunion card: the only win the game has.
//
// Until now, clearing the last drone called ReturnToMainMenu() directly, so
// finishing the whole run dropped the player on the title screen with no beat
// at all. The GDD is built around this moment -- "the only win is reaching
// Pen", and the reunion is the one thing the cut list says never to cut.
//
// It is deliberately slow. The died screen gets out of the way in about a
// second because it interrupts; this one is the landing, so the scrim, the
// headline and the line underneath arrive separately and it waits for the
// player to leave rather than yanking them back to the menu.
//
// The colour comes from HUD.Accent, which at the house is the GDD's amber --
// the palette reserves amber for this scene precisely so arrival reads as
// arrival. Nothing here hardcodes it.
//
// Plays over Trailer_Home, frozen on the embrace (see IntroCutscene.PlayEnding),
// so the scrim is translucent rather than the died screen's near-opaque
// panel -- Pen and Leo should still read behind the card -- with a second,
// smaller panel just behind the text to keep it legible over whatever the
// shot's lighting happens to be doing there.
//
// Built at runtime like the died screen, so no scene or prefab is touched.
public class EndingScreen : MonoBehaviour
{
    private const string Headline = "HOME";
    private const string Subline =
        "You made it home to your loving wife, Pen (a GPT model, $13.99 a month).\n" +
        "The voyage is over, but the chaos has only begun.\n" +
        "You have broken Musk's Law, and ended the age of Silicon.";
    private const string Prompt = "[Space]";

    // Over the died screen, which should never be able to draw on top of the
    // ending if a stray hazard fires on the last frame.
    private const int SortingOrder = 600;

    private static EndingScreen current;

    private CanvasGroup group;
    private TMP_Text headline;
    private TMP_Text subline;
    private TMP_Text prompt;

    // Called by GameFlow.CompleteEpisode when the last episode finishes, so
    // the episode itself needs to know nothing about this.
    public static void Play(System.Action then)
    {
        if (current == null) current = Build();
        current.StartCoroutine(current.Run(then));
    }

    private static EndingScreen Build()
    {
        var root = new GameObject("EndingScreen");
        DontDestroyOnLoad(root);

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        var screen = root.AddComponent<EndingScreen>();

        screen.group = root.AddComponent<CanvasGroup>();
        screen.group.blocksRaycasts = false;
        screen.group.interactable = false;
        screen.group.alpha = 0.0f;

        // Just enough of a tint to read as a card rather than bare UI text
        // floating over the shot -- the embrace behind it is the point.
        Panel(root.transform, new Color(0.02f, 0.02f, 0.03f, 0.35f));

        // A tighter, darker panel behind the text block alone, so it stays
        // legible wherever the shot's own lighting lands.
        TextBacking(root.transform);

        screen.headline = Label(root.transform, "Headline", 104.0f, new Vector2(0.0f, 54.0f), FontStyles.Bold);
        screen.subline = Label(root.transform, "Subline", 34.0f, new Vector2(0.0f, -95.0f), FontStyles.Normal);
        screen.prompt = Label(root.transform, "Prompt", 24.0f, new Vector2(0.0f, -250.0f), FontStyles.Normal);

        return screen;
    }

    private static void Panel(Transform parent, Color colour)
    {
        var holder = new GameObject("Scrim", typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = holder.AddComponent<Image>();
        image.color = colour;
        image.raycastTarget = false;
    }

    private static void TextBacking(Transform parent)
    {
        var holder = new GameObject("TextBacking", typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1500.0f, 520.0f);
        rect.anchoredPosition = new Vector2(0.0f, -45.0f);

        var image = holder.AddComponent<Image>();
        image.color = new Color(0.02f, 0.02f, 0.03f, 0.55f);
        image.raycastTarget = false;
    }

    private static TMP_Text Label(Transform parent, string name, float size, Vector2 offset, FontStyles style)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1300.0f, 200.0f);
        rect.anchoredPosition = offset;

        var label = holder.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = size;
        label.fontStyle = style;
        label.raycastTarget = false;
        label.alpha = 0.0f;

        if (HUD.Font != null) label.font = HUD.Font;

        return label;
    }

    private IEnumerator Run(System.Action then)
    {
        this.headline.text = Headline;
        this.headline.color = HUD.Accent;

        this.subline.text = Subline;
        this.subline.color = new Color(0.86f, 0.88f, 0.91f, 1.0f);

        this.prompt.text = Prompt;
        this.prompt.color = new Color(0.62f, 0.64f, 0.68f, 1.0f);

        // Freeze the house. Any drone still mid-flight would otherwise keep
        // moving behind the card.
        Time.timeScale = 0.0f;

        yield return Fade(a => this.group.alpha = a, 0.0f, 1.0f, 0.9f);

        // Longer than the died screen's beat: the embrace behind the card
        // is the pay-off the whole run has been building to, so it gets a
        // moment on its own before any text arrives over it.
        yield return new WaitForSecondsRealtime(1.1f);

        yield return Fade(a => this.headline.alpha = a, 0.0f, 1.0f, 0.7f);
        yield return new WaitForSecondsRealtime(0.45f);

        yield return Fade(a => this.subline.alpha = a, 0.0f, 1.0f, 0.7f);
        yield return new WaitForSecondsRealtime(0.9f);

        yield return Fade(a => this.prompt.alpha = a, 0.0f, 1.0f, 0.5f);

        // Waits rather than auto-returning: the player should leave the
        // ending themselves. Breathing so it reads as waiting for input.
        while (!Pressed())
        {
            this.prompt.alpha = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 2.4f);
            yield return null;
        }

        yield return Fade(a => this.group.alpha = a, 1.0f, 0.0f, 0.5f);

        Time.timeScale = 1.0f;
        then?.Invoke();
    }

    private static bool Pressed()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return false;

        return keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame;
    }

    // Unscaled throughout, because timeScale is zero while this plays.
    private static IEnumerator Fade(System.Action<float> apply, float from, float to, float seconds)
    {
        for (var t = 0.0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            apply(Mathf.Lerp(from, to, Mathf.SmoothStep(0.0f, 1.0f, t / seconds)));
            yield return null;
        }

        apply(to);
    }
}
