// COMP30019 - Graphics and Interaction
// GRA-62: UI and HUD across the game

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// The spear slot in Episode 1's HUD corner.
//
// Leo collects three pieces, and until now the only sign the spear existed
// was the objective line changing. That reads as a quest log, not as holding
// something -- so the assembled spear now sits in the corner and leaves when
// it is thrown, which is the whole of Leo's inventory in this episode.
//
// The spear itself is drawn by SpearGraphic, which emits its own triangles.
// Art imports go through Ishan (GRA-57) and the Assets folder has a 250 MB
// ceiling, so a generated mesh costs nothing and needs no sprite.
//
// Like the died screen, it builds its own canvas at runtime instead of living
// in HUD.prefab. Ishan is editing Ep1_Office this week; anything that touches
// that scene file conflicts with him, and nothing here does.
public class SpearBadge : MonoBehaviour
{
    // Under the died screen's 500, over the episode HUD.
    private const int SortingOrder = 120;

    private const float ShowTime = 0.26f;
    private const float HideTime = 0.18f;

    // Top right. The objective pill owns the top left, the interact prompt
    // owns the bottom centre, and the title card is 1200 wide and centred --
    // so at the 1920 reference width this corner is the only one that never
    // has anything else in it.
    private static readonly Vector2 Corner = new Vector2(-54.0f, -48.0f);

    private CanvasGroup group;
    private RectTransform slot;
    private Coroutine playing;

    public static SpearBadge Build()
    {
        var root = new GameObject("SpearBadge");

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        // Same reference resolution as HUD.prefab, so the badge sits at the
        // same scale as the pills instead of drifting away from them when the
        // browser window is resized.
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        var badge = root.AddComponent<SpearBadge>();

        badge.group = root.AddComponent<CanvasGroup>();
        badge.group.alpha = 0.0f;

        // Nothing here is clickable; leaving raycasts on would eat clicks
        // meant for the pause menu underneath.
        badge.group.blocksRaycasts = false;
        badge.group.interactable = false;

        badge.slot = Rect(root.transform, "Slot", new Vector2(92.0f, 148.0f));
        badge.slot.anchorMin = new Vector2(1.0f, 1.0f);
        badge.slot.anchorMax = new Vector2(1.0f, 1.0f);
        badge.slot.pivot = new Vector2(1.0f, 1.0f);
        badge.slot.anchoredPosition = Corner;

        Fill(badge.slot, new Color(0.055f, 0.063f, 0.078f, 0.55f));

        // One graphic, not a stack of rectangles: SpearGraphic builds the
        // whole silhouette itself. Its profile is authored around a centre of
        // (0, 0) spanning roughly y -70..69, which is why it simply fills the
        // slot rather than being positioned.
        var spear = Rect(badge.slot, "Spear", new Vector2(92.0f, 148.0f));
        spear.anchorMin = new Vector2(0.5f, 0.5f);
        spear.anchorMax = new Vector2(0.5f, 0.5f);
        spear.pivot = new Vector2(0.5f, 0.5f);
        spear.anchoredPosition = Vector2.zero;

        // Added explicitly. Graphic's [RequireComponent(typeof(CanvasRenderer))]
        // is resolved from native type info, which a subclass written in C# and
        // attached at runtime does not inherit -- so without this the graphic
        // has nowhere to push its mesh and OnPopulateMesh is never called at
        // all. It fails silently: the object is active, it finds the canvas,
        // and it simply never draws.
        spear.gameObject.AddComponent<CanvasRenderer>();

        var graphic = spear.gameObject.AddComponent<SpearGraphic>();

        // SpearGraphic reads this as the accent and derives its blade shading
        // from it, so the badge is Ep1 red without knowing the colour itself.
        graphic.color = HUD.Accent;
        graphic.raycastTarget = false;

        return badge;
    }

    public void Show()
    {
        Play(Animate(0.0f, 1.0f, 0.86f, 1.0f, 0.0f, ShowTime));
    }

    public void Hide()
    {
        // Drifts up and grows slightly on the way out, so throwing the spear
        // reads as the slot emptying rather than the badge blinking off.
        Play(Animate(1.0f, 0.0f, 1.0f, 1.14f, 16.0f, HideTime));
    }

    private void Play(IEnumerator routine)
    {
        if (this.playing != null) StopCoroutine(this.playing);
        this.playing = StartCoroutine(routine);
    }

    private IEnumerator Animate(float fromAlpha, float toAlpha, float fromScale, float toScale,
        float rise, float seconds)
    {
        var home = Corner;

        for (var t = 0.0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            // Unscaled: pausing mid-animation should not leave the badge
            // frozen half faded.
            var k = Mathf.SmoothStep(0.0f, 1.0f, t / seconds);

            this.group.alpha = Mathf.Lerp(fromAlpha, toAlpha, k);
            this.slot.localScale = Vector3.one * Mathf.Lerp(fromScale, toScale, k);
            this.slot.anchoredPosition = home + new Vector2(0.0f, rise * k);

            yield return null;
        }

        this.group.alpha = toAlpha;
        this.slot.localScale = Vector3.one * toScale;
        this.slot.anchoredPosition = home;
        this.playing = null;
    }

    private static RectTransform Rect(Transform parent, string name, Vector2 size)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(parent, false);

        var rect = (RectTransform)holder.transform;
        rect.sizeDelta = size;
        return rect;
    }

    private static void Fill(Transform parent, Color colour)
    {
        var rect = Rect(parent, "Backing", Vector2.zero);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = rect.gameObject.AddComponent<Image>();
        image.color = colour;
        image.raycastTarget = false;
    }
}
