// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
//     Tools > Leossey > Build Ep2 Skyline
//
// Mythica below the viaduct.
//
// PLACED FROM THE CAMERA OUT, not from the world in. Ep2's camera sits at
// pitch 40 with a 60 degree vertical FOV, which puts the TOP of the screen
// ten degrees BELOW horizontal -- there is no sky in frame at any point, and
// nothing above track level survives past about z 20. An earlier attempt at a
// skyline put towers at x 26..74 reaching up to y 62 and none of it was ever
// visible. Measuring the frustum first gives the band that actually reads:
//
//     x  2 .. 35 sideways      y  +3 down to -60      z  5 .. 40 ahead
//
// So the city goes DOWNWARD. The train is on an elevated viaduct and the
// player looks over the edge of it, which is the one composition this camera
// is naturally good at.
//
// Four layers, each slower than the last, which is where the depth comes from:
//
//     viaduct edge and supports   12.0   right outside the window
//     near rooftops                7.5
//     mid blocks                   4.0
//     the sprawl floor             0.12  (UV scroll, one quad)
//
// Billboards run at 14, so every layer here is slower and the near signage
// still tears past fastest.
//
// Colour is the GDD palette: Ep2 cyan and cold white only. Amber is reserved
// for the house in Episode 4 and never appears here.
//
// Idempotent: clears its own previous output first.

using System.IO;
using UnityEditor;
using UnityEngine;

public static class TrainSkyline
{
    private const string RootName = "Skyline";

    private const float FromZ = -140.0f;
    private const float Span = 280.0f;
    private const float ToZ = FromZ + Span;

    private const string Dir = "Assets/Materials/Skyline";
    private const string FloorTexturePath = Dir + "/SprawlFloor.png";

    private static readonly Color Concrete = new Color(0.150f, 0.165f, 0.195f, 1.0f);
    private static readonly Color BlockNear = new Color(0.175f, 0.200f, 0.245f, 1.0f);
    private static readonly Color BlockMid = new Color(0.125f, 0.145f, 0.185f, 1.0f);
    private static readonly Color Cyan = new Color(0.247f, 0.878f, 0.910f, 1.0f);
    private static readonly Color Cold = new Color(0.700f, 0.820f, 0.950f, 1.0f);

    [MenuItem("Tools/Leossey/Build Ep2 Skyline")]
    public static void Build()
    {
        var existing = GameObject.Find(RootName);
        if (existing != null) Undo.DestroyObjectImmediate(existing);

        Directory.CreateDirectory(Dir);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build Ep2 Skyline");

        var concrete = Opaque("Structure", Concrete);
        var blockNear = Opaque("BlockNear", BlockNear);
        var blockMid = Opaque("BlockMid", BlockMid);
        var cyan = Emissive("LightCyan", Cyan);
        var cold = Emissive("LightCold", Cold);

        var random = new System.Random(30019);

        Viaduct(root, concrete, cyan);
        Rooftops(root, "Near", blockNear, new[] { cyan, cold }, random,
            7.0f, 16.0f, -6.0f, -15.0f, 7.5f, 17.0f);
        Rooftops(root, "Mid", blockMid, new[] { cold, cyan }, random,
            17.0f, 31.0f, -15.0f, -27.0f, 4.0f, 23.0f);
        Floor(root);

        AssetDatabase.SaveAssets();

        Debug.Log($"Ep2 skyline built below the viaduct. Materials are "
                  + $"{AssetDatabase.LoadAssetAtPath<Material>(Dir + "/LightCyan.mat").shader.name}. "
                  + "Save the scene to keep it.");
    }

    // The deck edge just outside the windows, and the legs dropping away under
    // it. This is the layer that actually says "we are up high" -- without the
    // supports plunging out of frame the city below just looks like a floor.
    private static void Viaduct(GameObject root, Material concrete, Material light)
    {
        var layer = Row(root, "Viaduct", 12.0f);

        for (var side = -1; side <= 1; side += 2)
        {
            var x = side * 2.85f;

            // Deck lip, in segments so the row can wrap as one piece.
            Box(layer.transform, $"Deck_{side}", concrete,
                new Vector3(x, -0.28f, FromZ + Span * 0.5f), new Vector3(1.9f, 0.5f, Span));

            Box(layer.transform, $"Rail_{side}", concrete,
                new Vector3(side * 3.7f, 0.35f, FromZ + Span * 0.5f), new Vector3(0.18f, 0.9f, Span));

            var index = 0;
            for (var z = FromZ; z < ToZ; z += 18.0f, index++)
            {
                // Legs. They run out of the bottom of frame, which is the point.
                Box(layer.transform, $"Leg_{side}_{index:00}", concrete,
                    new Vector3(side * 3.2f, -9.0f, z), new Vector3(0.7f, 18.0f, 0.7f));

                // A single lamp per bay, cyan, low and pointing nowhere -- it
                // is a marker along the deck rather than a light source.
                if (index % 2 == 0)
                {
                    Box(layer.transform, $"Lamp_{side}_{index:00}", light,
                        new Vector3(side * 3.7f, 0.95f, z), new Vector3(0.26f, 0.26f, 0.26f));
                }
            }
        }
    }

    private static void Rooftops(GameObject root, string name, Material body, Material[] lights,
        System.Random random, float nearX, float farX, float topHigh, float topLow,
        float speed, float spacing)
    {
        var layer = Row(root, name, speed);
        var index = 0;

        for (var side = -1; side <= 1; side += 2)
        {
            for (var z = FromZ; z < ToZ; z += spacing * (0.7f + (float)random.NextDouble() * 0.6f))
            {
                var x = side * Mathf.Lerp(nearX, farX, (float)random.NextDouble());
                var top = Mathf.Lerp(topHigh, topLow, (float)random.NextDouble());

                var width = Mathf.Lerp(6.0f, 13.0f, (float)random.NextDouble());
                var depth = Mathf.Lerp(6.0f, 13.0f, (float)random.NextDouble());

                // Tall enough to always run past the bottom of the frustum, so
                // no building ever shows the underside of its own foundation.
                var height = 40.0f;

                Box(layer.transform, $"{name}_{index:00}", body,
                    new Vector3(x, top - height * 0.5f, z), new Vector3(width, height, depth));

                // A lit strip along the roof edge facing the track. Roof edges
                // are what you actually see from above -- window bands on the
                // sides would be looking at the wrong face entirely.
                // Lit edges along BOTH sides of the roof plus a mast beacon.
                // The city has to read as a field of lights rather than as
                // dark shapes -- the scene lighting out here is almost nil, so
                // anything not emissive renders the same near-black as the
                // camera's clear colour and simply disappears.
                var light = lights[random.Next(lights.Length)];

                Box(layer.transform, $"{name}_{index:00}_EdgeA", light,
                    new Vector3(x - side * (width * 0.5f - 0.4f), top + 0.35f, z),
                    new Vector3(0.9f, 0.7f, depth * 0.9f));

                Box(layer.transform, $"{name}_{index:00}_EdgeB", light,
                    new Vector3(x + side * (width * 0.5f - 0.4f), top + 0.35f, z),
                    new Vector3(0.9f, 0.7f, depth * 0.9f));

                Box(layer.transform, $"{name}_{index:00}_Cross", light,
                    new Vector3(x, top + 0.35f, z + depth * 0.5f - 0.4f),
                    new Vector3(width * 0.9f, 0.7f, 0.9f));

                if (random.NextDouble() < 0.55)
                {
                    Box(layer.transform, $"{name}_{index:00}_Mast", body,
                        new Vector3(x, top + 2.2f, z), new Vector3(0.5f, 4.4f, 0.5f));

                    Box(layer.transform, $"{name}_{index:00}_Beacon", light,
                        new Vector3(x, top + 4.6f, z), new Vector3(1.1f, 1.1f, 1.1f));
                }

                index++;
            }
        }
    }

    // The sprawl: one quad, one texture, scrolled by UVs.
    private static void Floor(GameObject root)
    {
        var texture = SprawlTexture();

        var material = new Material(Shader.Find("Unlit/Texture")) { mainTexture = texture };
        material.mainTextureScale = new Vector2(3.0f, 12.0f);
        AssetDatabase.CreateAsset(material, Dir + "/SprawlFloor.mat");

        // A Plane, not a Quad: a Plane's normal always points up, whereas a
        // Quad has to be rotated into place and Unlit/Texture is single-sided,
        // so getting that rotation backwards gives an invisible floor and no
        // hint as to why. A Plane is 10x10 units at scale 1.
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Sprawl";
        floor.transform.SetParent(root.transform, false);

        // Flat, well below the deck, and wide enough to fill the frustum out
        // to the horizontal limit at the furthest z the camera still reaches
        // (measured: x 64 at z 40, so 170 each way is ample).
        floor.transform.position = new Vector3(0.0f, -26.0f, 40.0f);
        floor.transform.localScale = new Vector3(34.0f, 1.0f, 42.0f);

        floor.GetComponent<MeshRenderer>().sharedMaterial = material;
        Object.DestroyImmediate(floor.GetComponent<Collider>());

        floor.AddComponent<SkylineFloor>();
        Undo.RegisterCreatedObjectUndo(floor, "Build Ep2 Skyline");
    }

    // Generated rather than imported: asset imports go through Ishan (GRA-57)
    // and the Assets folder has a 250 MB ceiling. This is 512x512 and tiles.
    private static Texture2D SprawlTexture()
    {
        const int size = 512;
        var random = new System.Random(52);
        var pixels = new Color32[size * size];

        var ground = new Color32(26, 32, 42, 255);
        for (var i = 0; i < pixels.Length; i++) pixels[i] = ground;

        // Street grid first, then blocks punched between the streets, so the
        // lit lines read as roads running under the buildings.
        for (var gx = 0; gx < size; gx += 64)
        {
            for (var y = 0; y < size; y++)
            {
                for (var w = 0; w < 4; w++)
                    pixels[y * size + (gx + w) % size] = new Color32(76, 148, 158, 255);
            }
        }

        for (var gy = 0; gy < size; gy += 64)
        {
            for (var x = 0; x < size; x++)
            {
                for (var w = 0; w < 4; w++)
                    pixels[((gy + w) % size) * size + x] = new Color32(76, 148, 158, 255);
            }
        }

        for (var by = 0; by < size; by += 64)
        {
            for (var bx = 0; bx < size; bx += 64)
            {
                var pad = 5 + random.Next(7);
                var shade = (byte)(34 + random.Next(26));
                var block = new Color32(shade, (byte)(shade + 3), (byte)(shade + 8), 255);

                for (var y = by + pad; y < by + 64 - pad; y++)
                {
                    for (var x = bx + pad; x < bx + 64 - pad; x++)
                    {
                        pixels[(y % size) * size + (x % size)] = block;
                    }
                }

                // A few lit rooftops per block.
                var lamps = 2 + random.Next(4);
                for (var k = 0; k < lamps; k++)
                {
                    var lx = bx + pad + random.Next(Mathf.Max(1, 64 - pad * 2 - 3));
                    var ly = by + pad + random.Next(Mathf.Max(1, 64 - pad * 2 - 3));
                    var warm = random.NextDouble() < 0.35;
                    var c = warm ? new Color32(190, 222, 248, 255) : new Color32(90, 232, 240, 255);

                    for (var y = ly; y < ly + 7; y++)
                    {
                        for (var x = lx; x < lx + 7; x++)
                        {
                            pixels[(y % size) * size + (x % size)] = c;
                        }
                    }
                }
            }
        }

        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        texture.Apply();

        File.WriteAllBytes(FloorTexturePath, texture.EncodeToPNG());
        AssetDatabase.ImportAsset(FloorTexturePath);

        var importer = AssetImporter.GetAtPath(FloorTexturePath) as TextureImporter;
        if (importer != null)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.anisoLevel = 8;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Texture2D>(FloorTexturePath);
    }

    private static GameObject Row(GameObject root, string name, float speed)
    {
        var row = new GameObject(name);
        row.transform.SetParent(root.transform, false);

        var scroller = row.AddComponent<SkylineScroller>();
        var serialised = new SerializedObject(scroller);
        serialised.FindProperty("speed").floatValue = speed;
        serialised.FindProperty("fromZ").floatValue = FromZ;
        serialised.FindProperty("span").floatValue = Span;
        serialised.ApplyModifiedPropertiesWithoutUndo();

        Undo.RegisterCreatedObjectUndo(row, "Build Ep2 Skyline");
        return row;
    }

    private static void Box(Transform parent, string name, Material material,
        Vector3 position, Vector3 scale)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = scale;
        box.GetComponent<MeshRenderer>().sharedMaterial = material;

        // Nothing out here is reachable, and every collider in the scene is one
        // more thing the player's interact scan has to sift through.
        Object.DestroyImmediate(box.GetComponent<Collider>());
    }

    // Create OR UPDATE. Returning an existing asset untouched meant every
    // retune after the first run was silently discarded -- the tool rebuilt
    // the geometry perfectly and then handed it the original materials.
    //
    // UNLIT, not Standard. Standard's emission is switched on by the _EMISSION
    // shader keyword, and setting that from an editor script does not survive
    // serialisation here: the saved assets came out with "m_ValidKeywords: []"
    // every time, with a perfectly good _EmissionColor that nothing ever read,
    // so not one of these lights has ever actually emitted. Unlit sidesteps it
    // entirely -- the colour set here IS the colour on screen, with no lighting
    // in the loop to go wrong. It is also the right call artistically: this is
    // a flat graphic backdrop seen at a glance, not a lit surface, and it costs
    // less to draw than Standard does.
    private static Material Fetch(string name, Color colour)
    {
        var path = $"{Dir}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null || material.shader == null || material.shader.name != "Unlit/Color")
        {
            material = new Material(Shader.Find("Unlit/Color"));

            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_Color", colour);
        material.enableInstancing = true;

        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material Opaque(string name, Color colour)
    {
        return Fetch(name, colour);
    }

    private static Material Emissive(string name, Color colour)
    {
        // Pushed past the source colour so the lights sit clearly above the
        // blocks they sit on, without needing a bloom pass.
        return Fetch(name, Color.Lerp(colour, Color.white, 0.35f));
    }

}
