// COMP30019 - Graphics and Interaction
//
// Runtime UI factory shared by the casino minigames. The project has no 2D
// sprites, so every minigame is assembled from filled rects, circles and TMP
// labels, the same approach DiedScreen uses for its overlay.
//
// The circle and rounded-rect sprites are generated procedurally rather than
// fetched with Resources.GetBuiltinResource: the built-in UI skin lookup is
// unreliable in WebGL builds, and this project ships to the browser.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class MinigameUI
{
    // Casino palette, taken from CasinoSceneSetup so the minigames read as
    // part of the same room as the stations.
    public static readonly Color Accent  = new Color(0.54f, 0.31f, 0.82f);
    public static readonly Color Deep    = new Color(0.25f, 0.14f, 0.40f);
    public static readonly Color Mid     = new Color(0.30f, 0.18f, 0.48f);
    public static readonly Color Scrim   = new Color(0.04f, 0.02f, 0.07f, 0.86f);
    public static readonly Color Panel   = new Color(0.08f, 0.05f, 0.14f, 1.0f);
    public static readonly Color CardFace = new Color(0.93f, 0.93f, 0.96f);
    public static readonly Color Red     = new Color(0.80f, 0.20f, 0.28f);
    public static readonly Color Ink     = new Color(0.12f, 0.10f, 0.16f);
    public static readonly Color Success = new Color(0.95f, 0.95f, 1.00f);
    public static readonly Color Amber   = new Color(0.95f, 0.66f, 0.22f);
    public static readonly Color Text    = new Color(0.86f, 0.88f, 0.91f);

    public enum Shape { Rect, Rounded, Circle }

    private static Sprite circleSprite;
    private static Sprite roundedSprite;

    public static Image Box(Transform parent, string name, Vector2 size, Vector2 position,
        Color colour, Shape shape = Shape.Rounded)
    {
        var rect = Group(parent, name, size, position);

        var image = rect.gameObject.AddComponent<Image>();
        image.color = colour;
        image.raycastTarget = false;

        switch (shape)
        {
            case Shape.Circle:
                image.sprite = CircleSprite();
                break;
            case Shape.Rounded:
                image.sprite = RoundedSprite();
                image.type = Image.Type.Sliced;
                break;
        }

        return image;
    }

    // An empty, centre-anchored container. Children positioned relative to it
    // move, scale and hide with it.
    public static RectTransform Group(Transform parent, string name, Vector2 size, Vector2 position)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        var rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return rect;
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static TMP_Text Label(Transform parent, string name, string text, float fontSize,
        Vector2 position, Vector2 box, Color colour,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center,
        FontStyles style = FontStyles.Normal)
    {
        var rect = Group(parent, name, box, position);

        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.fontStyle = style;
        label.color = colour;
        label.alignment = alignment;
        label.raycastTarget = false;

        // Borrowed from the HUD so the minigames share the episode's typeface.
        if (HUD.Font != null) label.font = HUD.Font;

        return label;
    }

    private static Sprite CircleSprite()
    {
        if (circleSprite != null) return circleSprite;

        const int n = 128;
        var pixels = new Color32[n * n];
        var centre = (n - 1) * 0.5f;
        var radius = n * 0.5f - 1.0f;

        for (var y = 0; y < n; y++)
        {
            for (var x = 0; x < n; x++)
            {
                var d = Mathf.Sqrt((x - centre) * (x - centre) + (y - centre) * (y - centre)) - radius;
                var a = Mathf.Clamp01(0.5f - d);
                pixels[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255.0f));
            }
        }

        circleSprite = MakeSprite(pixels, n, Vector4.zero);
        return circleSprite;
    }

    private static Sprite RoundedSprite()
    {
        if (roundedSprite != null) return roundedSprite;

        const int n = 64;
        const float radius = 20.0f;
        var pixels = new Color32[n * n];
        var centre = (n - 1) * 0.5f;
        var half = centre - radius;

        for (var y = 0; y < n; y++)
        {
            for (var x = 0; x < n; x++)
            {
                // Signed distance to a rounded box.
                var qx = Mathf.Abs(x - centre) - half;
                var qy = Mathf.Abs(y - centre) - half;
                var outside = new Vector2(Mathf.Max(qx, 0.0f), Mathf.Max(qy, 0.0f)).magnitude;
                var d = outside + Mathf.Min(Mathf.Max(qx, qy), 0.0f) - radius;
                var a = Mathf.Clamp01(0.5f - d);
                pixels[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255.0f));
            }
        }

        roundedSprite = MakeSprite(pixels, n, new Vector4(24, 24, 24, 24));
        return roundedSprite;
    }

    private static Sprite MakeSprite(Color32[] pixels, int size, Vector4 border)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            // Survives scene loads; the statics above keep the reference alive.
            hideFlags = HideFlags.HideAndDontSave
        };
        texture.SetPixels32(pixels);
        texture.Apply();

        var sprite = Sprite.Create(texture, new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f), 100.0f, 0, SpriteMeshType.FullRect, border);
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }
}
