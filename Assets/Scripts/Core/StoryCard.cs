// COMP30019 - Graphics and Interaction
// GRA-65: Cutscenes across the game

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Plain text cards that tell the story between Start and Episode 1.
//
// Stand-in for the evaluation build: the GDD's opening is a text scrawl over
// three stills, which replaces this for the final build. Until then the
// player still gets the setup -- fired by the AI, the virus, the drive home,
// the crash -- before being dropped into the dark office.
//
// Built at runtime like the died and ending screens, so no scene or prefab
// is touched. It survives the scene load so the last card can fade out over
// Episode 1 instead of cutting to it.
public class StoryCard : MonoBehaviour
{
    // Shown before every run, from Start or from skip-to-episode, so no
    // tester starts without knowing the keys (GDD, Controls).
    public const string Controls =
        "CONTROLS\n" +
        "Move - WASD / Arrow keys\n" +
        "Interact / Use - Space\n" +
        "Pause - Esc";

    // The opening: the GDD's setup (fired by the AI, the virus, the chase)
    // told as three beats of the Odyssey. Headings go through Heading() so
    // they read larger than the body.
    public static readonly string[] Opening =
    {
        Controls,
        "<size=140%>MYTHICA, 2177.</size>",

        Heading("A JOB") +
        "For six years, Leo worked as a data cleaner, training an AI model without ever realizing it. " +
        "This morning he was replaced by the AI, and given 15 minutes to clear his desk.",

        Heading("A GIFT") +
        "Once, it was enough to get a whole city to open the gates. " +
        "In 2177, Leo doesn't have a horse, but he does have a Trojan. " +
        "A small virus on a USB stick, enough to wipe all the company's data.",

        Heading("A FLEET") +
        "Now, he is the most wanted man on the face of the earth. " +
        "He just wants to get home - whatever it takes. His wife is waiting for him.\n\n" +
        Heading("DEFY THE OVERLORDS") +
        "Men have spent 10 years on voyages - can you make it home in ten minutes?"
    };

    // One card before each episode, whichever way the player arrives.
    public static string ChapterFor(string sceneName)
    {
        switch (sceneName)
        {
            case "Ep1_Office":
                return Heading("THE EYE") +
                    "The company knows what you did.\n" +
                    "Its security system guards the only way out of the office: a single, giant eye.\n" +
                    "Assemble what you can, and throw the spear at the eye.";

            case "Ep2_Train":
                return Heading("THE SONG") +
                    "You escape the office onto a train.\n" +
                    "Holographic billboards pull you in with hyper-personalised ads, " +
                    "and phone-addicted zombies sing you everything you want to hear.\n" +
                    "Break their hold before they keep you forever.";

            case "Ep3_Casino":
                return Heading("THE FOG") +
                    "You stumble, dazed, into a building. The fog sets in fast. It's a casino.\n" +
                    "Beat the games to clear your mind, or the house wins.";

            case "Ep4_House":
                return Heading("THE HOMECOMING") +
                    "You've made it home, but the company followed you.\n" +
                    "The fight of your life awaits, and so does your wife.\n" +
                    "Prove who you are.";

            default:
                return null;
        }
    }

    private static string Heading(string text)
    {
        return $"<size=140%>{text}</size>\n";
    }

    // Above the pause menu and the died screen; below the ending.
    private const int SortingOrder = 550;

    // Paper and dust from the GDD palette. The menu has no HUD to borrow an
    // accent from, so the colours are set here.
    private static readonly Color Paper = new Color(0.95f, 0.93f, 0.89f, 1.0f);
    private static readonly Color Dust = new Color(0.55f, 0.56f, 0.58f, 1.0f);

    private static StoryCard current;

    // GameFlow reads this so Esc can't unpause the episode behind the cards.
    public static bool IsPlaying => current != null && current.playing;

    private CanvasGroup group;
    private TMP_Text body;
    private TMP_Text prompt;
    private bool playing;

    // boom is optional: the menu passes in a one-bar staff-knock loop that
    // runs under the opening's story cards. Other card calls play in silence.
    public static void Play(string[] pages, System.Action then, AudioSource boom = null)
    {
        if (current == null) current = Build();

        // A double click on Start must not queue the cards twice.
        if (current.playing) return;
        current.StartCoroutine(current.Run(pages, then, boom));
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

        Panel(root.transform, new Color(0.035f, 0.035f, 0.045f, 1.0f));

        card.body = Label(root.transform, "Body", 44.0f, new Vector2(0.0f, 30.0f), new Vector2(1400.0f, 560.0f));
        card.body.color = Paper;

        // The longest card shrinks to fit rather than running off the screen.
        card.body.enableAutoSizing = true;
        card.body.fontSizeMin = 26.0f;
        card.body.fontSizeMax = 44.0f;

        card.prompt = Label(root.transform, "Prompt", 24.0f, new Vector2(0.0f, -300.0f), new Vector2(600.0f, 60.0f));
        card.prompt.color = Dust;
        card.prompt.text = "[Space] Continue";

        return card;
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
        var menuText = Object.FindFirstObjectByType<TextMeshProUGUI>();
        if (menuText != null && menuText != label) label.font = menuText.font;

        return label;
    }

    private IEnumerator Run(string[] pages, System.Action then, AudioSource boom)
    {
        this.playing = true;
        this.group.blocksRaycasts = true;

        yield return Fade(a => this.group.alpha = a, 0.0f, 1.0f, 0.5f);

        foreach (var page in pages)
        {
            this.body.text = page;

            // Loops under the opening's story cards, not the controls card
            // before them or the episode card after. Started once so the
            // rhythm carries on across page turns.
            if (boom != null)
            {
                var story = page != Controls && System.Array.IndexOf(Opening, page) >= 0;
                if (story && !boom.isPlaying)
                {
                    boom.loop = true;
                    boom.Play();
                }
                else if (!story && boom.isPlaying)
                {
                    boom.Stop();
                }
            }

            yield return Fade(a => this.body.alpha = a, 0.0f, 1.0f, 0.6f);
            this.prompt.alpha = 1.0f;

            // Ignores the press that opened the cards, and anything mashed
            // during the fade.
            yield return new WaitForSecondsRealtime(0.3f);
            while (!Pressed()) yield return null;

            this.prompt.alpha = 0.0f;
            yield return Fade(a => this.body.alpha = a, 1.0f, 0.0f, 0.35f);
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
