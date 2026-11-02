// COMP30019 - Graphics and Interaction

using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Retints the menu's title/caption and gives every button rounded
// corners, a drop shadow and an outline instead of flat rectangles. The
// backdrop itself -- the actual look behind these -- is MenuCityscape's
// job; this only has to make the existing UI hold up over whatever that
// puts behind it.
public static class MenuLook
{
    private static readonly Color TitleColour = new Color(0.97f, 0.97f, 0.98f, 1.0f);

    // Cool neon cyan, matching the cityscape's own window/hologram colour,
    // rather than the warm amber the buttons shipped with -- amber reads
    // as paper-and-ink, cyan reads as the city's own light.
    private static readonly Color Accent = new Color(0.15f, 0.85f, 1.0f, 1.0f);
    private static readonly Color PanelFill = new Color(0.035f, 0.05f, 0.09f, 0.9f);
    private static readonly Color LabelColour = new Color(0.96f, 0.96f, 0.97f, 1.0f);

    public static void Install()
    {
        var canvas = MenuCanvas();
        if (canvas == null) return;

        AddTextBacking(canvas.transform.Find("MainMenu"));

        BrightenTitle(canvas.transform.Find("MainMenu/Title"));
        BrightenTitle(canvas.transform.Find("MainMenu/Caption"));
        BrightenTitle(canvas.transform.Find("SkipEpisodeMenu/Title"));
        BrightenTitle(canvas.transform.Find("MainMenu/Volume/MasterLabel"));
        BrightenTitle(canvas.transform.Find("MainMenu/Volume/MusicLabel"));
        BrightenTitle(canvas.transform.Find("MainMenu/Volume/SfxLabel"));

        // Quit is hidden on WebGL, so pull the volume row up into its spot.
        var quit = canvas.transform.Find("MainMenu/QUIT");
        var volume = canvas.transform.Find("MainMenu/Volume") as RectTransform;
        if (quit != null && volume != null && !quit.gameObject.activeSelf)
        {
            volume.anchoredPosition += new Vector2(0.0f, 120.0f);
        }

        StyleButton(canvas.transform.Find("MainMenu/Start Button"));
        StyleButton(canvas.transform.Find("MainMenu/SKIP TO EPISODE"));
        StyleButton(canvas.transform.Find("MainMenu/QUIT"));
        StyleButton(canvas.transform.Find("SkipEpisodeMenu/Episode 1"));
        StyleButton(canvas.transform.Find("SkipEpisodeMenu/Episode 2"));
        StyleButton(canvas.transform.Find("SkipEpisodeMenu/Episode 3"));
        StyleButton(canvas.transform.Find("SkipEpisodeMenu/Episode 4"));
        StyleButton(canvas.transform.Find("SkipEpisodeMenu/Back"));
    }

    // The menu's own canvas, found by its MainMenu panel. Not just the first
    // Canvas: the cutscene and story-card canvases outlive their scenes, so
    // after the ending one of those could be found first instead.
    public static Canvas MenuCanvas()
    {
        foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (canvas.transform.Find("MainMenu") != null) return canvas;
        }
        return null;
    }

    // The title and caption sit right in front of the skyline, which has
    // its own bright windows directly behind them -- a plain colour swap
    // isn't enough contrast on its own. A soft dark panel behind just that
    // text block (inserted as the first sibling, so it draws behind
    // everything else in the panel) guarantees it reads regardless of
    // what the city is doing back there.
    private static void AddTextBacking(Transform panel)
    {
        if (panel == null || panel.Find("TextBacking") != null) return;

        var holder = new GameObject("TextBacking", typeof(RectTransform));
        holder.transform.SetParent(panel, false);
        holder.transform.SetAsFirstSibling();

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0.0f, 270.0f);
        rect.sizeDelta = new Vector2(950.0f, 290.0f);

        var image = holder.AddComponent<Image>();
        image.color = new Color(0.02f, 0.025f, 0.035f, 0.55f);
        image.raycastTarget = false;
    }

    // The title/caption were set up dark-on-paper; against a dark backdrop
    // now they need to read light instead.
    //
    // Deliberately just colour, no outlineWidth/outlineColor: TMP_Text's
    // outline setters reach into the text's mesh/material state, which
    // isn't guaranteed ready this early regardless of Awake vs Start --
    // it threw a NullReferenceException from both, which aborted the rest
    // of GameFlow.Start() (including MenuCityscape.Install()) along with it.
    private static void BrightenTitle(Transform target)
    {
        if (target == null) return;

        var text = target.GetComponent<TMP_Text>();
        if (text == null) return;

        text.color = TitleColour;
    }

    private static Sprite roundedSprite;

    // Dark glass panels with a thin amber frame, rather than flat amber
    // blocks -- reads as UI floating over the skyline instead of a paper
    // button that happened to carry over.
    private static void StyleButton(Transform button)
    {
        // A hidden button (Quit on WebGL) would still leave its border
        // showing as a blank frame, since the border is a sibling.
        if (button == null || !button.gameObject.activeSelf) return;

        var image = button.GetComponent<Image>();
        if (image == null) return;

        if (roundedSprite == null) roundedSprite = RoundedRectSprite(64, 18);

        AddBorder(button);

        image.sprite = roundedSprite;
        image.type = Image.Type.Sliced;
        image.color = PanelFill;

        var label = button.GetComponentInChildren<TMP_Text>();
        if (label != null) label.color = LabelColour;

        // A soft drop shadow lifts the button off the backdrop.
        if (button.GetComponent<Shadow>() == null)
        {
            var shadow = button.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.0f, 0.0f, 0.0f, 0.55f);
            shadow.effectDistance = new Vector2(0.0f, -4.0f);
        }
    }

    // A slightly larger copy of the same rounded rect, in the accent
    // colour, inserted as the previous sibling so it peeks out from
    // behind the button as a frame -- a real border, which UI's own
    // Outline component doesn't draw well for a solid-fill Image.
    private static void AddBorder(Transform button)
    {
        if (button.Find("Border") != null) return;

        var buttonRect = (RectTransform)button;

        var holder = new GameObject("Border", typeof(RectTransform));
        holder.transform.SetParent(button.parent, false);
        holder.transform.SetSiblingIndex(button.GetSiblingIndex());

        var rect = (RectTransform)holder.transform;
        rect.anchorMin = buttonRect.anchorMin;
        rect.anchorMax = buttonRect.anchorMax;
        rect.pivot = buttonRect.pivot;
        rect.anchoredPosition = buttonRect.anchoredPosition;
        rect.sizeDelta = buttonRect.sizeDelta + new Vector2(6.0f, 6.0f);

        var image = holder.AddComponent<Image>();
        image.sprite = roundedSprite;
        image.type = Image.Type.Sliced;
        image.color = Accent;
        image.raycastTarget = false;
    }

    // A rounded-rectangle alpha mask, `size` square with `radius`-pixel
    // corners, built with that same radius as its 9-slice border so Image
    // .Type.Sliced keeps the corners fixed while the flat edges and centre
    // stretch to fit any button size.
    private static Sprite RoundedRectSprite(int size, int radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
        };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                tex.SetPixel(x, y, new Color(1.0f, 1.0f, 1.0f, RoundedAlpha(x, y, size, radius)));
            }
        }

        tex.Apply();

        float border = radius;
        return Sprite.Create(tex, new Rect(0.0f, 0.0f, size, size), new Vector2(0.5f, 0.5f), 100.0f,
            0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
    }

    // 1 inside the body and the rounded corners, soft-edged at the border
    // of the rounding radius, 0 outside it.
    private static float RoundedAlpha(int x, int y, int size, int radius)
    {
        float px = x + 0.5f;
        float py = y + 0.5f;

        float cx = Mathf.Clamp(px, radius, size - radius);
        float cy = Mathf.Clamp(py, radius, size - radius);

        float dist = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
        return Mathf.Clamp01(radius - dist + 0.5f);
    }
}
