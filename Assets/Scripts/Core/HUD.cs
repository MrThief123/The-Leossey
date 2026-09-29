// COMP30019 - Graphics and Interaction

using UnityEngine;
using TMPro;

// Objective prompt, interact prompt and episode title card (GDD, HUD).
// Episode owners drop the prefab in and fill in the "This episode" fields;
// only the objective ever needs setting from code.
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
    [SerializeField] private string episodeTitle = "Episode 1 - Office";
    [SerializeField] private string objective = "";

    // The chapter's own light, per the GDD palette: camera red, holographic
    // cyan, fog purple, doorstep amber.
    [SerializeField] private Color accent = Color.white;

    [Header("Title card")]
    [SerializeField] private float hold = 2.0f;
    [SerializeField] private float fade = 1.0f;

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
    private float shownAt;

    // Static so episode scripts don't need a reference, and so scenes without
    // a HUD (the menu) stay callable. "" hides the pill.
    public static void SetObjective(string text)
    {
        if (current != null) current.WriteObjective(text);
    }

    private void Awake()
    {
        current = this;
        chromeVisible = true;

        this.objectiveLabel.color = this.accent;
        this.interactLabel.color = this.accent;
        this.titleLabel.color = this.accent;

        WriteObjective(this.objective);

        this.titleLabel.text = this.episodeTitle;
        this.titleCard.alpha = 1.0f;
        this.shownAt = Time.time;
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
            this.interactLabel.text = $"[Space] {prompt}";
        }

        // Re-asserted every frame: WriteObjective can re-enable the pill at
        // any time, and a one-shot SetActive(false) would not hold.
        this.objectivePill.SetActive(chromeVisible && !string.IsNullOrEmpty(this.objective));

        FadeTitle();
    }

    private void WriteObjective(string text)
    {
        this.objective = text;
        this.objectiveLabel.text = text;
        this.objectivePill.SetActive(!string.IsNullOrEmpty(text));
    }

    private void FadeTitle()
    {
        if (this.titleCard.alpha <= 0.0f) return;

        // Scaled time, so pausing on entry holds the card rather than letting
        // it fade out behind the pause menu.
        var age = Time.time - this.shownAt;
        if (age < this.hold) return;

        this.titleCard.alpha = Mathf.Clamp01(1.0f - (age - this.hold) / this.fade);
    }
}
