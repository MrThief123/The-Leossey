// COMP30019 - Graphics and Interaction
// GRA-62: UI and HUD across the game

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The short beat between failing and the episode restarting.
//
// The GDD is explicit that there is no game over and no permanent death:
// failing resets the current episode and nothing else. So this is deliberately
// not a punishment screen -- it names what caught you, says the progress is
// still there, and gets out of the way in about a second. Anything longer and
// a tester starts avoiding the fail state instead of exploring it, which is
// the opposite of what we want out of the evaluation.
//
// It builds its own canvas on first use rather than living in a prefab. Four
// episode scenes are being edited by four people this week, and a shared
// prefab that every scene instantiates is the worst possible thing to touch
// right now -- this way no scene file changes at all.
public class DiedScreen : MonoBehaviour
{
    private const float FadeIn = 0.22f;
    private const float Hold = 1.45f;

    // Above everything else the episodes draw, including the pause menu.
    private const int SortingOrder = 500;

    private static DiedScreen current;

    private CanvasGroup group;
    private Image scrim;
    private TMP_Text headline;
    private TMP_Text subline;

    // Episodes never call this directly -- GameFlow.RestartEpisode does, so
    // every fail in the game routes through the same screen whether the owner
    // remembered about it or not.
    public static void Play(string reason, System.Action then)
    {
        if (current == null) current = Build();
        current.StartCoroutine(current.Run(reason, then));
    }

    private static DiedScreen Build()
    {
        var root = new GameObject("DiedScreen");
        DontDestroyOnLoad(root);

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        // Scaling with the screen rather than sitting at fixed pixel sizes:
        // the acceptance criteria call out laptop browser resolutions and
        // full-screen, and a constant-pixel canvas reads tiny at 1440p.
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        var screen = root.AddComponent<DiedScreen>();
        screen.group = root.AddComponent<CanvasGroup>();

        // Nothing here is clickable, and leaving raycasts on would swallow
        // clicks meant for the pause menu underneath.
        screen.group.blocksRaycasts = false;
        screen.group.interactable = false;
        screen.group.alpha = 0.0f;

        screen.scrim = Panel(root.transform, "Scrim", new Color(0.055f, 0.063f, 0.078f, 0.88f));
        screen.headline = Label(root.transform, "Headline", 96.0f, new Vector2(0.0f, 28.0f), FontStyles.Bold);
        screen.subline = Label(root.transform, "Subline", 34.0f, new Vector2(0.0f, -104.0f), FontStyles.Normal);

        return screen;
    }

    private static Image Panel(Transform parent, string name, Color colour)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = holder.AddComponent<Image>();
        image.color = colour;
        image.raycastTarget = false;
        return image;
    }

    private static TMP_Text Label(Transform parent, string name, float size, Vector2 offset, FontStyles style)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1200.0f, 200.0f);
        rect.anchoredPosition = offset;

        var label = holder.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = size;
        label.fontStyle = style;
        label.raycastTarget = false;

        // Borrowed from the HUD so the died screen is visibly the same game
        // rather than TMP's default font on top of our art.
        if (HUD.Font != null) label.font = HUD.Font;

        return label;
    }

    private IEnumerator Run(string reason, System.Action then)
    {
        this.headline.text = "CAUGHT";
        this.headline.color = HUD.Accent;

        this.subline.text = string.IsNullOrEmpty(reason)
            ? "Restarting the episode. You keep everything."
            : $"{reason}\nRestarting the episode. You keep everything.";
        this.subline.color = new Color(0.86f, 0.88f, 0.91f, 1.0f);

        // Freeze the world for the beat. Without this the timer keeps ticking
        // and other hazards keep firing behind the screen, so a player can
        // fail twice before the first reload lands.
        Time.timeScale = 0.0f;

        // Unscaled, because timeScale is zero -- scaled time would never
        // advance and the screen would sit there forever.
        for (var t = 0.0f; t < FadeIn; t += Time.unscaledDeltaTime)
        {
            this.group.alpha = Mathf.Clamp01(t / FadeIn);
            yield return null;
        }

        this.group.alpha = 1.0f;
        yield return new WaitForSecondsRealtime(Hold);

        // The reload clears the old scene, so hide before handing back rather
        // than leaving the overlay sitting over the fresh episode.
        this.group.alpha = 0.0f;
        Time.timeScale = 1.0f;

        then?.Invoke();
    }
}
