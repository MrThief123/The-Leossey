// COMP30019 - Graphics and Interaction
// GRA-62: UI and HUD across the game

using UnityEngine;
using UnityEngine.UI;

// The spear drawn in Episode 1's inventory slot.
//
// This builds its own triangles rather than stacking UI Images. Images are
// axis-aligned quads, so a spear made of them can only ever be a pile of
// boxes -- no taper on the blade, no point that actually comes to a point.
// Overriding OnPopulateMesh lets the silhouette be any polygon we like, still
// costs one draw call, and needs no imported sprite (art goes through Ishan
// on GRA-57, and the Assets folder has a 250 MB ceiling).
//
// Each part is a strip of three columns -- left edge, centre, right edge --
// so vertex colours can run dark/bright/mid across the width. That fake
// side-light is what stops it reading as a flat cut-out at 92 px wide.
[RequireComponent(typeof(CanvasRenderer))]
public class SpearGraphic : MaskableGraphic
{
    // Concrete from the GDD palette (#3A3D42) for the haft, so the accent
    // colour is spent on the blade where it carries the episode's identity.
    private static readonly Color Haft = new Color(0.227f, 0.239f, 0.259f, 1.0f);

    // Every entry is (height, half-width): the outline of one part, read from
    // the bottom up. The mesh is mirrored about x = 0, so only half is listed.
    private static readonly Vector2[] Blade =
    {
        new Vector2(20.0f, 3.2f),
        new Vector2(23.0f, 5.6f),
        new Vector2(27.0f, 7.4f),
        new Vector2(32.0f, 8.4f),
        new Vector2(38.0f, 8.5f),
        new Vector2(45.0f, 7.8f),
        new Vector2(52.0f, 6.5f),
        new Vector2(58.0f, 5.0f),
        new Vector2(63.0f, 3.4f),
        new Vector2(67.0f, 1.8f),
        new Vector2(70.0f, 0.0f),
    };

    private static readonly Vector2[] Midrib =
    {
        new Vector2(21.0f, 1.3f),
        new Vector2(34.0f, 1.4f),
        new Vector2(48.0f, 1.1f),
        new Vector2(60.0f, 0.6f),
        new Vector2(68.0f, 0.0f),
    };

    private static readonly Vector2[] Ferrule =
    {
        new Vector2(10.0f, 4.4f),
        new Vector2(14.0f, 4.8f),
        new Vector2(20.0f, 3.4f),
    };

    private static readonly Vector2[] Shaft =
    {
        new Vector2(-61.0f, 2.6f),
        new Vector2(-30.0f, 2.9f),
        new Vector2(0.0f, 3.0f),
        new Vector2(12.0f, 3.1f),
    };

    private static readonly Vector2[] ButtCap =
    {
        new Vector2(-68.0f, 3.0f),
        new Vector2(-64.0f, 3.6f),
        new Vector2(-60.0f, 3.1f),
    };

    private static readonly Vector2[] GripLow =
    {
        new Vector2(-26.0f, 4.2f),
        new Vector2(-18.0f, 4.2f),
    };

    private static readonly Vector2[] GripHigh =
    {
        new Vector2(-12.0f, 4.2f),
        new Vector2(-4.0f, 4.2f),
    };

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        var accent = this.color;

        var haftDark = Scale(Haft, 0.60f);
        var haftLit = Color.Lerp(Haft, Color.white, 0.22f);
        var haftMid = Scale(Haft, 0.88f);

        // The wrapping is lighter than the shaft it sits on. Darker bands
        // read as gaps in the haft rather than something wound around it.
        var gripDark = Scale(Haft, 0.78f);
        var gripLit = Color.Lerp(Haft, Color.white, 0.38f);
        var gripMid = Scale(Haft, 1.05f);

        var buttDark = Scale(Haft, 0.42f);
        var buttLit = Scale(Haft, 0.72f);

        // Butt first, blade last: later strips are drawn over earlier ones,
        // and the blade should sit on top of the ferrule it socket into.
        Strip(vh, ButtCap, buttDark, buttLit, Scale(Haft, 0.55f));
        Strip(vh, Shaft, haftDark, haftLit, haftMid);
        Strip(vh, GripLow, gripDark, gripLit, gripMid);
        Strip(vh, GripHigh, gripDark, gripLit, gripMid);

        Strip(vh, Ferrule,
            Scale(Color.Lerp(accent, Haft, 0.45f), 0.65f),
            Color.Lerp(accent, Color.white, 0.30f),
            Scale(Color.Lerp(accent, Haft, 0.45f), 0.90f));

        Strip(vh, Blade,
            Scale(accent, 0.52f),
            Color.Lerp(accent, Color.white, 0.46f),
            Scale(accent, 0.80f));

        // A single bright sliver down the blade's spine. Cheap, and it is what
        // makes the blade read as two bevelled faces instead of one flat one.
        var rib = Color.Lerp(accent, Color.white, 0.60f);
        Strip(vh, Midrib, Scale(rib, 0.85f), rib, Scale(rib, 0.92f));
    }

    // Scales the colour's brightness without touching alpha -- multiplying a
    // Color by a float scales alpha too, which would quietly make every
    // shaded part semi-transparent.
    private static Color Scale(Color colour, float amount)
    {
        return new Color(colour.r * amount, colour.g * amount, colour.b * amount, colour.a);
    }

    // Turns a half-outline into a mirrored three-column triangle strip.
    private static void Strip(VertexHelper vh, Vector2[] profile, Color left, Color core, Color right)
    {
        var start = vh.currentVertCount;

        foreach (var point in profile)
        {
            var y = point.x;
            var halfWidth = point.y;

            // The UI's default material samples a plain white texture, so the
            // UVs only have to be in range -- the vertex colour does the work.
            vh.AddVert(new Vector3(-halfWidth, y, 0.0f), left, Vector2.zero);
            vh.AddVert(new Vector3(0.0f, y, 0.0f), core, Vector2.zero);
            vh.AddVert(new Vector3(halfWidth, y, 0.0f), right, Vector2.zero);
        }

        for (var i = 0; i + 1 < profile.Length; i++)
        {
            var lower = start + i * 3;
            var upper = lower + 3;

            // Left half, then right half. Where the profile closes to zero
            // width the two columns coincide and the triangles collapse,
            // which costs nothing and keeps the point genuinely sharp.
            vh.AddTriangle(lower, upper, upper + 1);
            vh.AddTriangle(lower, upper + 1, lower + 1);

            vh.AddTriangle(lower + 1, upper + 1, upper + 2);
            vh.AddTriangle(lower + 1, upper + 2, lower + 2);
        }
    }
}
