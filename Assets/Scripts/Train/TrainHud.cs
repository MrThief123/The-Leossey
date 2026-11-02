// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
// GRA-94. Two things T3 missed: the 90-second clock, which only ever appeared
// as a suffix on the objective line in the top-left corner, and the fact that
// the carriage doors open by holding rather than pressing.
//
// Both get their own piece of screen here. The clock goes top-centre at three
// times the size of the objective text, and the door grows a fill bar at the
// bottom of the screen the instant the key goes down -- CarriageDoor already
// printed a percentage into the interact pill, but T3 tapped the door anyway,
// so a number in a text pill is evidently not enough while a crowd is closing
// in.
//
// Builds its own canvas at runtime rather than living in HUD.prefab. HUD.cs
// and the prefab are shared by all four episodes and are Skanda's; nothing
// here touches them, so this cannot break another episode. Same approach as
// SpearBadge in Episode 1.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrainHud : MonoBehaviour
{
    // Above the episode HUD, below the died screen's 500.
    private const int SortingOrder = 140;

    // Seconds at which the clock turns red and starts pulsing.
    private const float Urgent = 15.0f;

    private const float PulsesPerSecond = 2.0f;

    private static TrainHud current;

    private TMP_Text clock;
    private RectTransform holdTrack;
    private Image holdFill;
    private CanvasGroup holdGroup;

    private Color calm;
    private Color urgent = new Color(0.878f, 0.2f, 0.169f, 1.0f);

    public static TrainHud Build()
    {
        var root = new GameObject("TrainHud");

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        // Same reference resolution as HUD.prefab so this scales with the
        // rest of the chrome instead of drifting when the window resizes.
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        var hud = root.AddComponent<TrainHud>();
        hud.calm = HUD.Accent;

        hud.BuildClock(root.transform);
        hud.BuildHoldBar(root.transform);

        current = hud;
        return hud;
    }

    private void OnDestroy()
    {
        if (current == this) current = null;
    }

    // Top centre. The objective pill owns the top left and the interact pill
    // the bottom centre, so this is the only free spot a player's eye passes
    // over while watching the aisle ahead.
    private void BuildClock(Transform parent)
    {
        var rect = Rect(parent, "Clock", new Vector2(360.0f, 120.0f));
        rect.anchorMin = new Vector2(0.5f, 1.0f);
        rect.anchorMax = new Vector2(0.5f, 1.0f);
        rect.pivot = new Vector2(0.5f, 1.0f);
        rect.anchoredPosition = new Vector2(0.0f, -40.0f);

        this.clock = rect.gameObject.AddComponent<TextMeshProUGUI>();
        this.clock.font = HUD.Font;
        this.clock.fontSize = 86.0f;
        this.clock.alignment = TextAlignmentOptions.Center;
        this.clock.color = this.calm;
        this.clock.raycastTarget = false;
        this.clock.text = string.Empty;
    }

    // Bottom centre, just above the interact pill, so the bar and the prompt
    // that explains it are read in one glance.
    private void BuildHoldBar(Transform parent)
    {
        var holder = Rect(parent, "HoldBar", new Vector2(420.0f, 18.0f));
        holder.anchorMin = new Vector2(0.5f, 0.0f);
        holder.anchorMax = new Vector2(0.5f, 0.0f);
        holder.pivot = new Vector2(0.5f, 0.0f);
        holder.anchoredPosition = new Vector2(0.0f, 190.0f);

        this.holdGroup = holder.gameObject.AddComponent<CanvasGroup>();
        this.holdGroup.alpha = 0.0f;
        this.holdGroup.blocksRaycasts = false;
        this.holdGroup.interactable = false;

        this.holdTrack = holder;

        var back = Rect(holder, "Track", Vector2.zero);
        Stretch(back);
        var backing = back.gameObject.AddComponent<Image>();
        backing.color = new Color(0.055f, 0.063f, 0.078f, 0.75f);
        backing.raycastTarget = false;

        var fill = Rect(back, "Fill", Vector2.zero);
        Stretch(fill);
        this.holdFill = fill.gameObject.AddComponent<Image>();
        this.holdFill.color = this.calm;
        this.holdFill.raycastTarget = false;

        // A plain sprite-less Image cannot be a filled image, so the bar is
        // scaled on x from the left edge instead.
        fill.pivot = new Vector2(0.0f, 0.5f);
        fill.anchorMin = new Vector2(0.0f, 0.0f);
        fill.anchorMax = new Vector2(0.0f, 1.0f);
        fill.offsetMin = new Vector2(0.0f, 0.0f);
        fill.offsetMax = new Vector2(0.0f, 0.0f);
        fill.sizeDelta = new Vector2(0.0f, 0.0f);
    }

    // Called once a second by TrainEpisode rather than every frame.
    public static void SetSeconds(int seconds)
    {
        if (current == null || current.clock == null) return;

        current.clock.text = $"{seconds}s";
        current.clock.color = seconds <= Urgent ? current.urgent : current.calm;
    }

    public static void ClearClock()
    {
        if (current != null && current.clock != null) current.clock.text = string.Empty;
    }

    // 0 to 1. CarriageDoor pushes this every frame it is being held, and the
    // bar fades out on its own once it stops arriving.
    public static void SetHold(float progress)
    {
        if (current == null || current.holdFill == null) return;

        current.holdGroup.alpha = progress > 0.001f ? 1.0f : 0.0f;

        var width = current.holdTrack.rect.width * Mathf.Clamp01(progress);
        current.holdFill.rectTransform.sizeDelta = new Vector2(width, 0.0f);
    }

    private void Update()
    {
        if (this.clock == null || this.clock.text.Length == 0) return;

        // Pulse only while red, so the clock is quiet for the first 75
        // seconds and then unmistakable.
        if (this.clock.color != this.urgent)
        {
            this.clock.transform.localScale = Vector3.one;
            return;
        }

        var beat = 1.0f + 0.08f * Mathf.Sin(Time.unscaledTime * PulsesPerSecond * Mathf.PI * 2.0f);
        this.clock.transform.localScale = Vector3.one * beat;
    }

    private static RectTransform Rect(Transform parent, string name, Vector2 size)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.sizeDelta = size;
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
