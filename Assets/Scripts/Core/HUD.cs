// COMP30019 - Graphics and Interaction

using System.Collections;
using UnityEngine;
using TMPro;

// Objective prompt, interact prompt and the chapter intro (GDD, HUD).
// Episode owners drop the prefab in and fill in the "This episode" fields;
// only the objective ever needs setting from code.
//
// The chapter intro is three large centred lines -- "EPISODE 2", "TRAIN" and
// the objective. The first two fade out, and the objective shrinks and flies
// into the objective pill, so the player sees where the goal lives on screen.
public class HUD : MonoBehaviour
{
    [Header("Widgets")]
    [SerializeField] private GameObject objectivePill;
    [SerializeField] private TMP_Text objectiveLabel;
    [SerializeField] private GameObject interactPill;
    [SerializeField] private TMP_Text interactLabel;
    [SerializeField] private CanvasGroup titleCard;
    [SerializeField] private TMP_Text titleLabel;

    [Header("This episode")]
    // Written "EPISODE 2 - TRAIN": split on the dash into the intro's first
    // two lines.
    [SerializeField] private string episodeTitle = "Episode 1 - Office";
    [SerializeField] private string objective = "";

    // The chapter's own light, per the GDD palette: camera red, holographic
    // cyan, fog purple, doorstep amber.
    [SerializeField] private Color accent = Color.white;

    [Header("Chapter intro")]
    // How long all three lines sit centred before the first two go.
    [SerializeField] private float hold = 2.0f;
    [SerializeField] private float fade = 1.0f;

    private const float ObjectiveStartSize = 52.0f;
    private const float FlyTime = 0.7f;

    // Set by GameFlow before a restart reloads the episode. Replaying the
    // whole intro on every death would get old fast.
    public static bool SkipNextIntro { get; set; }

    private static HUD current;

    // Exposed for overlays that are built at runtime rather than living in
    // this prefab -- the died screen reads both so it matches the episode's
    // own colour and typeface instead of falling back to TMP's defaults.
    public static Color Accent => current != null ? current.accent : Color.white;

    public static TMP_FontAsset Font =>
        current != null && current.objectiveLabel != null ? current.objectiveLabel.font : null;

    // Overlays that draw beneath the HUD (the casino minigames) hide the
    // pills, or they would float over the board.
    private static bool chromeVisible = true;

    public static void SetChromeVisible(bool visible)
    {
        chromeVisible = visible;
    }

    private PlayerController player;

    // While true the objective lives in the intro, not the pill.
    private bool introPlaying;
    private TMP_Text introObjective;

    // Static so episode scripts don't need a reference, and so scenes without
    // a HUD (the menu) stay callable. "" hides the pill.
    public static void SetObjective(string text)
    {
        if (current != null) current.WriteObjective(text);
    }

    // A brief line of Leo's own thought, for the moment a player tries
    // something the episode isn't ready to let happen yet (throwing a spear
    // that isn't assembled, say). Fades in, holds, fades out -- not a pill,
    // because nothing about it should persist once it's made its point.
    public static void ShowHint(string text)
    {
        if (current != null) current.DisplayHint(text);
    }

    private TMP_Text hintLabel;
    private Coroutine hintRoutine;

    private void Awake()
    {
        current = this;
        chromeVisible = true;

        this.objectiveLabel.color = this.accent;
        this.interactLabel.color = this.accent;

        // The old top title card is replaced by the chapter intro.
        this.titleCard.alpha = 0.0f;

        WriteObjective(this.objective);

        if (!SkipNextIntro) StartCoroutine(PlayIntro());
        SkipNextIntro = false;
    }

    private void OnDestroy()
    {
        // The next scene's HUD wakes before this one is destroyed, so only
        // clear the reference if it is still ours.
        if (current == this) current = null;
    }

    private void Start()
    {
        // Start, not Awake: Leo is a separate prefab in the same scene.
        this.player = Object.FindFirstObjectByType<PlayerController>();
    }

    private void Update()
    {
        var prompt = this.player == null || this.player.Current == null
            ? null
            : this.player.Current.Prompt;

        // Space, not E: that is what the GDD's controls table binds.
        this.interactPill.SetActive(chromeVisible && !string.IsNullOrEmpty(prompt));
        if (!string.IsNullOrEmpty(prompt))
        {
            this.interactLabel.text = prompt.StartsWith("Locked") ? prompt : $"[Space] {prompt}";
        }

        // Re-asserted every frame: WriteObjective can re-enable the pill at
        // any time, and a one-shot SetActive(false) would not hold.
        this.objectivePill.SetActive(chromeVisible && !this.introPlaying && !string.IsNullOrEmpty(this.objective));

        // Episodes can change the objective mid-intro (the train's countdown
        // does it every second), so the flying copy follows along.
        if (this.introObjective != null) this.introObjective.text = this.objective;
    }

    // The pill's width in the prefab, and the room the label leaves either side.
    private const float PillMinWidth = 520.0f;
    private const float PillPadding = 56.0f;

    private void WriteObjective(string text)
    {
        this.objective = text;
        this.objectiveLabel.text = text;

        // Long objectives ("Spear assembled - throw it at the camera [Space]")
        // wrapped onto a second line and spilled out of the pill, so the pill
        // now widens to fit its text instead.
        var pill = (RectTransform)this.objectivePill.transform;
        var textWidth = this.objectiveLabel.GetPreferredValues(text).x;
        pill.sizeDelta = new Vector2(Mathf.Max(PillMinWidth, textWidth + PillPadding), pill.sizeDelta.y);

        this.objectivePill.SetActive(!this.introPlaying && !string.IsNullOrEmpty(text));
    }

    private void DisplayHint(string text)
    {
        if (this.hintRoutine != null) StopCoroutine(this.hintRoutine);
        this.hintRoutine = StartCoroutine(PlayHint(text));
    }

    // Fade in, hold, fade out. Restarting on a fresh press (StopCoroutine
    // above) rather than queuing means a player who keeps trying just keeps
    // the same line on screen instead of stacking repeats.
    private IEnumerator PlayHint(string text)
    {
        if (this.hintLabel == null)
        {
            this.hintLabel = Line((RectTransform)transform, "", 34.0f, -220.0f, this.objectiveLabel.font, this.accent);
            this.hintLabel.gameObject.AddComponent<CanvasGroup>();
        }

        var group = this.hintLabel.GetComponent<CanvasGroup>();
        this.hintLabel.text = text;
        this.hintLabel.gameObject.SetActive(true);
        group.alpha = 0.0f;

        yield return Tween(0.2f, t => group.alpha = t);
        yield return new WaitForSeconds(1.6f);
        yield return Tween(0.3f, t => group.alpha = 1.0f - t);

        this.hintLabel.gameObject.SetActive(false);
        this.hintRoutine = null;
    }

    // Scaled time throughout, so pausing on entry holds the intro rather
    // than letting it play out behind the pause menu.
    private IEnumerator PlayIntro()
    {
        this.introPlaying = true;

        var parts = this.episodeTitle.Split('-');
        var number = parts[0].Trim().ToUpper();
        var name = parts.Length > 1 ? parts[1].Trim().ToUpper() : "";

        var group = Group("ChapterIntro");
        var numberLabel = Line(group, number, 44.0f, 130.0f, this.titleLabel.font, new Color(0.86f, 0.88f, 0.91f, 1.0f));
        var nameLabel = Line(group, name, 150.0f, 20.0f, this.titleLabel.font, this.accent);
        this.introObjective = Line((RectTransform)transform, this.objective, ObjectiveStartSize, -110.0f,
            this.objectiveLabel.font, this.accent);

        var groupFade = group.gameObject.AddComponent<CanvasGroup>();
        var objectiveFade = this.introObjective.gameObject.AddComponent<CanvasGroup>();

        yield return Tween(0.4f, t => { groupFade.alpha = t; objectiveFade.alpha = t; });
        yield return new WaitForSeconds(this.hold);

        // Episode number and name go first.
        yield return Tween(this.fade * 0.5f, t => groupFade.alpha = 1.0f - t);
        Destroy(group.gameObject);

        // Then the objective shrinks into the pill's text, landing where the
        // pill draws it (left-aligned) so the swap is invisible.
        if (!string.IsNullOrEmpty(this.objective))
        {
            var rect = this.introObjective.rectTransform;
            var from = rect.position;
            var fromSize = this.introObjective.fontSize;

            yield return Tween(FlyTime, t =>
            {
                var e = Mathf.SmoothStep(0.0f, 1.0f, t);
                this.introObjective.fontSize = Mathf.Lerp(fromSize, this.objectiveLabel.fontSize, e);
                rect.position = Vector3.Lerp(from, PillTextCentre(), e);
            });
        }

        Destroy(this.introObjective.gameObject);
        this.introObjective = null;
        this.introPlaying = false;
    }

    // The world position of the centre of the objective as the pill draws it:
    // its left edge plus half the text's width, at the pill's vertical centre.
    private Vector3 PillTextCentre()
    {
        var label = this.objectiveLabel.rectTransform;
        var corners = new Vector3[4];
        label.GetWorldCorners(corners);

        var width = this.objectiveLabel.GetPreferredValues(this.objective).x * label.lossyScale.x;
        var left = corners[0].x;
        var middle = (corners[0].y + corners[1].y) * 0.5f;

        return new Vector3(left + width * 0.5f, middle, 0.0f);
    }

    private RectTransform Group(string name)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(transform, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = Vector2.zero;
        return rect;
    }

    private static TMP_Text Line(RectTransform parent, string text, float size, float y, TMP_FontAsset font, Color colour)
    {
        var holder = new GameObject("Line", typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1600.0f, size * 1.4f);
        rect.anchoredPosition = new Vector2(0.0f, y);

        var label = holder.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.font = font;
        label.fontSize = size;
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    private static IEnumerator Tween(float seconds, System.Action<float> step)
    {
        for (var t = 0.0f; t < seconds; t += Time.deltaTime)
        {
            step(t / seconds);
            yield return null;
        }

        step(1.0f);
    }
}
