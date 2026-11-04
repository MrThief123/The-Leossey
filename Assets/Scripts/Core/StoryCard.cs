// COMP30019 - Graphics and Interaction
// GRA-65: Cutscenes across the game

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Plain text cards: the controls before every run, and the title at the end.
// The story itself is told as captions over the cutscenes (IntroCutscene).
//
// Built at runtime like the died screen, so no scene or prefab is touched.
// It survives the scene load so the card can fade out over what comes next
// instead of cutting to it.
public class StoryCard : MonoBehaviour
{
    // Shown before every run, from Start or from skip-to-episode, so no
    // tester starts without knowing the keys (GDD, Controls).
    public const string Controls =
        "CONTROLS\n" +
        "Move - WASD / Arrow keys\n" +
        "Interact / Use - Space / E / Left click\n" +
        "Pause - Esc";

    // Above the pause menu and the died screen; below the ending.
    private const int SortingOrder = 550;

    // Paper and dust from the GDD palette. The menu has no HUD to borrow an
    // accent from, so the colours are set here.
    private static readonly Color Paper = new Color(0.95f, 0.93f, 0.89f, 1.0f);
    private static readonly Color Dust = new Color(0.55f, 0.56f, 0.58f, 1.0f);
    private static readonly Color Ink = new Color(0.035f, 0.035f, 0.045f, 1.0f);

    // How dark the scrim is over the ending's frozen frame.
    private const float OverSceneDim = 0.35f;

    private static StoryCard current;

    // GameFlow reads this so Esc can't unpause the episode behind the cards.
    public static bool IsPlaying => current != null && current.playing;

    private CanvasGroup group;
    private Image scrim;
    private TMP_Text body;
    private TMP_Text title;
    private TMP_Text prompt;
    private bool playing;

    public static void Play(string[] pages, System.Action then)
    {
        if (current == null) current = Build();

        // A double click on Start must not queue the cards twice.
        if (current.playing) return;
        current.StartCoroutine(current.Run(pages, then, false));
    }

    // The game's title over the frozen last frame of the ending, which shows
    // through a dimmed scrim. It goes fully black before `then` loads the menu.
    public static void PlayTitle(string text, System.Action then)
    {
        if (current == null) current = Build();
        if (current.playing) return;
        current.StartCoroutine(current.Run(new[] { text }, then, true));
    }

    private static StoryCard Build()
    {
        var root = new GameObject("StoryCard");
        DontDestroyOnLoad(root);

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        var card = root.AddComponent<StoryCard>();

        card.group = root.AddComponent<CanvasGroup>();
        card.group.alpha = 0.0f;

        // Blocks clicks while up, so the menu buttons underneath can't be
        // pressed through the cards.
        card.group.blocksRaycasts = true;

        card.scrim = Panel(root.transform, Ink);

        card.body = Label(root.transform, "Body", 44.0f, new Vector2(0.0f, 30.0f), new Vector2(1400.0f, 560.0f));
        card.body.color = Paper;

        // The longest card shrinks to fit rather than running off the screen.
        card.body.enableAutoSizing = true;
        card.body.fontSizeMin = 26.0f;
        card.body.fontSizeMax = 44.0f;

        card.title = BuildTitle(root.transform);

        card.prompt = Label(root.transform, "Prompt", 24.0f, new Vector2(0.0f, -300.0f), new Vector2(600.0f, 60.0f));
        card.prompt.color = Dust;
        card.prompt.text = "[Space] Continue";

        return card;
    }

    // The ending's title: Anton, the main menu title's font, widely spaced,
    // with a soft shadow so it reads over the frozen frame.
    private static TMP_Text BuildTitle(Transform parent)
    {
        // High in the frame, over the dark skyline, clear of Leo and Pen.
        var title = Label(parent, "Title", 180.0f, new Vector2(0.0f, 260.0f), new Vector2(1800.0f, 320.0f));
        title.color = Paper;
        title.characterSpacing = 18.0f;

        // Not in Resources, but the menu, the HUD and the pause menu all use
        // it, so it's loaded when this is built. Holding it here keeps it
        // loaded for the ending.
        foreach (var font in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
        {
            if (font.name == "Anton SDF") title.font = font;
        }

        // Same shadow set-up as the cutscene captions.
        var shadowed = new Material(title.font.material);
        shadowed.shader = Shader.Find("TextMeshPro/Mobile/Distance Field");
        shadowed.EnableKeyword(ShaderUtilities.Keyword_Underlay);
        shadowed.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.0f, 0.0f, 0.0f, 0.8f));
        shadowed.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.6f);
        shadowed.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.7f);
        shadowed.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.3f);
        title.fontSharedMaterial = shadowed;

        return title;
    }

    private static Image Panel(Transform parent, Color colour)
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
        return image;
    }

    private static TMP_Text Label(Transform parent, string name, float size, Vector2 offset, Vector2 box)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = box;
        rect.anchoredPosition = offset;

        var label = holder.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = size;
        label.lineSpacing = 20.0f;
        label.raycastTarget = false;
        label.alpha = 0.0f;

        // The menu's own typeface, so the cards read as the same game.
        if (HUD.Font != null)
        {
            label.font = HUD.Font;
        }
        else
        {
            var menuText = Object.FindFirstObjectByType<TextMeshProUGUI>();
            if (menuText != null && menuText != label) label.font = menuText.font;
        }

        return label;
    }

    private IEnumerator Run(string[] pages, System.Action then, bool overScene)
    {
        this.playing = true;
        this.group.blocksRaycasts = true;

        // Over the ending, the scrim only dims the frozen frame behind.
        this.scrim.color = overScene ? new Color(Ink.r, Ink.g, Ink.b, OverSceneDim) : Ink;
        TMP_Text text = overScene ? this.title : this.body;

        // Under the title over the ending, so it doesn't sit on the two of them.
        ((RectTransform)this.prompt.transform).anchoredPosition = new Vector2(0.0f, overScene ? 110.0f : -300.0f);

        yield return Fade(a => this.group.alpha = a, 0.0f, 1.0f, 0.5f);

        foreach (var page in pages)
        {
            text.text = page;

            yield return Fade(a => text.alpha = a, 0.0f, 1.0f, overScene ? 1.2f : 0.6f);
            this.prompt.alpha = 1.0f;

            // Ignores the press that opened the cards, and anything mashed
            // during the fade.
            yield return new WaitForSecondsRealtime(0.3f);
            while (!Pressed()) yield return null;

            this.prompt.alpha = 0.0f;
            yield return Fade(a => text.alpha = a, 1.0f, 0.0f, 0.35f);
        }

        // Black out the frozen frame before the menu loads under it.
        if (overScene)
        {
            yield return Fade(a => this.scrim.color = new Color(Ink.r, Ink.g, Ink.b, a), OverSceneDim, 1.0f, 0.5f);
        }

        // Loads while the screen is still black, then fades over the new scene.
        then?.Invoke();
        yield return null;

        yield return Fade(a => this.group.alpha = a, 1.0f, 0.0f, 0.6f);

        this.group.blocksRaycasts = false;
        this.playing = false;
    }

    private static bool Pressed()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return false;

        return keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame;
    }

    // Unscaled, so the cards still play if timeScale was left at zero.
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
