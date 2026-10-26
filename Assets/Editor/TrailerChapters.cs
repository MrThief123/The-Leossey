// COMP30019 - Graphics and Interaction

using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using Ease = TrailerRig.Ease;

// Chapter introduction shots (office / train / casino / house) and the
// "Pen waiting" scene for the Milestone 3 trailer. Same rules as the other
// staged shots: one TrailerRig per scene, not in Build Settings, near-static
// cameras.
public static partial class TrailerSceneBuilder
{
    // -------------------------------------------------------------- helpers

    private static Mesh ConeMesh()
    {
        string path = ArtDir + "/Meshes/Cone.asset";
        Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (m != null) return m;
        Directory.CreateDirectory(ArtDir + "/Meshes");
        m = new Mesh();
        const int n = 28;
        Vector3[] v = new Vector3[n + 1];
        v[0] = Vector3.zero;
        for (int i = 0; i < n; i++)
        {
            float a = Mathf.PI * 2 * i / n;
            v[1 + i] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 1);
        }
        int[] tris = new int[n * 3];
        for (int i = 0; i < n; i++)
        {
            tris[i * 3] = 0;
            tris[i * 3 + 1] = 1 + i;
            tris[i * 3 + 2] = 1 + (i + 1) % n;
        }
        m.vertices = v;
        m.triangles = tris;
        m.RecalculateNormals();
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    private static Material SpriteMat(string name, Color c)
    {
        string path = ArtDir + "/Materials/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.color = c;
        EditorUtility.SetDirty(m);
        return m;
    }

    // Standard-shader material with the texture as both albedo and emission
    // (no extra shader to compile on first play).
    private static Material MatTex(string name, Texture2D tex, float emission)
    {
        Material m = Mat(name, Color.white, Color.black, 0, 0.2f);
        m.mainTexture = tex;
        m.EnableKeyword("_EMISSION");
        m.SetTexture("_EmissionMap", tex);
        m.SetColor("_EmissionColor", Color.white * emission);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(m);
        return m;
    }

    // A translucent light cone (apex at the pivot, pointing local +z).
    private static GameObject Cone(Transform parent, float radius, float length, Material mat)
    {
        GameObject g = new GameObject("Cone");
        g.transform.SetParent(parent, false);
        g.AddComponent<MeshFilter>().sharedMesh = ConeMesh();
        g.AddComponent<MeshRenderer>().sharedMaterial = mat;
        g.transform.localScale = new Vector3(radius, radius, length);
        return g;
    }

    // Thin spaced caps near the lower third, fading in and out; a child of the
    // camera so it stays on screen whatever the camera does.
    private static void ChapterTitle(Stage st, string numeral, string title, float t0, float t1)
    {
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Oswald Bold SDF.asset");
        TextMeshPro small = MakeText("ChapterNumeral", st.cam.transform, new Vector3(0, -0.075f, 1.0f), Vector3.zero, 4.5f, new Vector2(30, 2), Color.clear, TextAlignmentOptions.Center);
        TextMeshPro big = MakeText("ChapterTitle", st.cam.transform, new Vector3(0, -0.16f, 1.0f), Vector3.zero, 10.0f, new Vector2(30, 4), Color.clear, TextAlignmentOptions.Center);
        foreach (TextMeshPro t in new[] { small, big })
        {
            t.font = font;
            t.transform.localScale = Vector3.one * 0.1f;
            t.characterSpacing = 28;
        }
        small.text = "CHAPTER " + numeral;
        big.text = title;
        Color pale = new Color(0.93f, 0.96f, 1.0f);
        for (int k = 0; k <= 5; k++)
        {
            float a = k / 5.0f;
            Color c = new Color(pale.r, pale.g, pale.b, a);
            Key(st.rig, small, t0 + k * 0.07f, small.text, c);
            Key(st.rig, big, t0 + 0.2f + k * 0.07f, big.text, c);
            Color o = new Color(pale.r, pale.g, pale.b, 1 - a);
            Key(st.rig, small, t1 + k * 0.07f, small.text, o);
            Key(st.rig, big, t1 + k * 0.07f, big.text, o);
        }
    }

    // ------------------------------------------------------- Intro: Cyclops

    private static void BuildIntroOffice()
    {
        Stage st = NewStage("Trailer_IntroOffice", new Color(0.04f, 0.045f, 0.06f), new Color(0.05f, 0.03f, 0.04f), 0.03f, new Color(0.03f, 0.015f, 0.02f));
        TrailerRig rig = st.rig;
        rig.duration = 4.4f;

        Material floor = Mat("IO_Floor", new Color(0.06f, 0.065f, 0.075f), Color.black, 0.3f, 0.65f);
        Material wall = Mat("IO_Wall", new Color(0.09f, 0.1f, 0.12f), Color.black, 0.0f, 0.2f);
        Material strip = Mat("IO_Strip", new Color(0.3f, 0.02f, 0.02f), new Color(2.2f, 0.12f, 0.08f), 0, 0.3f);
        Material metal = Mat("IO_Metal", new Color(0.05f, 0.05f, 0.06f), Color.black, 0.9f, 0.5f);
        Material eye = Mat("IO_Eye", new Color(0.5f, 0.02f, 0.02f), new Color(3.5f, 0.15f, 0.1f), 0, 0.8f);
        Material mon = Mat("IO_Monitor", new Color(0, 0.02f, 0.03f), new Color(0.0f, 0.25f, 0.35f), 0, 0.3f);
        Material cone = SpriteMat("IO_Cone", new Color(1.0f, 0.08f, 0.05f, 0.07f));

        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, 10), new Vector3(0.7f, 1, 2.4f), floor);
        Prim("WallL", PrimitiveType.Cube, null, new Vector3(-3.8f, 1.6f, 10), new Vector3(0.2f, 3.2f, 26), wall);
        Prim("WallR", PrimitiveType.Cube, null, new Vector3(3.8f, 1.6f, 10), new Vector3(0.2f, 3.2f, 26), wall);
        Prim("Ceiling", PrimitiveType.Cube, null, new Vector3(0, 3.25f, 10), new Vector3(7.8f, 0.1f, 26), wall);
        Prim("EndWall", PrimitiveType.Cube, null, new Vector3(0, 1.6f, 23), new Vector3(7.8f, 3.2f, 0.2f), wall);

        // Dead cubicle rows with dim monitors, red emergency strips overhead.
        for (int i = 0; i < 6; i++)
        {
            float z = 3.0f + i * 3.0f;
            foreach (float x in new[] { -2.6f, 2.6f })
            {
                GameObject d = Prefab("Assets/VNB - Office Set/Prefabs/Office/desk_1.prefab", new Vector3(x, 0, z), x < 0 ? 90 : -90);
                float top = Bnd(d).max.y;
                Prim("Mon", PrimitiveType.Cube, null, new Vector3(x + (x < 0 ? -0.15f : 0.15f), top + 0.25f, z), new Vector3(0.05f, 0.35f, 0.55f), mon);
            }
            Prim("Strip", PrimitiveType.Cube, null, new Vector3(0, 3.15f, 2.0f + i * 3.4f), new Vector3(0.12f, 0.04f, 1.6f), strip);
            Light l = AddLight("Emergency" + i, LightType.Point, new Color(1, 0.12f, 0.08f), 0.7f, new Vector3(0, 2.9f, 2.0f + i * 3.4f), 6);
            rig.lights.Add(new TrailerRig.LightAnim { light = l, t0 = 0, t1 = rig.duration, intA = 0.7f, intB = 0.7f, flickerAmp = 0.5f, flickerFreq = 7 + i, seed = i * 3 });
        }

        // The Cyclops hub at the end of the corridor, its red gaze sweeping.
        GameObject pivot = new GameObject("CyclopsPivot");
        pivot.transform.position = new Vector3(0, 2.5f, 22.0f);
        Prim("Housing", PrimitiveType.Cube, pivot.transform, new Vector3(0, 0.05f, 0.35f), new Vector3(1.8f, 1.2f, 0.9f), metal);
        Prim("Eye", PrimitiveType.Sphere, pivot.transform, new Vector3(0, 0, 0.0f), new Vector3(0.65f, 0.65f, 0.65f), eye);
        Light gaze = AddLight("Gaze", LightType.Spot, new Color(1, 0.1f, 0.06f), 4, pivot.transform.position, 24);
        gaze.spotAngle = 28;
        gaze.transform.SetParent(pivot.transform, true);
        gaze.transform.localRotation = Quaternion.identity;
        Cone(pivot.transform, 2.6f, 17.0f, cone);
        MoveRot(rig, pivot.transform, 0.0f, rig.duration, new Vector3(13, 180 + 24, 0), Ease.InOut);
        lastEul[pivot.transform] = new Vector3(13, 180 + 24, 0);
        // starting orientation of the sweep
        rig.moves[rig.moves.Count - 1].eulA = new Vector3(13, 180 - 24, 0);

        // Leo in the foreground with his flashlight, back to us.
        GameObject leo = MakeLeo(new Vector3(-1.0f, 0, 1.4f), 0);
        ArmsDown(rig, leo);
        Light flash = AddLight("Flashlight", LightType.Spot, new Color(1.0f, 0.95f, 0.8f), 5, new Vector3(-0.8f, 1.05f, 1.9f), 9);
        flash.transform.rotation = Quaternion.Euler(4, 0, 0);
        flash.spotAngle = 38;
        AddLight("Cold", LightType.Directional, new Color(0.5f, 0.6f, 0.9f), 0.2f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(60, -20, 0);

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = rig.duration,
            posA = new Vector3(0.7f, 1.55f, -1.9f), posB = new Vector3(0.7f, 1.55f, -1.2f),
            lookA = new Vector3(0, 1.5f, 12), lookB = new Vector3(0, 1.5f, 12), fovA = 40, fovB = 40, ease = Ease.Linear,
        });
        ChapterTitle(st, "I", "THE CYCLOPS", 0.7f, 3.5f);
        SaveStage(st);
    }

    // --------------------------------------------------------- Intro: Sirens

    private static void BuildIntroTrain()
    {
        Stage st = NewStage("Trailer_IntroTrain", new Color(0.06f, 0.05f, 0.1f), new Color(0.12f, 0.06f, 0.16f), 0.012f, new Color(0.08f, 0.04f, 0.12f));
        TrailerRig rig = st.rig;
        rig.duration = 4.4f;

        Material ground = Mat("IT_Ground", new Color(0.05f, 0.05f, 0.07f), Color.black, 0.4f, 0.8f);
        Material rail = Mat("IT_Rail", new Color(0.3f, 0.3f, 0.34f), Color.black, 1.0f, 0.7f);
        Material body = Mat("IT_Body", new Color(0.12f, 0.12f, 0.16f), Color.black, 0.8f, 0.5f);
        Material win = Mat("IT_Window", new Color(0.3f, 0.35f, 0.5f), new Color(0.7f, 0.9f, 1.4f), 0, 0.3f);
        Material winP = Mat("IT_WindowPink", new Color(0.4f, 0.1f, 0.3f), new Color(1.6f, 0.3f, 1.0f), 0, 0.3f);
        Material stripe = Mat("IT_Stripe", new Color(0.4f, 0.05f, 0.25f), new Color(2.5f, 0.15f, 1.2f), 0, 0.3f);
        Material poleM = Mat("IT_Pole", new Color(0.08f, 0.08f, 0.1f), Color.black, 0.8f, 0.4f);
        Material blockM = Mat("IT_Block", new Color(0.06f, 0.05f, 0.09f), Color.black, 0.1f, 0.3f);
        Material neonC = Mat("IT_NeonCyan", new Color(0.02f, 0.2f, 0.3f), new Color(0.2f, 2.0f, 3.0f), 0, 0.2f);

        Prim("Ground", PrimitiveType.Plane, null, new Vector3(0, -0.02f, 8), new Vector3(8, 1, 4), ground);
        for (int r = 0; r < 2; r++) Prim("Rail", PrimitiveType.Cube, null, new Vector3(0, 0.1f, 0.1f + r * 1.4f), new Vector3(90, 0.12f, 0.1f), rail);
        for (int i = -22; i < 22; i++) Prim("Sleeper", PrimitiveType.Cube, null, new Vector3(i * 2.0f, 0.03f, 0.8f), new Vector3(0.3f, 0.06f, 2.2f), poleM);

        // Hologram billboards beyond the track, each a different "ad".
        System.Random rnd = new System.Random(21);
        for (int i = 0; i < 7; i++)
        {
            float x = -14 + i * 4.6f;
            float h = 6.5f + (float)rnd.NextDouble() * 2.5f;
            Prim("Pole", PrimitiveType.Cylinder, null, new Vector3(x, h / 2, 6.0f), new Vector3(0.25f, h / 2, 0.25f), poleM);
            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Quad);
            b.name = "Billboard" + i;
            Object.DestroyImmediate(b.GetComponent<Collider>());
            b.transform.position = new Vector3(x, h + 1.2f, 5.9f);
            b.transform.localScale = new Vector3(3.4f, 6.0f, 1);
            b.GetComponent<MeshRenderer>().sharedMaterial = MatTex("IT_Ad" + (i % 6), CardTexture(i % 6), 1.4f);
            Light l = AddLight("AdGlow" + i, LightType.Point, Color.HSVToRGB((i * 0.15f) % 1, 0.7f, 1), 2.2f, new Vector3(x, h + 1.2f, 4.0f), 9);
            rig.lights.Add(new TrailerRig.LightAnim { light = l, t0 = 0, t1 = rig.duration, intA = 2.2f, intB = 2.2f, flickerAmp = 0.35f, flickerFreq = 6, seed = i * 2 });
        }
        for (int i = 0; i < 36; i++)
        {
            float x = -70 + i * 4.0f + (float)rnd.NextDouble() * 2;
            float h = 10 + (float)rnd.NextDouble() * 30;
            Prim("Tower", PrimitiveType.Cube, null, new Vector3(x, h / 2, 26 + (float)rnd.NextDouble() * 14), new Vector3(3.5f, h, 4), blockM);
            Prim("Light", PrimitiveType.Quad, null, new Vector3(x, 3 + (float)rnd.NextDouble() * h * 0.7f, 23.9f), new Vector3(0.6f, 0.4f, 1), neonC);
        }

        // The train: three carriages that rush past the camera.
        GameObject train = new GameObject("Train");
        train.transform.position = new Vector3(-40, 0, 0);
        for (int c = 0; c < 3; c++)
        {
            float cx = c * 9.6f;
            Prim("Carriage", PrimitiveType.Cube, train.transform, new Vector3(cx, 1.95f, 0.8f), new Vector3(9.2f, 2.6f, 2.5f), body);
            Prim("Stripe", PrimitiveType.Cube, train.transform, new Vector3(cx, 0.95f, -0.46f), new Vector3(9.22f, 0.12f, 0.04f), stripe);
            for (int w = 0; w < 6; w++)
            {
                Prim("Window", PrimitiveType.Quad, train.transform, new Vector3(cx - 3.6f + w * 1.45f, 2.3f, -0.46f), new Vector3(1.0f, 0.75f, 1), (w + c) % 2 == 0 ? win : winP);
            }
        }
        MovePos(rig, train.transform, 0.0f, rig.duration, new Vector3(30, 0, 0), Ease.Linear);

        AddLight("Cold", LightType.Directional, new Color(0.5f, 0.55f, 0.9f), 0.35f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(40, 30, 0);
        AddLight("TrackGlow", LightType.Point, new Color(1.0f, 0.4f, 0.9f), 3.0f, new Vector3(0, 2.5f, -3.0f), 14);

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = rig.duration,
            posA = new Vector3(0, 1.0f, -13.0f), posB = new Vector3(0, 1.0f, -13.0f),
            lookA = new Vector3(0, 3.6f, 1.0f), lookB = new Vector3(0, 3.6f, 1.0f), fovA = 46, fovB = 46, ease = Ease.Linear, shake = 0.004f,
        });
        ChapterTitle(st, "II", "THE SIRENS", 0.8f, 3.7f);
        SaveStage(st);
    }

    // ---------------------------------------------------------- Intro: Lotus

    private static void BuildIntroCasino()
    {
        Stage st = NewStage("Trailer_IntroCasino", new Color(0.14f, 0.05f, 0.14f), new Color(0.3f, 0.09f, 0.26f), 0.045f, new Color(0.2f, 0.06f, 0.18f));
        TrailerRig rig = st.rig;
        rig.duration = 4.6f;

        Material floor = Mat("IC_Floor", new Color(0.05f, 0.02f, 0.06f), Color.black, 0.1f, 0.3f);
        Material gold = Mat("IC_Gold", new Color(0.4f, 0.28f, 0.08f), new Color(0.06f, 0.035f, 0.005f), 0.2f, 0.25f);
        Material petal = Mat("IC_Petal", new Color(0.7f, 0.1f, 0.4f), new Color(3.0f, 0.35f, 1.6f), 0, 0.5f);
        Material petalInner = Mat("IC_PetalInner", new Color(0.8f, 0.3f, 0.5f), new Color(3.4f, 1.0f, 1.9f), 0, 0.5f);
        Material orb = Mat("IC_Orb", new Color(1, 0.8f, 0.9f), new Color(3.5f, 2.5f, 3.0f), 0, 0.5f);
        Material holo = Mat("IC_Holo", new Color(0.05f, 0.25f, 0.35f), new Color(0.3f, 1.5f, 2.0f), 0, 0.2f);
        Material machine = Mat("IC_Machine", new Color(0.12f, 0.03f, 0.1f), Color.black, 0.8f, 0.6f);
        Material[] screens =
        {
            Mat("IC_ScreenGold", new Color(0.4f, 0.3f, 0.05f), new Color(3.0f, 2.0f, 0.3f), 0, 0.3f),
            Mat("IC_ScreenPink", new Color(0.4f, 0.05f, 0.25f), new Color(3.0f, 0.3f, 1.4f), 0, 0.3f),
            Mat("IC_ScreenCyan", new Color(0.05f, 0.3f, 0.4f), new Color(0.3f, 2.2f, 3.0f), 0, 0.3f),
        };
        Material felt = Mat("IC_Felt", new Color(0.03f, 0.2f, 0.12f), Color.black, 0, 0.3f);

        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, 0), new Vector3(3, 1, 3), floor);
        Prim("GoldRing", PrimitiveType.Cylinder, null, new Vector3(0, 0.02f, 0), new Vector3(7.0f, 0.02f, 7.0f), gold);
        Prim("Dais", PrimitiveType.Cylinder, null, new Vector3(0, 0.15f, 0), new Vector3(3.2f, 0.15f, 3.2f), gold);

        // The dais turns slowly: a giant neon lotus with the hologram host.
        GameObject set = new GameObject("Turntable");
        set.transform.position = new Vector3(0, 0.3f, 0);
        for (int ring = 0; ring < 2; ring++)
        {
            int count = ring == 0 ? 12 : 8;
            for (int i = 0; i < count; i++)
            {
                float a = 360.0f * i / count + ring * 15;
                GameObject p = Prim("Petal", PrimitiveType.Sphere, set.transform, Vector3.zero, new Vector3(0.45f - ring * 0.1f, 0.1f, 1.5f - ring * 0.4f), ring == 0 ? petal : petalInner);
                float r = ring == 0 ? 1.0f : 0.55f;
                p.transform.localPosition = Quaternion.Euler(0, a, 0) * new Vector3(0, 0.35f + ring * 0.3f, r);
                p.transform.localRotation = Quaternion.Euler(-(25 + ring * 25), a, 0);
            }
        }
        Prim("Orb", PrimitiveType.Sphere, set.transform, new Vector3(0, 0.9f, 0), new Vector3(0.45f, 0.45f, 0.45f), orb);
        MoveRot(rig, set.transform, 0, rig.duration, new Vector3(0, 40, 0), Ease.Linear);
        lastEul[set.transform] = new Vector3(0, 40, 0);
        rig.moves[rig.moves.Count - 1].eulA = Vector3.zero;

        // EVA: a hologram host standing in the lotus.
        string evaPath = "Assets/Art/Kenney/Characters/character-female-d.fbx";
        GameObject eva = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(evaPath));
        PrefabUtility.UnpackPrefabInstance(eva, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        Bounds eb = Bnd(eva);
        float es = 1.8f / eb.size.y;
        eva.transform.localScale = Vector3.one * es;
        eva.transform.position = new Vector3(0, 0.3f - eb.min.y * es + 0.9f, 0);
        eva.transform.rotation = Quaternion.Euler(0, 200, 0);
        foreach (Renderer r in eva.GetComponentsInChildren<Renderer>())
        {
            Material[] ms = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < ms.Length; i++) ms[i] = holo;
            r.sharedMaterials = ms;
        }
        Prim("HoloBase", PrimitiveType.Cylinder, null, new Vector3(0, 1.3f, 0), new Vector3(1.0f, 0.01f, 1.0f), holo);
        Prim("HoloBase2", PrimitiveType.Cylinder, null, new Vector3(0, 1.45f, 0), new Vector3(0.7f, 0.01f, 0.7f), holo);
        Light evaLight = AddLight("EvaGlow", LightType.Point, new Color(0.3f, 0.9f, 1.0f), 3.0f, new Vector3(0, 2.4f, 0.6f), 8);
        rig.lights.Add(new TrailerRig.LightAnim { light = evaLight, t0 = 0, t1 = rig.duration, intA = 3, intB = 3, flickerAmp = 0.3f, flickerFreq = 10 });

        // Slot machines and card tables ringing the dais.
        for (int i = 0; i < 9; i++)
        {
            if (i == 5) continue;
            float a = i * 40.0f - 20;
            Vector3 pos = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 6.0f);
            GameObject m = Prim("Slot", PrimitiveType.Cube, null, pos + Vector3.up * 1.0f, new Vector3(1.0f, 2.0f, 0.8f), machine);
            m.transform.rotation = Quaternion.Euler(0, a + 180, 0);
            Prim("Screen", PrimitiveType.Quad, m.transform, new Vector3(0, 0.15f, -0.52f), new Vector3(0.8f, 0.5f, 1), screens[i % 3]);
            Prim("Sign", PrimitiveType.Cube, m.transform, new Vector3(0, 0.46f, -0.2f), new Vector3(1.05f, 0.1f, 0.5f), screens[(i + 1) % 3]);
            Light l = AddLight("SlotLight" + i, LightType.Point, i % 3 == 0 ? new Color(1, 0.7f, 0.2f) : i % 3 == 1 ? new Color(1, 0.2f, 0.7f) : new Color(0.2f, 0.9f, 1), 1.4f, pos + new Vector3(0, 1.5f, 0) - m.transform.forward * 0.8f, 5);
            rig.lights.Add(new TrailerRig.LightAnim { light = l, t0 = 0, t1 = rig.duration, intA = 1.4f, intB = 1.4f, flickerAmp = 0.5f, flickerFreq = 9 + i, seed = i });
        }
        for (int i = 0; i < 3; i++)
        {
            float a = 10 + i * 60.0f;
            Vector3 pos = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 3.9f);
            Prim("Table", PrimitiveType.Cylinder, null, pos + Vector3.up * 0.45f, new Vector3(1.6f, 0.45f, 1.6f), felt);
            for (int c = 0; c < 5; c++) Prim("Chip", PrimitiveType.Cylinder, null, pos + new Vector3(0.3f * Mathf.Cos(c), 0.93f + (c % 2) * 0.03f, 0.3f * Mathf.Sin(c)), new Vector3(0.12f, 0.015f, 0.12f), gold);
        }

        AddLight("Fill", LightType.Directional, new Color(0.7f, 0.4f, 0.8f), 0.4f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(55, 20, 0);

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = rig.duration,
            posA = new Vector3(0, 3.4f, -8.0f), posB = new Vector3(0, 3.4f, -8.0f),
            lookA = new Vector3(0, -0.6f, 0), lookB = new Vector3(0, -0.6f, 0), fovA = 46, fovB = 46, ease = Ease.Linear,
        });
        ChapterTitle(st, "III", "THE LOTUS", 0.8f, 3.8f);
        SaveStage(st);
    }

    // --------------------------------------------------------- Intro: Suitors

    private static void BuildIntroHouse()
    {
        Stage st = NewStage("Trailer_IntroHouse", new Color(0.12f, 0.1f, 0.16f), new Color(0.1f, 0.1f, 0.18f), 0.018f, new Color(0.04f, 0.04f, 0.1f));
        TrailerRig rig = st.rig;
        rig.duration = 4.6f;

        Material road = Mat("IH_Road", new Color(0.04f, 0.045f, 0.07f), Color.black, 0.5f, 0.9f);
        Material grass = Mat("IH_Grass", new Color(0.04f, 0.08f, 0.06f), Color.black, 0, 0.2f);
        Material warm = Mat("IH_Warm", new Color(0.6f, 0.4f, 0.15f), new Color(3.0f, 1.8f, 0.6f), 0, 0.3f);
        Material dark = Mat("IH_Dark", new Color(0.01f, 0.01f, 0.015f), Color.black, 0, 0.1f);
        Material cone = SpriteMat("IH_Cone", new Color(0.7f, 0.85f, 1.0f, 0.05f));
        Material lamp = Mat("IH_Lamp", new Color(0.9f, 0.7f, 0.4f), new Color(3.0f, 2.0f, 0.8f), 0, 0.3f);

        Prim("Road", PrimitiveType.Plane, null, new Vector3(0, -0.02f, -3), new Vector3(5, 1, 1.4f), road);
        Prim("Lawn", PrimitiveType.Plane, null, new Vector3(0, 0, 8), new Vector3(5, 1, 1.4f), grass);

        // The house (Kenney suburban kit), sized to ~7 m wide, facing the camera.
        GameObject house = Prefab("Assets/Art/Kenney/Suburban/building-type-h.fbx", new Vector3(0, 0, 9.5f), 180);
        Bounds hb = Bnd(house);
        float hs = 7.0f / Mathf.Max(hb.size.x, hb.size.z);
        house.transform.localScale = Vector3.one * hs;
        hb = Bnd(house);
        house.transform.position += new Vector3(-hb.center.x, -hb.min.y, 0);
        hb = Bnd(house);
        TrailerControl.Log("house bounds " + hb.min + " " + hb.max);

        // Pen's window: a warm light with her silhouette waiting in it.
        float wx = hb.center.x + hb.size.x * 0.18f, wy = hb.min.y + 1.9f, wz = hb.min.z - 0.03f;
        Prim("WindowGlow", PrimitiveType.Quad, null, new Vector3(wx, wy, wz), new Vector3(1.4f, 1.1f, 1), warm);
        Prim("PenBody", PrimitiveType.Capsule, null, new Vector3(wx, wy - 0.35f, wz + 0.05f), new Vector3(0.45f, 0.5f, 0.2f), dark).transform.rotation = Quaternion.identity;
        Prim("PenHead", PrimitiveType.Sphere, null, new Vector3(wx, wy + 0.1f, wz + 0.05f), new Vector3(0.28f, 0.3f, 0.25f), dark);
        Light wl = AddLight("WindowLight", LightType.Spot, new Color(1.0f, 0.65f, 0.3f), 1.6f, new Vector3(wx, wy, wz - 0.4f), 9);
        wl.transform.rotation = Quaternion.Euler(25, 180, 0);
        wl.spotAngle = 90;
        AddLight("PorchLight", LightType.Point, new Color(1.0f, 0.65f, 0.3f), 0.9f, new Vector3(hb.center.x - hb.size.x * 0.2f, hb.min.y + 2.4f, hb.min.z - 0.7f), 6);
        TrailerControl.Log("window at " + new Vector3(wx, wy, wz));

        // Fence, street lamp.
        GameObject f0 = Prefab("Assets/Art/Kenney/Suburban/fence.fbx", new Vector3(0, 0, 4.8f), 0);
        Bounds fb = Bnd(f0);
        float fw = Mathf.Max(0.5f, fb.size.x);
        TrailerControl.Log("fence bounds " + fb.size);
        for (int i = -9; i <= 9; i++)
        {
            GameObject f = i == 0 ? f0 : Prefab("Assets/Art/Kenney/Suburban/fence.fbx", new Vector3(i * fw, 0, 4.8f), 0);
            f.transform.position = new Vector3(i * fw, 0, 4.8f);
        }
        Prim("LampPole", PrimitiveType.Cylinder, null, new Vector3(-4.5f, 2.2f, 3.5f), new Vector3(0.12f, 2.2f, 0.12f), dark);
        Prim("LampHead", PrimitiveType.Sphere, null, new Vector3(-4.5f, 4.5f, 3.5f), new Vector3(0.45f, 0.3f, 0.45f), lamp);
        AddLight("StreetLamp", LightType.Point, new Color(1.0f, 0.75f, 0.45f), 3.0f, new Vector3(-4.5f, 4.2f, 3.2f), 11);

        // Two drones sweeping searchlights down the street.
        for (int i = 0; i < 2; i++)
        {
            Vector3 dp = i == 0 ? new Vector3(-5, 5.2f, 12) : new Vector3(6, 6.0f, 16);
            GameObject d = MakeDrone(rig, "Patrol" + i, dp, 180);
            GameObject pivot = new GameObject("SweepPivot" + i);
            pivot.transform.position = dp + new Vector3(0, -0.2f, -0.4f);
            Light sp = AddLight("Search" + i, LightType.Spot, new Color(0.75f, 0.88f, 1.0f), 9, pivot.transform.position, 24);
            sp.spotAngle = 32;
            sp.transform.SetParent(pivot.transform, true);
            sp.transform.localRotation = Quaternion.identity;
            Cone(pivot.transform, 2.4f, 12.0f, cone);
            float yawA = i == 0 ? 195 : 165, yawB = i == 0 ? 165 : 195;
            rig.moves.Add(new TrailerRig.Move { target = pivot.transform, t0 = 0, t1 = rig.duration, rot = true, hold = true, eulA = new Vector3(48, yawA, 0), eulB = new Vector3(48, yawB, 0), ease = Ease.InOut });
            MovePos(rig, d.transform, 0, rig.duration, dp + new Vector3(i == 0 ? 1.5f : -1.5f, 0, 0), Ease.InOut);
            MovePos(rig, pivot.transform, 0, rig.duration, pivot.transform.position + new Vector3(i == 0 ? 1.5f : -1.5f, 0, 0), Ease.InOut);
        }

        // Rain.
        GameObject rain = new GameObject("Rain");
        rain.transform.position = new Vector3(0, 12, 6);
        rain.transform.rotation = Quaternion.Euler(90, 0, 0);
        ParticleSystem ps = rain.AddComponent<ParticleSystem>();
        var main = ps.main; main.startLifetime = 1.0f; main.startSpeed = 14; main.startSize = 0.01f; main.maxParticles = 5000; main.prewarm = true; main.loop = true;
        main.startColor = new Color(0.7f, 0.85f, 1.0f, 0.5f);
        var em = ps.emission; em.rateOverTime = 3000;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(30, 24, 0.1f);
        var psr = rain.GetComponent<ParticleSystemRenderer>();
        psr.renderMode = ParticleSystemRenderMode.Stretch; psr.lengthScale = 3;
        psr.sharedMaterial = SpriteMat("H_Rain", Color.white);

        AddLight("Moon", LightType.Directional, new Color(0.4f, 0.5f, 0.9f), 0.3f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(40, 20, 0);

        // Slow lateral track, no zoom.
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = rig.duration,
            posA = new Vector3(-1.2f, 2.2f, -1.0f), posB = new Vector3(1.0f, 2.2f, -1.0f),
            lookA = new Vector3(0, 0.9f, 9.5f), lookB = new Vector3(0.6f, 0.9f, 9.5f), fovA = 50, fovB = 50, ease = Ease.Linear,
        });
        ChapterTitle(st, "IV", "THE SUITORS", 0.8f, 3.8f);
        SaveStage(st);
    }

    // ------------------------------------------------------------ Pen waits

    // A "photo" of Leo: his own character model rendered close-up, head bowed,
    // with tears, desaturated and framed like a polaroid.
    private const float EyeUp = 0.075f;

    private static Texture2D LeoPhoto()
    {
        string path = ArtDir + "/Textures/LeoPhoto.png";
        const int w = 256, h = 320;
        bool fog = RenderSettings.fog;
        Color amb = RenderSettings.ambientLight;
        RenderSettings.fog = false;
        RenderSettings.ambientLight = new Color(0.6f, 0.58f, 0.58f);

        GameObject leo = MakeLeo(new Vector3(300, 0, 300), 180);
        Transform root = leo.transform;
        Transform head = Bone(root, "Head"), torso = Bone(root, "Torso");
        head.rotation = Quaternion.AngleAxis(14, root.right) * head.rotation;
        torso.rotation = Quaternion.AngleAxis(5, root.right) * torso.rotation;
        foreach (string side in new[] { "L", "R" })
        {
            Transform ua = Bone(root, "UpperArm." + side), la = Bone(root, "LowerArm." + side);
            ua.rotation = Aim(ua, la, (Vector3.down + root.right * (side == "R" ? 0.1f : -0.1f)).normalized);
        }
        Vector3 hp = head.position;

        GameObject cg = new GameObject("PhotoCam");
        Camera cam = cg.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.3f, 0.36f, 0.48f);
        cam.fieldOfView = 26;
        cam.nearClipPlane = 0.05f;
        cam.transform.position = hp + new Vector3(0, 0.1f, -1.4f);
        cam.transform.LookAt(hp + new Vector3(0, 0.0f, 0));
        GameObject l1 = new GameObject("PhotoKey");
        l1.transform.SetPositionAndRotation(hp, Quaternion.Euler(18, 20, 0));
        Light key = l1.AddComponent<Light>(); key.type = LightType.Directional; key.intensity = 1.3f; key.color = new Color(1, 0.95f, 0.9f);
        GameObject l2 = new GameObject("PhotoFill");
        l2.transform.SetPositionAndRotation(hp, Quaternion.Euler(10, -60, 0));
        Light fill = l2.AddComponent<Light>(); fill.type = LightType.Directional; fill.intensity = 0.5f; fill.color = new Color(0.6f, 0.7f, 1.0f);

        RenderTexture rt = RenderTexture.GetTemporary(w, h, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        RenderTexture.active = prev;
        Color[] px = tex.GetPixels();

        // Tears and worried brows, placed from where his eyes are.
        Vector3 fwd = root.forward;
        foreach (float sx in new[] { -1.0f, 1.0f })
        {
            Vector3 eye = hp + root.right * (0.05f * sx) + Vector3.up * EyeUp + fwd * 0.09f;
            Vector3 start = eye + Vector3.down * 0.018f + root.right * (0.012f * sx);
            Vector3 chin = start + Vector3.down * 0.075f + root.right * (0.012f * sx);
            Vector3 a = cam.WorldToScreenPoint(start), b = cam.WorldToScreenPoint(chin);
            // Worried brows: inner ends raised.
            Vector3 browIn = eye + Vector3.up * 0.058f - root.right * (0.025f * sx), browOut = eye + Vector3.up * 0.035f + root.right * (0.03f * sx);
            Vector3 bi = cam.WorldToScreenPoint(browIn), bo = cam.WorldToScreenPoint(browOut);
            Line(px, w, h, bi.x, bi.y, bo.x, bo.y, 4, new Color(0.07f, 0.06f, 0.08f));
            Color tear = new Color(0.55f, 0.8f, 1.0f);
            Line(px, w, h, a.x, a.y, b.x, b.y, 4, tear);
            Disc2(px, w, h, (int)b.x, (int)b.y, 5, tear);
            Line(px, w, h, a.x + 3 * sx, a.y - 3, b.x + 3 * sx, b.y + 18, 2, Color.white);
        }

        // Faded, slightly cool "old photo" grade, vignette and polaroid border.
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Color c = px[y * w + x];
                float g = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
                c = Color.Lerp(c, new Color(g, g, g), 0.25f);
                float dx = (x - w / 2f) / (w / 2f), dy = (y - h / 2f) / (h / 2f);
                c *= 1.0f - 0.3f * (dx * dx + dy * dy);
                c.a = 1;
                if (x < 8 || x > w - 9 || y > h - 9 || y < 6) c = new Color(0.95f, 0.93f, 0.88f);
                px[y * w + x] = c;
            }
        }

        cam.targetTexture = null;
        RenderTexture.ReleaseTemporary(rt);
        Object.DestroyImmediate(cg);
        Object.DestroyImmediate(l1);
        Object.DestroyImmediate(l2);
        Object.DestroyImmediate(leo);
        RenderSettings.fog = fog;
        RenderSettings.ambientLight = amb;

        tex.SetPixels(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void Disc2(Color[] px, int w, int h, int cx, int cy, int r, Color c)
    {
        for (int y = Mathf.Max(0, cy - r); y < Mathf.Min(h, cy + r); y++)
            for (int x = Mathf.Max(0, cx - r); x < Mathf.Min(w, cx + r); x++)
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r) px[y * w + x] = c;
    }

    private static void Line(Color[] px, int w, int h, float x0, float y0, float x1, float y1, float t, Color c)
    {
        int steps = (int)Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 2 + 1;
        for (int i = 0; i <= steps; i++)
        {
            float f = (float)i / steps;
            Disc2(px, w, h, (int)Mathf.Lerp(x0, x1, f), (int)Mathf.Lerp(y0, y1, f), (int)(t / 2) + 1, c);
        }
    }

    private static void BuildPenWaiting()
    {
        Stage st = NewStage("Trailer_PenWaiting", new Color(0.07f, 0.05f, 0.05f), new Color(0.06f, 0.08f, 0.14f), 0.014f, new Color(0.03f, 0.04f, 0.09f));
        TrailerRig rig = st.rig;
        rig.duration = 6.4f;

        Material wood = Mat("PW_Wood", new Color(0.28f, 0.17f, 0.1f), Color.black, 0, 0.45f);
        Material wall = Mat("PW_Wall", new Color(0.22f, 0.15f, 0.12f), Color.black, 0, 0.15f);
        Material cushion = Mat("PW_Cushion", new Color(0.4f, 0.1f, 0.1f), Color.black, 0, 0.2f);
        Material frame = Mat("PW_Frame", new Color(0.35f, 0.22f, 0.12f), Color.black, 0.3f, 0.5f);
        Material block = Mat("PW_Block", new Color(0.05f, 0.05f, 0.08f), Color.black, 0.1f, 0.3f);
        Material cup = Mat("PW_Cup", new Color(0.85f, 0.85f, 0.88f), Color.black, 0, 0.5f);
        Material lampM = Mat("PW_Lamp", new Color(0.9f, 0.7f, 0.4f), new Color(2.5f, 1.6f, 0.7f), 0, 0.3f);
        Material holoPanel = Mat("PW_HoloPanel", new Color(0.02f, 0.12f, 0.18f), new Color(0.05f, 0.25f, 0.35f), 0, 0.2f);
        Material[] neon =
        {
            Mat("PW_NeonPink", new Color(0.3f, 0.02f, 0.15f), new Color(3.0f, 0.2f, 1.2f), 0, 0.2f),
            Mat("PW_NeonCyan", new Color(0.02f, 0.2f, 0.3f), new Color(0.2f, 2.2f, 3.0f), 0, 0.2f),
            Mat("PW_NeonAmber", new Color(0.3f, 0.15f, 0.02f), new Color(3.0f, 1.5f, 0.3f), 0, 0.2f),
        };

        // Room with a wide window; wet neon city beyond.
        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, -0.5f), new Vector3(0.7f, 1, 0.7f), wood);
        Prim("Ceiling", PrimitiveType.Cube, null, new Vector3(0, 3.05f, 0), new Vector3(7, 0.1f, 7), wall);
        Prim("WallL", PrimitiveType.Cube, null, new Vector3(-3.5f, 1.5f, 0), new Vector3(0.2f, 3, 7), wall);
        Prim("WallR", PrimitiveType.Cube, null, new Vector3(3.5f, 1.5f, 0), new Vector3(0.2f, 3, 7), wall);
        Prim("WallBackL", PrimitiveType.Cube, null, new Vector3(-2.6f, 1.5f, 3.0f), new Vector3(1.8f, 3, 0.2f), wall);
        Prim("WallBackR", PrimitiveType.Cube, null, new Vector3(2.6f, 1.5f, 3.0f), new Vector3(1.8f, 3, 0.2f), wall);
        Prim("WallBackLow", PrimitiveType.Cube, null, new Vector3(0, 0.45f, 3.0f), new Vector3(3.4f, 0.9f, 0.2f), wall);
        Prim("WallBackHigh", PrimitiveType.Cube, null, new Vector3(0, 2.7f, 3.0f), new Vector3(3.4f, 0.6f, 0.2f), wall);
        Prim("Sill", PrimitiveType.Cube, null, new Vector3(0, 0.95f, 2.85f), new Vector3(3.5f, 0.07f, 0.4f), frame);
        Prim("SeatBench", PrimitiveType.Cube, null, new Vector3(0.5f, 0.25f, 2.3f), new Vector3(2.0f, 0.5f, 0.9f), cushion);

        Prim("Street", PrimitiveType.Plane, null, new Vector3(0, -0.5f, 16), new Vector3(4, 1, 2), block);
        System.Random rnd = new System.Random(5);
        for (int i = 0; i < 26; i++)
        {
            float x = -26 + i * 2.2f + (float)rnd.NextDouble();
            float hgt = 5 + (float)rnd.NextDouble() * 16;
            float z = 15 + (float)rnd.NextDouble() * 8;
            Prim("Block", PrimitiveType.Cube, null, new Vector3(x, hgt / 2 - 0.5f, z), new Vector3(3.2f, hgt, 3.5f), block);
            int n = 1 + rnd.Next(4);
            for (int k = 0; k < n; k++)
                Prim("Sign", PrimitiveType.Quad, null, new Vector3(x + ((float)rnd.NextDouble() - 0.5f) * 2, 1.0f + (float)rnd.NextDouble() * (hgt - 2), z - 1.78f),
                    new Vector3(0.6f + (float)rnd.NextDouble(), 0.4f + (float)rnd.NextDouble(), 1), neon[rnd.Next(3)]);
        }
        // Rain beyond the glass.
        GameObject rain = new GameObject("Rain");
        rain.transform.position = new Vector3(0, 10, 10);
        rain.transform.rotation = Quaternion.Euler(90, 0, 0);
        ParticleSystem ps = rain.AddComponent<ParticleSystem>();
        var main = ps.main; main.startLifetime = 1.0f; main.startSpeed = 14; main.startSize = 0.012f; main.maxParticles = 4000; main.prewarm = true; main.loop = true;
        main.startColor = new Color(0.7f, 0.85f, 1.0f, 0.5f);
        var em = ps.emission; em.rateOverTime = 2500;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(20, 14, 0.1f);
        var psr = rain.GetComponent<ParticleSystemRenderer>();
        psr.renderMode = ParticleSystemRenderMode.Stretch; psr.lengthScale = 3;
        psr.sharedMaterial = SpriteMat("H_Rain", Color.white);

        // Pen waits on the window seat, looking out at the street.
        string penPath = "Assets/Art/Kenney/Characters/character-female-d.fbx";
        GameObject pen = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(penPath));
        PrefabUtility.UnpackPrefabInstance(pen, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        pen.name = "Pen";
        AnimationClip clip = null;
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(penPath))
        {
            AnimationClip c = o as AnimationClip;
            if (c == null || c.name.StartsWith("__preview")) continue;
            if (c.name == "sit") clip = c;
            else if (clip == null && c.name == "idle") clip = c;
        }
        TrailerControl.Log("pen waiting clip " + (clip != null ? clip.name : "none"));
        var ctrl = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(ArtDir + "/PenWaiting.controller");
        ctrl.layers[0].stateMachine.AddState("Wait").motion = clip;
        Animator anim = pen.GetComponentInChildren<Animator>();
        if (anim == null) anim = pen.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        anim.applyRootMotion = false;
        Bounds pb = Bnd(pen);
        float ps2 = 1.65f / pb.size.y * 0.8f;
        pen.transform.localScale = Vector3.one * ps2;
        pen.transform.position = new Vector3(0.55f, 0.5f, 2.3f);
        pen.transform.rotation = Quaternion.Euler(0, 0, 0);

        // Small table with Leo's photo, a cold cup of tea, a lamp left on.
        Vector3 tp = new Vector3(-1.1f, 0, 2.35f);
        Prim("SideTable", PrimitiveType.Cylinder, null, tp + Vector3.up * 0.4f, new Vector3(0.7f, 0.4f, 0.7f), frame);
        Prim("Cup", PrimitiveType.Cylinder, null, tp + new Vector3(0.22f, 0.86f, -0.1f), new Vector3(0.1f, 0.06f, 0.1f), cup);
        Prim("LampBase", PrimitiveType.Cylinder, null, tp + new Vector3(-0.2f, 0.9f, 0.15f), new Vector3(0.1f, 0.1f, 0.1f), frame);
        Prim("LampShade", PrimitiveType.Sphere, null, tp + new Vector3(-0.2f, 1.2f, 0.15f), new Vector3(0.34f, 0.26f, 0.34f), lampM);
        Prim("PhotoFrame", PrimitiveType.Cube, null, tp + new Vector3(0.0f, 0.99f, -0.1f), new Vector3(0.36f, 0.44f, 0.03f), frame).transform.rotation = Quaternion.Euler(-12, 0, 0);
        GameObject photo = Prim("Photo", PrimitiveType.Quad, null, tp + new Vector3(0.0f, 0.995f, -0.118f), new Vector3(0.31f, 0.39f, 1), MatTex("PW_Photo", LeoPhoto(), 0.6f));
        photo.transform.rotation = Quaternion.Euler(-12, 0, 0);

        // Hologram messages from Pen to Leo, floating by the window.
        GameObject panel = Prim("MsgPanel", PrimitiveType.Quad, null, new Vector3(-0.7f, 2.0f, 2.55f), new Vector3(1.3f, 0.5f, 1), holoPanel);
        panel.transform.rotation = Quaternion.Euler(0, -50, 0);
        TextMeshPro msg = MakeText("Msg", panel.transform, new Vector3(0, 0, -0.01f), Vector3.zero, 4.0f, new Vector2(6.4f, 2.4f), new Color(0.6f, 1, 1), TextAlignmentOptions.Center);
        msg.transform.localScale = new Vector3(1.0f / 1.3f, 1.0f / 0.5f, 1) * 0.1f;
        msg.fontSize = 6.5f;
        msg.rectTransform.sizeDelta = new Vector2(11.0f, 4.5f);
        msg.text = "";
        Color cy = new Color(0.65f, 1.0f, 1.0f);
        Key(rig, msg, 0.0f, "", Color.clear);
        Key(rig, msg, 3.0f, "PEN: Leo? Are you safe?\nI'm still here.", cy);
        Key(rig, msg, 4.6f, "PEN: I left the light on\nfor you.", cy);
        AddLight("HoloGlow", LightType.Point, new Color(0.3f, 0.9f, 1.0f), 1.6f, new Vector3(1.6f, 1.7f, 2.0f), 4);

        // Lighting: warm lamp inside, cold neon and rain outside.
        Light lamp = AddLight("LampWarm", LightType.Point, new Color(1.0f, 0.65f, 0.35f), 2.2f, tp + new Vector3(-0.2f, 1.3f, 0.0f), 6);
        rig.lights.Add(new TrailerRig.LightAnim { light = lamp, t0 = 0, t1 = rig.duration, intA = 2.2f, intB = 2.2f, flickerAmp = 0.06f, flickerFreq = 3 });
        AddLight("RoomFill", LightType.Point, new Color(1.0f, 0.7f, 0.45f), 1.0f, new Vector3(0, 2.6f, 0.5f), 7);
        AddLight("NeonPink", LightType.Point, new Color(1.0f, 0.2f, 0.6f), 2.0f, new Vector3(1.0f, 1.8f, 5.5f), 8);
        AddLight("NeonCyan", LightType.Point, new Color(0.2f, 0.8f, 1.0f), 2.0f, new Vector3(-1.5f, 1.8f, 6.5f), 8);
        AddLight("Moon", LightType.Directional, new Color(0.35f, 0.5f, 0.9f), 0.3f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(35, 200, 0);

        // Shot 1: Leo's tear-streaked photo. Shot 2: Pen, waiting, at the window.
        Vector3 pc = tp + new Vector3(0.0f, 0.99f, -0.1f);
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 2.4f,
            posA = pc + new Vector3(0.1f, 0.08f, -0.85f), posB = pc + new Vector3(0.05f, 0.06f, -0.8f),
            lookA = pc, lookB = pc, fovA = 30, fovB = 30, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 2.4f, t1 = rig.duration,
            posA = new Vector3(3.3f, 1.4f, 0.1f), posB = new Vector3(3.25f, 1.4f, 0.15f),
            lookA = new Vector3(0.0f, 1.2f, 2.4f), lookB = new Vector3(0.0f, 1.2f, 2.4f), fovA = 44, fovB = 44, ease = Ease.Linear,
        });
        SaveStage(st);
    }
}
