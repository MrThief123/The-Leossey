// COMP30019 - Graphics and Interaction
// GRA-65 / GRA-92: Cutscenes across the game

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Plays the staged trailer shots (Trailer_* scenes) as the game's cutscenes,
// with the story told as large captions over them instead of text cards.
//
// TrailerRig scenes were built for Editor-only recording (see
// TrailerSequencer), so this is a runtime-safe loader: it loads each shot
// scene for real (it must be in Build Settings), drives its TrailerRig's
// clock itself, and covers every hard cut with a black screen so the swap
// doesn't flash raw geometry for a frame.
//
// Holding Space / Enter / the mouse button for a second skips the current
// shot. A hold rather than a press, so mashing through can't skip the story
// by accident (GRA-92); a ring in the corner fills while it's held.
public class IntroCutscene : MonoBehaviour
{
    // One shot: a Trailer_* scene and the lines shown over it, one after
    // the other. If the lines need longer to read than the shot runs, the
    // shot is slowed down to fit rather than frozen on its last frame.
    public class Shot
    {
        public string scene;
        public string[] lines;

        // The game's last shot holds its final frame (time stopped) for the
        // title card to sit over, instead of fading to black.
        public bool freezeAtEnd;

        public Shot(string scene, params string[] lines)
        {
            this.scene = scene;
            this.lines = lines;
        }
    }

    // ------------------------------------------------------------ the story

    public static readonly Shot[] Opening =
    {
        new Shot("Trailer_Agamemnon",
            Big("MYTHICA, 2177."),
            "For six years, Leo trained an AI without ever realising it."),
        new Shot("Trailer_Terminated",
            "This morning, it replaced him.",
            "He was given 15 minutes to clear his desk."),
        new Shot("Trailer_Desk",
            "Once, a horse was enough to open a city's gates.",
            "Leo doesn't have a horse. He has a Trojan."),
        new Shot("Trailer_PenWaiting",
            "Now he is the most wanted man on earth.",
            "His wife, Pen, is waiting for him.",
            Big("DEFY THE OVERLORDS") + "\nCan you make it home in ten minutes?"),
    };

    // Mid-Episode 1, the moment the spear blinds the camera.
    public static readonly Shot EyeDown = new Shot("Trailer_EyeDown",
        "The eye is blind.",
        "Get out before the company sends more.");

    // EVA and Leo's exchange. The builder cuts Trailer_EvaTalk on these same
    // lines (see TrailerCutscenes.BuildEvaTalk), so edit them here only.
    public static readonly string[] EvaLines =
    {
        "<color=#7FE8FF>EVA:</color> Welcome, guest. I'm EVA. Tell me what you remember.",
        "<color=#FFC37F>LEO:</color> I was going somewhere. I... can't remember where.",
        "<color=#7FE8FF>EVA:</color> Then stay. Play. Forget.",
        "<color=#FFC37F>LEO:</color> No. There was someone. A wife.",
        "<color=#7FE8FF>EVA:</color> Beat my games, and the fog lifts. Lose, and the house wins.",
    };

    // The shots that lead into each episode, whichever way the player arrives.
    public static Shot[] ForEpisode(string episodeScene)
    {
        switch (episodeScene)
        {
            case "Ep1_Office":
                return new[]
                {
                    new Shot("Trailer_IntroOffice",
                        "The company knows what you did.",
                        "A single, giant eye guards the only way out.",
                        "Assemble the spear. Blind the eye."),
                };

            case "Ep2_Train":
                return new[]
                {
                    new Shot("Trailer_Station",
                        "You flee the office and stumble to the train station.",
                        "But your voyage home has only just begun."),
                    new Shot("Trailer_IntroTrain",
                        "Holographic billboards pull you in with ads made just for you.",
                        "Phone-addicted zombies sing you everything you want to hear."),
                    new Shot("Trailer_Mast",
                        "Break their hold, before they keep you forever."),
                };

            case "Ep3_Casino":
                return new[]
                {
                    new Shot("Trailer_TrainArrival",
                        "You stumble off the train, dazed and hurt.",
                        "Neon. Music. The fog sets in fast."),
                    new Shot("Trailer_IntroCasino",
                        "It's a casino."),
                    new Shot("Trailer_EvaTalk", EvaLines),
                };

            case "Ep4_House":
                return new[]
                {
                    new Shot("Trailer_IntroHouse",
                        "You've made it home."),
                    new Shot("Trailer_DroneOpening",
                        "But the company followed you.",
                        "The fight of your life awaits, and so does Pen.",
                        "<b>Prove who you are.</b>"),
                };

            default:
                return null;
        }
    }

    public static readonly Shot[] Ending =
    {
        new Shot("Trailer_Home",
            Big("HOME"),
            "You made it home to your loving wife, Pen."),
        new Shot("Trailer_PenReveal",
            "(a GPT model, $13.99 a month.)"),
        new Shot("Trailer_Blackout",
            "The voyage is over, but the chaos has only begun.",
            "<b>You have broken Musk's Law, and ended the age of Silicon.</b>") { freezeAtEnd = true },
    };

    private static string Big(string text)
    {
        return "<size=150%>" + text + "</size>";
    }

    // Seconds a line stays up: a beat to land plus a quarter second a word.
    // Public so the editor builder can cut a shot on the same timings.
    public static float ReadTime(string line)
    {
        string plain = System.Text.RegularExpressions.Regex.Replace(line, "<.*?>", " ");
        int words = plain.Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries).Length;
        return Mathf.Max(2.0f, 1.0f + 0.25f * words);
    }

    // ------------------------------------------------------------- playback

    // Above the episode's own HUD, below the story cards.
    private const int SortingOrder = 540;

    // Under the black scrim, so every fade covers the captions too.
    private const int CaptionOrder = 535;

    private static IntroCutscene current;

    // GameFlow reads this so Esc can't open the pause menu mid-cutscene.
    public static bool IsPlaying => current != null && current.playing;

    private CanvasGroup group;
    private CanvasGroup captionGroup;
    private TMP_Text caption;
    private CanvasGroup skipGroup;
    private Image skipFill;
    private bool playing;

    // How long the skip input has to be held to skip a shot.
    private const float HoldToSkip = 1.0f;

    // Plays the shots back to back as one cutscene, then calls `then` while
    // the screen is still black (callers load the next scene there).
    public static void PlaySequence(Shot[] shots, System.Action then)
    {
        if (shots == null || shots.Length == 0)
        {
            then?.Invoke();
            return;
        }

        if (current == null) current = Build();
        current.StartCoroutine(current.Run(shots, then));
    }

    // Plays one shot over an episode that is still loaded, then hands back
    // to it -- used mid-episode, where loading the shot normally would throw
    // away the player's progress. The caller freezes the episode.
    public static void PlayOver(Shot shot, System.Action then)
    {
        if (current == null) current = Build();
        current.StartCoroutine(current.RunOver(shot, then));
    }

    public static Shot[] Join(Shot[] a, Shot[] b)
    {
        var all = new List<Shot>();
        if (a != null) all.AddRange(a);
        if (b != null) all.AddRange(b);
        return all.ToArray();
    }

    private static IntroCutscene Build()
    {
        var root = new GameObject("IntroCutscene");
        DontDestroyOnLoad(root);

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;
        Stretch(root.transform, "Scrim", Color.black);

        var player = root.AddComponent<IntroCutscene>();
        player.group = root.AddComponent<CanvasGroup>();
        player.group.alpha = 1.0f;
        player.group.blocksRaycasts = true;

        player.BuildCaption();
        return player;
    }

    // Large outlined text across the bottom of the screen.
    private void BuildCaption()
    {
        var root = new GameObject("CutsceneCaption");
        DontDestroyOnLoad(root);

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = CaptionOrder;

        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        this.captionGroup = root.AddComponent<CanvasGroup>();
        this.captionGroup.alpha = 0.0f;
        this.captionGroup.blocksRaycasts = false;

        var holder = new GameObject("Caption", typeof(RectTransform));
        holder.transform.SetParent(root.transform, false);
        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.0f);
        rect.anchorMax = new Vector2(0.5f, 0.0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1700.0f, 210.0f);
        rect.anchoredPosition = new Vector2(0.0f, 125.0f);

        var label = holder.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 30.0f;
        label.fontSizeMax = 56.0f;
        label.color = new Color(0.95f, 0.93f, 0.89f, 1.0f);
        label.raycastTarget = false;
        label.alpha = 0.0f;

        // Oswald Bold, the menu buttons' font. It isn't in Resources, but the
        // menu and every episode's pause menu use it, so it's already loaded.
        foreach (var font in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
        {
            if (font.name == "Oswald Bold SDF") label.font = font;
        }

        // No backing band: a dark outline and a soft drop shadow keep the
        // text readable over bright shots instead. The mobile SDF shader,
        // because TMP's own Drop Shadow material (always in the build, it's
        // in Resources) uses it with these same keywords, so WebGL keeps them.
        var outlined = new Material(label.font.material);
        outlined.shader = Shader.Find("TextMeshPro/Mobile/Distance Field");
        outlined.EnableKeyword("OUTLINE_ON");
        outlined.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.25f);
        outlined.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0.0f, 0.0f, 0.0f, 0.9f));
        outlined.EnableKeyword(ShaderUtilities.Keyword_Underlay);
        outlined.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.0f, 0.0f, 0.0f, 0.75f));
        outlined.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.8f);
        outlined.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.6f);
        outlined.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.4f);
        label.fontSharedMaterial = outlined;
        label.characterSpacing = 2.0f;

        this.caption = label;
        BuildSkipRing(root.transform, label.font);
    }

    // "Hold to skip" with a ring that fills clockwise, top right. Made bigger
    // after the retest: at 26pt it was easy to miss. On the
    // caption canvas so the black fades cover it too.
    private void BuildSkipRing(Transform parent, TMP_FontAsset font)
    {
        var holder = new GameObject("SkipHint", typeof(RectTransform));
        holder.transform.SetParent(parent, false);
        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(1.0f, 1.0f);
        rect.anchorMax = new Vector2(1.0f, 1.0f);
        rect.pivot = new Vector2(1.0f, 1.0f);
        rect.sizeDelta = new Vector2(460.0f, 84.0f);
        rect.anchoredPosition = new Vector2(-40.0f, -40.0f);
        this.skipGroup = holder.AddComponent<CanvasGroup>();
        this.skipGroup.blocksRaycasts = false;
        this.skipGroup.alpha = 0.0f;

        Sprite ring = RingSprite();
        Image back = RingImage(holder.transform, ring, new Color(1.0f, 1.0f, 1.0f, 0.25f));
        this.skipFill = RingImage(holder.transform, ring, new Color(0.95f, 0.93f, 0.89f, 1.0f));
        this.skipFill.type = Image.Type.Filled;
        this.skipFill.fillMethod = Image.FillMethod.Radial360;
        this.skipFill.fillOrigin = (int)Image.Origin360.Top;
        this.skipFill.fillClockwise = true;
        this.skipFill.fillAmount = 0.0f;

        var labelHolder = new GameObject("Label", typeof(RectTransform));
        labelHolder.transform.SetParent(holder.transform, false);
        var labelRect = (RectTransform)labelHolder.transform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = new Vector2(-64.0f - 18.0f, 0.0f);
        var label = labelHolder.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.text = "Hold Space to skip";
        label.fontSize = 36.0f;
        label.alignment = TextAlignmentOptions.MidlineRight;
        label.color = new Color(0.95f, 0.93f, 0.89f, 0.8f);
        label.raycastTarget = false;
    }

    private static Image RingImage(Transform parent, Sprite sprite, Color colour)
    {
        var holder = new GameObject("Ring", typeof(RectTransform));
        holder.transform.SetParent(parent, false);
        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(1.0f, 0.5f);
        rect.anchorMax = new Vector2(1.0f, 0.5f);
        rect.pivot = new Vector2(1.0f, 0.5f);
        rect.sizeDelta = new Vector2(64.0f, 64.0f);
        var image = holder.AddComponent<Image>();
        image.sprite = sprite;
        image.color = colour;
        image.raycastTarget = false;
        return image;
    }

    // A filled Image needs a sprite to cut, so draw a ring into a texture.
    private static Sprite RingSprite()
    {
        const int size = 128;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float outer = size * 0.5f - 1.0f;
        float inner = outer - 14.0f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size * 0.5f, size * 0.5f));
                // One pixel of soft edge on each side of the ring.
                float a = Mathf.Clamp01(outer - d + 0.5f) * Mathf.Clamp01(d - inner + 0.5f);
                texture.SetPixel(x, y, new Color(1.0f, 1.0f, 1.0f, a));
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private static void Stretch(Transform parent, string name, Color colour)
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
    }

    private IEnumerator Run(Shot[] shots, System.Action then)
    {
        this.Begin();
        if (this.group.alpha < 1.0f) yield return Fade(1.0f);

        foreach (var shot in shots)
        {
            yield return SceneManager.LoadSceneAsync(shot.scene, LoadSceneMode.Single);

            // The episode that froze itself for the cut is gone now, and the
            // shot's animators and rain need time running.
            Time.timeScale = 1.0f;

            yield return PlayShot(shot);
        }

        // Loads while the screen is black, then fades in over whatever this
        // hands off to.
        then?.Invoke();
        yield return null;

        yield return Fade(0.0f);
        this.End();
    }

    private IEnumerator RunOver(Shot shot, System.Action then)
    {
        this.Begin();
        PlayerController.InputSuspended = true;
        yield return Fade(1.0f);

        var episode = SceneManager.GetActiveScene();
        yield return SceneManager.LoadSceneAsync(shot.scene, LoadSceneMode.Additive);
        var trailer = SceneManager.GetSceneByName(shot.scene);

        // The episode stays loaded underneath, so switch off everything of
        // it that would show or be heard through the shot. The active scene
        // decides ambient light and fog, so the shot gets its own.
        var hidden = new List<Behaviour>();
        foreach (var root in episode.GetRootGameObjects())
        {
            Hide(root.GetComponentsInChildren<Camera>(), hidden);
            Hide(root.GetComponentsInChildren<AudioListener>(), hidden);
            Hide(root.GetComponentsInChildren<Light>(), hidden);
            Hide(root.GetComponentsInChildren<Canvas>(), hidden);
        }
        SceneManager.SetActiveScene(trailer);

        yield return PlayShot(shot);

        SceneManager.SetActiveScene(episode);
        yield return SceneManager.UnloadSceneAsync(trailer);
        foreach (var b in hidden)
        {
            if (b != null) b.enabled = true;
        }

        PlayerController.InputSuspended = false;
        then?.Invoke();

        yield return Fade(0.0f);
        this.End();
    }

    private static void Hide(Behaviour[] parts, List<Behaviour> hidden)
    {
        foreach (var part in parts)
        {
            if (!part.enabled) continue;
            part.enabled = false;
            hidden.Add(part);
        }
    }

    private void Begin()
    {
        this.playing = true;
        this.group.blocksRaycasts = true;
    }

    private void End()
    {
        this.group.blocksRaycasts = false;
        this.playing = false;
    }

    // Runs one loaded shot: fades it in, plays the rig and the captions on
    // the same clock, fades back to black.
    private IEnumerator PlayShot(Shot shot)
    {
        var rig = Object.FindFirstObjectByType<TrailerRig>();
        if (rig == null) yield break;

        // The rig's own clock is scaled time, which a frozen episode stops,
        // so this drives it instead.
        rig.loop = false;
        rig.scrub = true;
        rig.time = 0.0f;

        float readTotal = 0.0f;
        foreach (var line in shot.lines) readTotal += ReadTime(line);
        float length = Mathf.Max(rig.duration, readTotal);

        this.caption.text = "";
        this.caption.alpha = 0.0f;
        // Also shows the skip ring, which shares this canvas.
        this.captionGroup.alpha = 1.0f;

        // A hold has to start in this shot; one carried over from the last
        // shot (or from the card before) doesn't count until it's let go.
        float held = 0.0f;
        bool waitForRelease = SkipHeld();
        this.skipFill.fillAmount = 0.0f;
        this.skipGroup.alpha = 1.0f;

        yield return Fade(0.0f);

        float t = 0.0f;
        while (t < length)
        {
            if (!SkipHeld()) waitForRelease = false;
            if (SkipHeld() && !waitForRelease) held += Time.unscaledDeltaTime;
            else held = 0.0f;

            this.skipFill.fillAmount = held / HoldToSkip;
            if (held >= HoldToSkip) break;

            rig.time = t * rig.duration / length;
            ShowCaption(shot.lines, t, length / Mathf.Max(readTotal, 0.01f));

            yield return null;
            t += Time.unscaledDeltaTime;
        }

        if (shot.freezeAtEnd)
        {
            // Jump to the final pose even if the shot was skipped, then stop
            // time so the idle animations freeze too. ReturnToMainMenu puts
            // timeScale back. The last caption has already faded out.
            rig.time = rig.duration;
            Time.timeScale = 0.0f;
            this.captionGroup.alpha = 0.0f;
            this.skipGroup.alpha = 0.0f;
            yield break;
        }

        yield return Fade(1.0f);
        this.captionGroup.alpha = 0.0f;
        this.skipGroup.alpha = 0.0f;
    }

    // Picks the line that is up at time t (each gets its read time, scaled
    // up evenly when the shot is longer) and fades it in and out.
    private void ShowCaption(string[] lines, float t, float stretch)
    {
        float start = 0.0f;
        foreach (var line in lines)
        {
            float end = start + ReadTime(line) * stretch;
            if (t < end)
            {
                if (this.caption.text != line) this.caption.text = line;
                this.caption.alpha = Mathf.Clamp01(Mathf.Min((t - start) / 0.3f, (end - t) / 0.3f));
                return;
            }
            start = end;
        }
    }

    private static bool SkipHeld()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        return (keyboard != null && (keyboard.spaceKey.isPressed || keyboard.enterKey.isPressed))
            || (mouse != null && mouse.leftButton.isPressed);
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
