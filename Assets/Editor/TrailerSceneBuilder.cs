// COMP30019 - Graphics and Interaction

using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Ease = TrailerRig.Ease;

// Builds the staged Milestone 3 trailer shots as standalone scenes under
// Assets/Scenes/Trailer. Menu: Trailer > Build Staged Shots. They are
// deliberately left out of Build Settings. Each scene is driven by one
// TrailerRig; Trailer_Sequence plays them all in order.
public static partial class TrailerSceneBuilder
{
    private const string SceneDir = "Assets/Scenes/Trailer";
    private const string ArtDir = "Assets/Trailer";

    // Last pose/position written per object, so successive phases chain.
    private static readonly Dictionary<Transform, Quaternion> lastRot = new Dictionary<Transform, Quaternion>();
    private static readonly Dictionary<Transform, Vector3> lastPos = new Dictionary<Transform, Vector3>();
    private static readonly Dictionary<Transform, Vector3> lastEul = new Dictionary<Transform, Vector3>();

    [MenuItem("Trailer/Build Staged Shots")]
    public static void BuildAll()
    {
        Directory.CreateDirectory(SceneDir);
        Directory.CreateDirectory(ArtDir + "/Materials");
        Directory.CreateDirectory(ArtDir + "/Textures");

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).isDirty)
            {
                TrailerControl.Log("ABORT: open scene '" + SceneManager.GetSceneAt(i).name + "' has unsaved changes");
                return;
            }
        }

        BuildTerminated();
        BuildDesk();
        BuildHome();
        BuildAgamemnon();
        BuildMast();
        BuildDroneBurst();
        BuildPenWaiting();
        BuildIntroOffice();
        BuildIntroTrain();
        BuildIntroCasino();
        BuildIntroHouse();
        BuildSequence();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        TrailerControl.Log("BUILD OK v21");
    }

    // ---------------------------------------------------------------- Shot A

    private static void BuildAgamemnon()
    {
        Stage st = NewStage("Trailer_Agamemnon", new Color(0.045f, 0.055f, 0.085f), new Color(0.025f, 0.035f, 0.06f), 0.05f, new Color(0.01f, 0.012f, 0.02f));
        TrailerRig rig = st.rig;

        Material floor = Mat("A_Floor", new Color(0.03f, 0.035f, 0.045f), Color.black, 0.2f, 0.75f);
        Material steel = Mat("A_Steel", new Color(0.13f, 0.14f, 0.17f), Color.black, 0.85f, 0.6f);
        Material bronze = Mat("A_Bronze", new Color(0.55f, 0.34f, 0.14f), Color.black, 1.0f, 0.65f);
        Material plume = Mat("A_Plume", new Color(0.01f, 0.01f, 0.012f), Color.black, 0.0f, 0.2f);
        Material cyan = Mat("A_Cyan", new Color(0.1f, 0.2f, 0.25f), new Color(0.2f, 1.1f, 1.5f), 0.0f, 0.5f);
        Material screen = Mat("A_Screen", new Color(0.0f, 0.02f, 0.03f), new Color(0.0f, 0.12f, 0.18f), 0.0f, 0.9f);
        Material pillar = Mat("A_Pillar", new Color(0.04f, 0.045f, 0.06f), Color.black, 0.3f, 0.4f);

        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, 6), new Vector3(3, 1, 3), floor);
        for (int i = 0; i < 6; i++)
        {
            foreach (float x in new[] { -6.0f, 6.0f })
            {
                GameObject p = Prim("Pillar", PrimitiveType.Cube, null, new Vector3(x, 3, -3 + i * 4.5f), new Vector3(0.9f, 6, 0.9f), pillar);
                Prim("Strip", PrimitiveType.Cube, p.transform, new Vector3(x < 0 ? 0.5f : -0.5f, 0, 0), new Vector3(0.03f, 0.9f, 0.1f), cyan);
            }
        }

        GameObject leo = MakeLeo(Vector3.zero, 0.0f);
        ArmsDown(rig, leo);

        // The "king": a robot whose whole face is the letters AI.
        GameObject robot = new GameObject("Agamemnon_AI");
        robot.transform.position = new Vector3(0, 0, 6.5f);
        robot.transform.localScale = Vector3.one * 1.3f;
        Transform r = robot.transform;
        Prim("LegL", PrimitiveType.Cube, r, new Vector3(-0.28f, 0.6f, 0), new Vector3(0.32f, 1.2f, 0.38f), steel);
        Prim("LegR", PrimitiveType.Cube, r, new Vector3(0.28f, 0.6f, 0), new Vector3(0.32f, 1.2f, 0.38f), steel);
        Prim("Pelvis", PrimitiveType.Cube, r, new Vector3(0, 1.25f, 0), new Vector3(0.85f, 0.3f, 0.5f), bronze);
        Prim("Torso", PrimitiveType.Cube, r, new Vector3(0, 1.9f, 0), new Vector3(1.0f, 1.0f, 0.58f), steel);
        Prim("ChestCore", PrimitiveType.Cube, r, new Vector3(0, 2.05f, 0.295f), new Vector3(0.5f, 0.07f, 0.02f), cyan);
        Prim("Breastplate", PrimitiveType.Cube, r, new Vector3(0, 1.75f, 0.3f), new Vector3(0.8f, 0.45f, 0.04f), bronze);
        Prim("PauldronL", PrimitiveType.Sphere, r, new Vector3(-0.7f, 2.3f, 0), new Vector3(0.5f, 0.45f, 0.5f), bronze);
        Prim("PauldronR", PrimitiveType.Sphere, r, new Vector3(0.7f, 2.3f, 0), new Vector3(0.5f, 0.45f, 0.5f), bronze);
        Prim("ArmL", PrimitiveType.Capsule, r, new Vector3(-0.76f, 1.7f, 0), new Vector3(0.18f, 0.55f, 0.18f), steel);
        Prim("ArmR", PrimitiveType.Capsule, r, new Vector3(0.76f, 1.7f, 0), new Vector3(0.18f, 0.55f, 0.18f), steel);
        Prim("Neck", PrimitiveType.Cylinder, r, new Vector3(0, 2.5f, 0), new Vector3(0.16f, 0.1f, 0.16f), steel);
        Transform head = Prim("Head", PrimitiveType.Cube, r, new Vector3(0, 2.88f, 0), new Vector3(0.58f, 0.62f, 0.62f), steel).transform;
        Prim("Screen", PrimitiveType.Cube, head, new Vector3(0, 0, 0.5f), new Vector3(0.82f, 0.68f, 0.03f), screen);
        Prim("Crest", PrimitiveType.Cube, r, new Vector3(0, 3.35f, -0.12f), new Vector3(0.12f, 0.6f, 1.0f), plume).transform.localRotation = Quaternion.Euler(-18, 0, 0);
        Prim("Crown", PrimitiveType.Cube, head, new Vector3(0, 0.52f, 0), new Vector3(1.05f, 0.1f, 1.0f), bronze);

        GameObject text = new GameObject("FaceAI");
        text.transform.SetParent(head, false);
        text.transform.localPosition = new Vector3(0, 0, 0.52f);
        text.transform.localRotation = Quaternion.Euler(0, 180, 0);
        text.transform.localScale = new Vector3(1.7f, 1.6f, 1.0f);
        TextMeshPro tmp = text.AddComponent<TextMeshPro>();
        tmp.text = "AI";
        tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Anton SDF.asset");
        tmp.fontSize = 4.2f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.65f, 0.97f, 1.0f);
        tmp.rectTransform.sizeDelta = new Vector2(1.0f, 0.5f);

        Light faceLight = AddLight("FaceGlow", LightType.Point, new Color(0.35f, 0.9f, 1.0f), 0.0f, new Vector3(0, 3.0f, 5.4f), 9.0f);
        Light rim = AddLight("RimBack", LightType.Spot, new Color(0.6f, 0.75f, 1.0f), 3.5f, new Vector3(0, 5.0f, 11.5f), 30.0f);
        rim.transform.rotation = Quaternion.LookRotation(new Vector3(0, 2.0f, 2.0f) - rim.transform.position);
        rim.spotAngle = 75.0f;
        AddLight("WarmKicker", LightType.Point, new Color(1.0f, 0.55f, 0.25f), 2.2f, new Vector3(-3.2f, 1.6f, 1.2f), 8.0f);
        Light fill = AddLight("CoolFill", LightType.Directional, new Color(0.55f, 0.65f, 0.9f), 0.45f, Vector3.zero, 0);
        fill.transform.rotation = Quaternion.Euler(28, 25, 0);

        // Turn (ease-out), brass hit, then Leo kneels.
        rig.duration = 3.2f;
        MoveRot(rig, r, 0.35f, 1.35f, new Vector3(0, 180, 0), Ease.Out);
        rig.hits.Add(new TrailerRig.Hit { t = 1.35f, amp = 0.035f });
        rig.lights.Add(new TrailerRig.LightAnim { light = faceLight, t0 = 1.0f, t1 = 1.4f, intA = 0, intB = 5.0f, flickerAmp = 0.06f });
        Kneel(rig, leo, 1.3f, 1.95f);

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 3.2f,
            posA = new Vector3(0.8f, 1.5f, -2.8f), posB = new Vector3(0.75f, 1.52f, -2.5f),
            lookA = new Vector3(0.1f, 2.1f, 6.5f), lookB = new Vector3(0.0f, 2.85f, 6.5f),
            fovA = 40, fovB = 38, ease = Ease.Out, shake = 0.003f,
        });

        SaveStage(st);
    }

    // Leo drops to one knee, head bowed. World-space aims so the rig's local
    // bone axes don't matter.
    private static void Kneel(TrailerRig rig, GameObject leo, float t0, float t1)
    {
        Transform root = leo.transform;
        Vector3 fwd = root.forward, right = root.right, down = Vector3.down;
        Transform hips = Bone(root, "Hips"), torso = Bone(root, "Torso"), head = Bone(root, "Head");
        Transform ulR = Bone(root, "UpperLeg.R"), llR = Bone(root, "LowerLeg.R"), footR = Bone(root, "Foot.R");
        Transform ulL = Bone(root, "UpperLeg.L"), llL = Bone(root, "LowerLeg.L"), footL = Bone(root, "Foot.L");

        Quaternion qUlR = Aim(ulR, llR, (fwd * 0.95f + down * 0.25f).normalized);
        Quaternion qLlR = Aim(llR, footR, (down + fwd * -0.1f).normalized);
        Quaternion qUlL = Aim(ulL, llL, (down + fwd * -0.2f).normalized);
        Quaternion qLlL = Aim(llL, footL, (fwd * -1.0f + Vector3.up * 0.1f).normalized);
        Quaternion qTorso = Quaternion.AngleAxis(26, right) * torso.rotation;
        Quaternion qHead = Quaternion.AngleAxis(26 + 34, right) * head.rotation;

        float shin = Vector3.Distance(llR.position, footR.position);
        Vector3 h0 = hips.position;
        Vector3 h1 = new Vector3(h0.x, footR.position.y + shin + 0.04f, h0.z + 0.12f);
        MovePos(rig, hips, t0, t1, h1, Ease.InOut);

        Phase(rig, ulR, t0, t1, qUlR);
        Phase(rig, llR, t0, t1, qLlR);
        Phase(rig, ulL, t0, t1, qUlL);
        Phase(rig, llL, t0, t1, qLlL);
        Phase(rig, torso, t0 + 0.1f, t1 + 0.4f, qTorso);
        Phase(rig, head, t0 + 0.2f, t1 + 0.6f, qHead);
    }

    // ---------------------------------------------------------------- Shot B

    private static void BuildMast()
    {
        Stage st = NewStage("Trailer_Mast", new Color(0.03f, 0.03f, 0.05f), new Color(0.02f, 0.015f, 0.04f), 0.03f, new Color(0.01f, 0.008f, 0.02f));
        TrailerRig rig = st.rig;

        Material wood = Mat("B_Wood", new Color(0.22f, 0.14f, 0.08f), Color.black, 0.0f, 0.25f);
        Material rope = Mat("B_Rope", new Color(0.55f, 0.45f, 0.3f), Color.black, 0.0f, 0.1f);

        GameObject leo = MakeLeo(Vector3.zero, 180.0f);
        Transform root = leo.transform;
        Transform head = Bone(root, "Head");
        Vector3 hp = head.position;

        Prim("Mast", PrimitiveType.Cylinder, null, new Vector3(0, 3.0f, 0.38f), new Vector3(0.28f, 3.0f, 0.28f), wood);
        for (int i = 0; i < 3; i++)
        {
            GameObject rp = Prim("Rope" + i, PrimitiveType.Cylinder, null, new Vector3(hp.x, hp.y - 0.4f - i * 0.2f, hp.z - 0.1f), new Vector3(0.05f, 0.4f, 0.05f), rope);
            rp.transform.rotation = Quaternion.Euler(0, 0, 90);
        }

        // Arms hauled back around the mast, chest arched, head thrown up.
        Vector3 back = -root.forward, outward = root.right, down = Vector3.down;
        Transform torso = Bone(root, "Torso");
        Transform uaL = Bone(root, "UpperArm.L"), laL = Bone(root, "LowerArm.L"), wrL = Bone(root, "Wrist.L");
        Transform uaR = Bone(root, "UpperArm.R"), laR = Bone(root, "LowerArm.R"), wrR = Bone(root, "Wrist.R");
        Quaternion qTorso = Quaternion.AngleAxis(-14, root.right) * torso.rotation;

        Phase(rig, torso, -1f, -0.9f, qTorso);
        ArmPose(rig, uaL, laL, wrL, (-outward * 0.5f + down * 0.45f + back * 0.75f).normalized, (outward * 0.6f + down * 0.1f + back * 0.8f).normalized, -1f, -0.9f);
        ArmPose(rig, uaR, laR, wrR, (outward * 0.5f + down * 0.45f + back * 0.75f).normalized, (-outward * 0.6f + down * 0.1f + back * 0.8f).normalized, -1f, -0.9f);
        // Head thrown up, then juddering as the scream builds.
        foreach (var seg in new[] { (0.0f, 0.5f, -26f), (0.5f, 0.65f, -34f), (0.65f, 0.8f, -24f), (0.8f, 0.95f, -36f), (0.95f, 1.1f, -26f), (1.1f, 1.25f, -38f) })
        {
            Phase(rig, head, seg.Item1, seg.Item2, Quaternion.AngleAxis(seg.Item3 - 14, root.right) * head.rotation);
        }

        // Instagram Reels / TikTok style screens flying past on both sides.
        System.Random rnd = new System.Random(7);
        for (int i = 0; i < 18; i++)
        {
            Texture2D tex = CardTexture(i % 6);
            Material card = UnlitTex("B_Card" + (i % 6), tex);
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = "Card" + i;
            UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            q.GetComponent<MeshRenderer>().sharedMaterial = card;
            float side = i % 2 == 0 ? -1 : 1;
            float x = side * (0.55f + (float)rnd.NextDouble() * 1.5f);
            float y = hp.y - 0.5f + (float)rnd.NextDouble() * 1.4f;
            float zFar = 5.0f + (float)rnd.NextDouble() * 2.0f;
            float scale = 0.55f + (float)rnd.NextDouble() * 0.4f;
            q.transform.localScale = new Vector3(scale * 0.5625f, scale, 1);
            float t0 = 0.05f + i * 0.1f;
            float t1 = t0 + 0.7f + (float)rnd.NextDouble() * 0.7f;
            var m = new TrailerRig.Move
            {
                target = q.transform, t0 = t0, t1 = t1, pos = true, rot = true, hold = true, ease = Ease.In,
                posA = new Vector3(x * 0.6f, y + 0.2f, zFar), posB = new Vector3(x * 1.5f, y - 0.2f, -3.5f),
                eulA = new Vector3(0, side * 24, side * -12), eulB = new Vector3(0, side * 24, side * -12),
            };
            rig.moves.Add(m);
            rig.toggles.Add(new TrailerRig.Toggle { go = q, on = t0 - 0.001f, off = t1 + 0.001f });
        }

        Light mag = AddLight("Magenta", LightType.Point, new Color(1.0f, 0.15f, 0.65f), 1.1f, new Vector3(-1.2f, hp.y + 0.1f, hp.z - 0.8f), 6.0f);
        Light cy = AddLight("Cyan", LightType.Point, new Color(0.1f, 0.85f, 1.0f), 1.1f, new Vector3(1.2f, hp.y, hp.z - 0.9f), 6.0f);
        Light key = AddLight("Key", LightType.Spot, new Color(1.0f, 0.95f, 0.9f), 0.7f, new Vector3(0.3f, hp.y + 1.2f, hp.z - 2.0f), 8.0f);
        key.transform.rotation = Quaternion.LookRotation(hp - key.transform.position);
        key.spotAngle = 40;
        rig.lights.Add(new TrailerRig.LightAnim { light = mag, t0 = 0, t1 = 2.4f, intA = 1.1f, intB = 2.2f, flickerAmp = 0.4f, flickerFreq = 18, seed = 1 });
        rig.lights.Add(new TrailerRig.LightAnim { light = cy, t0 = 0, t1 = 2.4f, intA = 1.1f, intB = 2.2f, flickerAmp = 0.4f, flickerFreq = 15, seed = 5 });

        rig.duration = 2.4f;
        rig.hits.Add(new TrailerRig.Hit { t = 0.5f, amp = 0.012f });
        rig.hits.Add(new TrailerRig.Hit { t = 0.95f, amp = 0.02f });
        rig.hits.Add(new TrailerRig.Hit { t = 1.3f, amp = 0.03f });
        Vector3 look = new Vector3(hp.x, hp.y + 0.03f, hp.z);
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 2.2f,
            posA = new Vector3(0.2f, hp.y + 0.02f, hp.z - 1.3f), posB = new Vector3(0.05f, hp.y + 0.02f, hp.z - 1.05f),
            lookA = look, lookB = look,
            fovA = 30, fovB = 28, ease = Ease.Linear, shake = 0.006f,
        });

        // Hard cut to black at the scream's peak.
        rig.blackoutAt = 2.2f;
        ScaleTime(rig, 1.5f);

        SaveStage(st);
    }

    // --------------------------------------------------------- Drone burst

    // Eight readable cuts (~1 s each). Every cut holds on one clear subject
    // with a near-static camera.
    private static void BuildDroneBurst()
    {
        Stage st = NewStage("Trailer_DroneBurst", new Color(0.30f, 0.22f, 0.34f) * 0.6f, new Color(0.40f, 0.26f, 0.32f), 0.012f, new Color(0.25f, 0.15f, 0.22f));
        TrailerRig rig = st.rig;
        rig.duration = 9.6f;

        Material ground = Mat("C_Ground", new Color(0.06f, 0.05f, 0.07f), Color.black, 0.1f, 0.5f);
        Material block = Mat("C_Block", new Color(0.07f, 0.06f, 0.09f), Color.black, 0.1f, 0.3f);
        Material window = Mat("C_Window", new Color(0.3f, 0.2f, 0.1f), new Color(1.6f, 1.05f, 0.5f), 0.0f, 0.2f);

        Prim("Ground", PrimitiveType.Plane, null, new Vector3(0, 0, 20), new Vector3(8, 1, 8), ground);
        System.Random rnd = new System.Random(11);
        for (int i = 0; i < 46; i++)
        {
            float x = -45 + i * 2.0f + (float)rnd.NextDouble() * 1.5f;
            float h = 6 + (float)rnd.NextDouble() * 22;
            float w = 3 + (float)rnd.NextDouble() * 3;
            float z = 28 + (float)rnd.NextDouble() * 14;
            Prim("Block", PrimitiveType.Cube, null, new Vector3(x, h / 2, z), new Vector3(w, h, 4), block);
            int wins = 2 + rnd.Next(6);
            for (int k = 0; k < wins; k++)
            {
                Prim("Win", PrimitiveType.Quad, null,
                    new Vector3(x + ((float)rnd.NextDouble() - 0.5f) * (w - 1), 1 + (float)rnd.NextDouble() * (h - 2), z - 2.02f),
                    new Vector3(0.5f, 0.7f, 1), window);
            }
        }
        // Distant blocks to the sides so the side-on cuts have a skyline too.
        for (int i = 0; i < 14; i++)
        {
            float z = -10 + i * 5.0f;
            float h = 8 + (float)rnd.NextDouble() * 16;
            Prim("SideBlock", PrimitiveType.Cube, null, new Vector3(-26, h / 2, z), new Vector3(4, h, 4), block);
            Prim("SideBlockR", PrimitiveType.Cube, null, new Vector3(26, h / 2, z), new Vector3(4, h, 4), block);
        }
        for (int i = 0; i < 4; i++)
        {
            Prim("Cover", PrimitiveType.Cube, null, new Vector3(-6 + i * 4.0f, 0.6f, 6 + (i % 2) * 4), new Vector3(1.6f, 1.2f, 1.6f), block);
        }

        GameObject leo = MakeLeo(Vector3.zero, 0);
        ArmsDown(rig, leo);
        Transform lr = leo.transform;
        Vector3 headRest = Bone(lr, "Head").position;

        Light dusk = AddLight("Dusk", LightType.Directional, new Color(1.0f, 0.62f, 0.5f), 0.7f, Vector3.zero, 0);
        dusk.transform.rotation = Quaternion.Euler(14, 180, 0);
        dusk.shadows = LightShadows.Soft;
        AddLight("Moonfill", LightType.Point, new Color(0.5f, 0.55f, 1.0f), 1.0f, new Vector3(-3, 3.5f, -3), 14.0f);
        // Soft cool key on Leo so every cut can read him.
        Light key = AddLight("LeoKey", LightType.Spot, new Color(0.75f, 0.8f, 1.0f), 3.5f, new Vector3(2.5f, 4.0f, -3.0f), 14);
        key.transform.rotation = Quaternion.LookRotation(new Vector3(0, 1.2f, 0.5f) - key.transform.position);
        key.spotAngle = 60;

        // Cut starts.
        const float c1 = 0.0f, c2 = 1.0f, c3 = 2.2f, c4 = 3.2f, c5 = 4.3f, c6 = 5.5f, c7 = 7.0f, c8 = 8.2f;

        // 1. A drone's lens snaps on red.
        GameObject d1 = MakeDrone(rig, "D1_Lens", new Vector3(3.0f, 1.5f, 6.0f), 180);
        Light d1Light = AddLight("D1Red", LightType.Point, new Color(1, 0.12f, 0.08f), 0, d1.transform.position + new Vector3(0, -0.15f, -0.7f), 5.0f);
        rig.lights.Add(new TrailerRig.LightAnim { light = d1Light, t0 = 0.4f, t1 = 0.5f, intA = 0, intB = 5 });
        rig.glows.Add(new TrailerRig.Glow { renderer = LensRenderer(d1), t0 = 0.4f, t1 = 0.5f, a = new Color(0.02f, 0.0f, 0.0f), b = new Color(2.2f, 0.25f, 0.2f) });
        rig.hits.Add(new TrailerRig.Hit { t = 0.45f, amp = 0.01f });
        Vector3 lens1 = d1.transform.position + new Vector3(0, -0.144f, -0.564f);
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c1, t1 = c2,
            posA = lens1 + new Vector3(0.6f, 0.15f, -1.9f), posB = lens1 + new Vector3(0.55f, 0.13f, -1.8f),
            lookA = d1.transform.position, lookB = d1.transform.position, fovA = 30, fovB = 30, ease = Ease.Linear,
        });

        // 2. Leo's face, half in shadow, lit red from the side; he turns to look.
        Light redSide = AddLight("RedSide", LightType.Spot, new Color(1, 0.1f, 0.08f), 14, new Vector3(1.8f, headRest.y + 0.3f, 0.5f), 6);
        redSide.transform.rotation = Quaternion.LookRotation(headRest - redSide.transform.position);
        redSide.spotAngle = 50;
        rig.toggles.Add(new TrailerRig.Toggle { go = redSide.gameObject, on = c2 - 0.01f, off = c3 });
        Transform head = Bone(lr, "Head");
        Phase(rig, head, c2 + 0.15f, c2 + 0.9f, Quaternion.AngleAxis(48, Vector3.up) * head.rotation);
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c2, t1 = c3,
            posA = new Vector3(0.95f, headRest.y + 0.02f, 1.5f), posB = new Vector3(0.9f, headRest.y + 0.02f, 1.4f),
            lookA = headRest, lookB = headRest, fovA = 30, fovB = 29, ease = Ease.Linear,
        });

        // 3. A drone dives at Leo from the sky (low camera behind him).
        GameObject d2 = MakeDrone(rig, "D2_Dive", new Vector3(0.2f, 7.5f, 9), 180);
        MovePos(rig, d2.transform, c3 + 0.1f, c3 + 0.95f, new Vector3(0.0f, 1.3f, 1.6f), Ease.In);
        MoveRot(rig, d2.transform, c3 + 0.1f, c3 + 0.95f, new Vector3(20, 180, 0), Ease.In);
        rig.toggles.Add(new TrailerRig.Toggle { go = d2, on = c3 - 0.01f, off = c4 });
        rig.hits.Add(new TrailerRig.Hit { t = c3 + 0.95f, amp = 0.03f });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c3, t1 = c4,
            posA = new Vector3(0.7f, 0.5f, -1.8f), posB = new Vector3(0.7f, 0.5f, -1.8f),
            lookA = new Vector3(0, 2.0f, 4), lookB = new Vector3(0, 1.8f, 4), fovA = 55, fovB = 55, ease = Ease.Linear,
        });

        // 4. Leo's fist clenches.
        Transform uaR = Bone(lr, "UpperArm.R"), laR = Bone(lr, "LowerArm.R"), wrR = Bone(lr, "Wrist.R");
        Vector3 dU = (lr.forward * 0.35f + Vector3.down * 0.9f + lr.right * 0.1f).normalized;
        Vector3 dL = (lr.forward * 0.8f + Vector3.up * 0.55f).normalized;
        float lenU = Vector3.Distance(uaR.position, laR.position), lenL = Vector3.Distance(laR.position, wrR.position);
        Vector3 elbow = uaR.position + dU * lenU, fist = elbow + dL * lenL;
        ArmPose(rig, uaR, laR, wrR, dU, dL, c4 + 0.05f, c4 + 0.35f);
        List<TrailerRig.Pose> fingerPoses = new List<TrailerRig.Pose>();
        foreach (Transform fb in wrR.GetComponentsInChildren<Transform>())
        {
            if (fb == wrR) continue;
            string n = fb.name;
            bool finger = n.StartsWith("Index") || n.StartsWith("Middle") || n.StartsWith("Ring") || n.StartsWith("Pinky") || n.StartsWith("Thumb");
            if (!finger || n.EndsWith("_end")) continue;
            Quaternion restLocal = fb.localRotation;
            Vector3 axis = n.StartsWith("Thumb") ? new Vector3(0, 1, 0) : new Vector3(0, 0, 1);
            float curl = n.StartsWith("Thumb") ? 45 : 70;
            Quaternion curled = restLocal * Quaternion.AngleAxis(curl, axis);
            rig.poses.Add(new TrailerRig.Pose { bone = fb, local = true, t0 = c4 + 0.45f, t1 = c4 + 0.75f, rotA = restLocal, rotB = curled, ease = Ease.Out });
            fingerPoses.Add(new TrailerRig.Pose { bone = fb, local = true, hold = false, t0 = c5 + 0.05f, t1 = c5 + 0.2f, rotA = curled, rotB = restLocal });
        }
        rig.hits.Add(new TrailerRig.Hit { t = c4 + 0.5f, amp = 0.008f });
        Light fistLight = AddLight("FistRim", LightType.Spot, new Color(1, 0.15f, 0.1f), 9, fist + new Vector3(0.9f, 0.6f, 1.1f), 6);
        fistLight.transform.rotation = Quaternion.LookRotation(fist - fistLight.transform.position);
        fistLight.spotAngle = 60;
        rig.toggles.Add(new TrailerRig.Toggle { go = fistLight.gameObject, on = c4 - 0.01f, off = c5 });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c4, t1 = c5,
            posA = fist + new Vector3(0.7f, 0.25f, 1.5f), posB = fist + new Vector3(0.65f, 0.22f, 1.4f),
            lookA = fist + new Vector3(0, 0.05f, 0), lookB = fist + new Vector3(0, 0.05f, 0), fovA = 34, fovB = 33, ease = Ease.Linear,
        });

        // 5. Leo steps aside; a drone rips past (side-on so it reads).
        foreach (TrailerRig.Pose fp in fingerPoses) rig.poses.Add(fp);
        ArmPose(rig, uaR, laR, wrR, (Vector3.down + lr.right * 0.12f).normalized, (Vector3.down + lr.right * 0.05f + lr.forward * 0.12f).normalized, c5 + 0.05f, c5 + 0.25f);
        MovePos(rig, lr, c5 + 0.2f, c5 + 0.6f, new Vector3(0.9f, 0, 0), Ease.Out);
        GameObject d3 = MakeDrone(rig, "D3_Flyby", new Vector3(-0.2f, 1.3f, 9), 180);
        MovePos(rig, d3.transform, c5 + 0.45f, c5 + 1.1f, new Vector3(-0.2f, 1.3f, -5), Ease.Linear);
        rig.toggles.Add(new TrailerRig.Toggle { go = d3, on = c5 - 0.01f, off = c6 });
        rig.hits.Add(new TrailerRig.Hit { t = c5 + 0.7f, amp = 0.012f });
        rig.toggles.Add(new TrailerRig.Toggle { go = leo, on = 0, off = c8 });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c5, t1 = c6,
            posA = new Vector3(-3.4f, 1.5f, 0.8f), posB = new Vector3(-3.4f, 1.5f, 0.8f),
            lookA = new Vector3(0.3f, 1.2f, 0.8f), lookB = new Vector3(0.3f, 1.2f, 0.8f), fovA = 42, fovB = 42, ease = Ease.Linear,
        });

        // 6. The punch connects (clean side profile); shards fly.
        MovePos(rig, lr, c6 - 0.01f, c6, new Vector3(0, 0, 0), Ease.Linear);
        GameObject d4 = MakeDrone(rig, "D4_Punch", new Vector3(0, 1.3f, 1.55f), 180);
        Light d4Red = AddLight("D4Red", LightType.Point, new Color(1, 0.12f, 0.08f), 3.5f, d4.transform.position + new Vector3(0, 0, -0.5f), 4.5f);
        float hit6 = c6 + 0.85f;
        rig.toggles.Add(new TrailerRig.Toggle { go = d4, on = c6 - 0.01f, off = hit6 });
        rig.toggles.Add(new TrailerRig.Toggle { go = d4Red.gameObject, on = c6 - 0.01f, off = hit6 });
        ArmPose(rig, uaR, laR, wrR, (-lr.forward * 0.4f + Vector3.down * 0.8f).normalized, (-lr.forward * 0.9f + Vector3.up * 0.1f).normalized, c6 + 0.1f, c6 + 0.5f);
        ArmPose(rig, uaR, laR, wrR, (lr.forward * 0.95f + Vector3.down * 0.1f).normalized, lr.forward, c6 + 0.65f, hit6);
        rig.spawns.Add(new TrailerRig.Spawn { prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/DroneShatter.prefab"), pos = new Vector3(0, 1.3f, 1.4f), t = hit6, end = c7 });
        rig.hits.Add(new TrailerRig.Hit { t = hit6, amp = 0.03f });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c6, t1 = c7,
            posA = new Vector3(3.6f, 1.45f, 0.8f), posB = new Vector3(3.6f, 1.45f, 0.8f),
            lookA = new Vector3(0, 1.3f, 0.8f), lookB = new Vector3(0, 1.3f, 0.8f), fovA = 32, fovB = 32, ease = Ease.Linear,
        });

        // 7. Over-the-shoulder wide: ten drones rise against the skyline.
        for (int i = 0; i < 10; i++)
        {
            float x = -7.5f + i * 1.65f;
            float z = 8.5f + Mathf.Abs(x) * 0.3f + (i % 3) * 1.3f;
            GameObject d = MakeDrone(rig, "Swarm" + i, new Vector3(x, 0.4f, z), 180);
            MovePos(rig, d.transform, c7 + i * 0.03f, c7 + 0.95f, new Vector3(x, 3.0f + (i % 4) * 0.9f, z), Ease.Out);
            rig.toggles.Add(new TrailerRig.Toggle { go = d, on = c7 - 0.01f, off = c8 });
        }
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c7, t1 = c8,
            posA = new Vector3(0.7f, 1.9f, -1.6f), posB = new Vector3(0.7f, 1.9f, -1.6f),
            lookA = new Vector3(0, 3.0f, 10), lookB = new Vector3(0, 3.2f, 10), fovA = 55, fovB = 55, ease = Ease.Linear,
        });

        // 8. A drone fills the frame, its light flares, smash to black.
        GameObject d5 = MakeDrone(rig, "D5_Fill", new Vector3(0, 1.5f, 4.5f), 180);
        MovePos(rig, d5.transform, c8 + 0.1f, c8 + 0.95f, new Vector3(0, 1.5f, 1.25f), Ease.In);
        rig.toggles.Add(new TrailerRig.Toggle { go = d5, on = c8 - 0.01f, off = 99 });
        Light flare = AddLight("Flare", LightType.Point, new Color(1, 0.2f, 0.12f), 0, new Vector3(0, 1.4f, 1.0f), 9);
        rig.lights.Add(new TrailerRig.LightAnim { light = flare, t0 = c8 + 0.6f, t1 = c8 + 1.0f, intA = 0, intB = 16 });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = c8, t1 = 9.6f,
            posA = new Vector3(0, 1.5f, 0), posB = new Vector3(0, 1.5f, 0),
            lookA = new Vector3(0, 1.5f, 5), lookB = new Vector3(0, 1.5f, 5), fovA = 40, fovB = 40, ease = Ease.Linear, shake = 0.003f,
        });
        rig.hits.Add(new TrailerRig.Hit { t = c8 + 1.0f, amp = 0.08f });
        rig.blackoutAt = 9.3f;

        SaveStage(st);
    }

    private static GameObject MakeDrone(TrailerRig rig, string name, Vector3 pos, float yaw)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Drone.prefab");
        GameObject d = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        PrefabUtility.UnpackPrefabInstance(d, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        d.name = name;
        d.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        Strip(d);
        foreach (Transform t in d.GetComponentsInChildren<Transform>())
        {
            if (t.name.StartsWith("Rotor_")) rig.spinners.Add(t);
        }
        return d;
    }

    private static Renderer LensRenderer(GameObject drone)
    {
        foreach (Transform t in drone.GetComponentsInChildren<Transform>())
        {
            if (t.name == "Lens") return t.GetComponent<Renderer>();
        }
        return null;
    }

    // ---------------------------------------------------------------- helpers

    private class Stage
    {
        public Scene scene;
        public TrailerRig rig;
        public Camera cam;
        public string name;
    }

    private static Stage NewStage(string name, Color ambient, Color fog, float fogDensity, Color bg)
    {
        lastRot.Clear(); lastPos.Clear(); lastEul.Clear();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambient;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fog;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;

        GameObject cg = new GameObject("Trailer Camera");
        cg.tag = "MainCamera";
        Camera cam = cg.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bg;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 200;
        cam.allowHDR = true;
        cg.AddComponent<AudioListener>();
        cg.AddComponent<SimpleBloom>();

        GameObject rg = new GameObject("TrailerRig");
        TrailerRig rig = rg.AddComponent<TrailerRig>();
        rig.cam = cam;
        return new Stage { scene = scene, rig = rig, cam = cam, name = name };
    }

    private static void SaveStage(Stage st)
    {
        EditorSceneManager.SaveScene(st.scene, SceneDir + "/" + st.name + ".unity");
        TrailerControl.Log("saved " + st.name);
    }

    private static Material Mat(string name, Color c, Color emission, float metal, float smooth)
    {
        string path = ArtDir + "/Materials/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = Shader.Find("Standard");
        m.color = c;
        m.SetFloat("_Metallic", metal);
        m.SetFloat("_Glossiness", smooth);
        if (emission.maxColorComponent > 0.001f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material UnlitTex(string name, Texture2D tex)
    {
        string path = ArtDir + "/Materials/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Unlit/Texture"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = Shader.Find("Unlit/Texture");
        m.mainTexture = tex;
        EditorUtility.SetDirty(m);
        return m;
    }

    private static GameObject Prim(string name, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        if (mat != null) g.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return g;
    }

    private static Light AddLight(string name, LightType type, Color c, float intensity, Vector3 pos, float range)
    {
        GameObject g = new GameObject(name);
        g.transform.position = pos;
        Light l = g.AddComponent<Light>();
        l.type = type;
        l.color = c;
        l.intensity = intensity;
        if (type != LightType.Directional) l.range = range;
        l.shadows = LightShadows.None;
        return l;
    }

    private static GameObject MakeLeo(Vector3 pos, float yaw)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Leo.prefab");
        GameObject leo = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        PrefabUtility.UnpackPrefabInstance(leo, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        leo.name = "Leo";
        leo.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        Strip(leo);
        return leo;
    }

    // Removes gameplay behaviour so the rig owns the pose.
    private static void Strip(GameObject go)
    {
        for (int pass = 0; pass < 3; pass++)
        {
            foreach (MonoBehaviour mb in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb != null) UnityEngine.Object.DestroyImmediate(mb);
            }
        }
        foreach (Animator a in go.GetComponentsInChildren<Animator>(true)) UnityEngine.Object.DestroyImmediate(a);
        foreach (var a in go.GetComponentsInChildren<UnityEngine.AI.NavMeshAgent>(true)) UnityEngine.Object.DestroyImmediate(a);
        foreach (var a in go.GetComponentsInChildren<CharacterController>(true)) UnityEngine.Object.DestroyImmediate(a);
        foreach (var a in go.GetComponentsInChildren<Rigidbody>(true)) UnityEngine.Object.DestroyImmediate(a);
        foreach (var a in go.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(a);
        foreach (var a in go.GetComponentsInChildren<AudioSource>(true)) UnityEngine.Object.DestroyImmediate(a);
    }

    private static Transform Bone(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == name) return t;
        }
        throw new Exception("bone not found: " + name);
    }

    private static Quaternion Aim(Transform bone, Transform child, Vector3 dir)
    {
        return Quaternion.FromToRotation((child.position - bone.position).normalized, dir.normalized) * bone.rotation;
    }

    // Aims a whole arm (upper, lower, wrist) in world space; call parents first.
    private static void ArmPose(TrailerRig rig, Transform ua, Transform la, Transform wr, Vector3 dU, Vector3 dL, float t0, float t1)
    {
        Quaternion qU = Aim(ua, la, dU), qL = Aim(la, wr, dL);
        Quaternion qW = qL * Quaternion.Inverse(la.rotation) * wr.rotation;
        Phase(rig, ua, t0, t1, qU);
        Phase(rig, la, t0, t1, qL);
        Phase(rig, wr, t0, t1, qW);
    }

    // Leo's rest pose is a T-pose; put the arms down at his sides (instantly).
    private static void ArmsDown(TrailerRig rig, GameObject leo)
    {
        Transform r = leo.transform;
        foreach (string side in new[] { "L", "R" })
        {
            float sgn = side == "R" ? 1 : -1;
            Vector3 outward = r.right * sgn;
            ArmPose(rig, Bone(r, "UpperArm." + side), Bone(r, "LowerArm." + side), Bone(r, "Wrist." + side),
                (Vector3.down + outward * 0.12f).normalized, (Vector3.down + outward * 0.05f + r.forward * 0.12f).normalized, -1f, -0.99f);
        }
    }

    // Queues a rotation phase for a bone, chaining from the previous phase.
    // Call parents before children.
    private static void Phase(TrailerRig rig, Transform bone, float t0, float t1, Quaternion target)
    {
        bool first = !lastRot.ContainsKey(bone);
        Quaternion from = first ? bone.rotation : lastRot[bone];
        rig.poses.Add(new TrailerRig.Pose { bone = bone, t0 = t0, t1 = t1, rotA = from, rotB = target, hold = first });
        lastRot[bone] = target;
    }

    private static void MovePos(TrailerRig rig, Transform t, float t0, float t1, Vector3 target, Ease ease)
    {
        bool first = !lastPos.ContainsKey(t);
        Vector3 from = first ? t.position : lastPos[t];
        rig.moves.Add(new TrailerRig.Move { target = t, t0 = t0, t1 = t1, pos = true, hold = first, posA = from, posB = target, ease = ease });
        lastPos[t] = target;
    }

    private static void MoveRot(TrailerRig rig, Transform t, float t0, float t1, Vector3 targetEuler, Ease ease)
    {
        bool first = !lastEul.ContainsKey(t);
        Vector3 from = first ? t.eulerAngles : lastEul[t];
        rig.moves.Add(new TrailerRig.Move { target = t, t0 = t0, t1 = t1, rot = true, hold = first, eulA = from, eulB = targetEuler, ease = ease });
        lastEul[t] = targetEuler;
    }

    // ---------------------------------------------------- procedural reels

    private static Texture2D CardTexture(int seed)
    {
        string path = ArtDir + "/Textures/ReelCard" + seed + ".png";
        const int w = 180, h = 320;
        System.Random rnd = new System.Random(seed * 31 + 5);
        float h1 = (float)rnd.NextDouble(), h2 = (h1 + 0.25f + (float)rnd.NextDouble() * 0.3f) % 1.0f;
        Color top = Color.HSVToRGB(h1, 0.75f, 1.0f), bot = Color.HSVToRGB(h2, 0.85f, 0.45f);
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Color c = Color.Lerp(bot, top, (float)y / h);
                c *= 0.9f + 0.1f * Mathf.Sin(x * 0.07f + y * 0.03f + seed);
                px[y * w + x] = c;
            }
        }
        // Person silhouette
        Disc(px, w, h, 90, 205, 38, new Color(1, 1, 1, 0.28f));
        Disc(px, w, h, 90, 120, 62, new Color(1, 1, 1, 0.22f));
        // Right-hand like / comment / share column
        Disc(px, w, h, 156, 160, 13, new Color(1.0f, 0.2f, 0.35f, 1));
        Disc(px, w, h, 156, 118, 12, new Color(1, 1, 1, 0.95f));
        Disc(px, w, h, 156, 80, 12, new Color(1, 1, 1, 0.95f));
        // Caption bars, avatar, top tab
        Box(px, w, h, 14, 40, 112, 46, new Color(1, 1, 1, 0.9f));
        Box(px, w, h, 14, 28, 78, 33, new Color(1, 1, 1, 0.6f));
        Disc(px, w, h, 24, 66, 11, new Color(1, 1, 1, 1));
        Box(px, w, h, 14, 298, 62, 304, new Color(1, 1, 1, 0.95f));
        Box(px, w, h, 72, 298, 100, 304, new Color(1, 1, 1, 0.45f));
        Box(px, w, h, 0, 0, w, 4, new Color(1, 1, 1, 0.5f));

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void Disc(Color[] px, int w, int h, int cx, int cy, int r, Color c)
    {
        for (int y = Mathf.Max(0, cy - r); y < Mathf.Min(h, cy + r); y++)
        {
            for (int x = Mathf.Max(0, cx - r); x < Mathf.Min(w, cx + r); x++)
            {
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                {
                    px[y * w + x] = Color.Lerp(px[y * w + x], new Color(c.r, c.g, c.b, 1), c.a);
                }
            }
        }
    }

    private static void Box(Color[] px, int w, int h, int x0, int y0, int x1, int y1, Color c)
    {
        for (int y = y0; y < Mathf.Min(h, y1); y++)
        {
            for (int x = x0; x < Mathf.Min(w, x1); x++)
            {
                px[y * w + x] = Color.Lerp(px[y * w + x], new Color(c.r, c.g, c.b, 1), c.a);
            }
        }
    }
}

// Lets tooling drive the editor by dropping a command file in Temp/:
// "compile", "build", "stills|scenePath|outDir|label|t1,t2,...",
// "seq|outDir" (review stills of the whole sequence) or "record|framesDir"
// (every frame at 1080p60).
[InitializeOnLoad]
public static class TrailerControl
{
    private static readonly string Root = Directory.GetCurrentDirectory();
    private static readonly string CmdPath = Path.Combine(Root, "Temp/trailer_cmd.txt");
    private static readonly string LogPath = Path.Combine(Root, "Temp/trailer_log.txt");
    private static double next;

    static TrailerControl()
    {
        EditorApplication.update += Poll;
    }

    public static void Log(string msg)
    {
        File.AppendAllText(LogPath, DateTime.Now.ToString("HH:mm:ss") + " " + msg + "\n");
        Debug.Log("[Trailer] " + msg);
    }

    private static void Poll()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        next = EditorApplication.timeSinceStartup + 1.0;

        if (EditorApplication.isPlaying)
        {
            string recDir = SessionState.GetString("trailerRec", "");
            if (recDir != "")
            {
                TrailerSequencer rs = UnityEngine.Object.FindFirstObjectByType<TrailerSequencer>();
                if (rs == null) return;
                if (!SessionState.GetBool("trailerRecStarted", false))
                {
                    SessionState.SetBool("trailerRecStarted", true);
                    rs.StartRecording(recDir);
                    Log("recording started");
                }
                else if (rs.finished)
                {
                    SessionState.SetString("trailerRec", "");
                    SessionState.SetBool("trailerRecStarted", false);
                    Log("recording done frames=" + rs.framesWritten);
                    EditorApplication.isPlaying = false;
                }
                return;
            }

            string seqDir = SessionState.GetString("trailerSeq", "");
            if (seqDir != "")
            {
                TrailerSequencer seq = UnityEngine.Object.FindFirstObjectByType<TrailerSequencer>();
                if (seq == null) return;
                if (!SessionState.GetBool("trailerSeqStarted", false))
                {
                    SessionState.SetBool("trailerSeqStarted", true);
                    seq.CaptureEvery(seqDir, 1.5f);
                    Log("sequence capture started");
                }
                else if (seq.finished)
                {
                    SessionState.SetString("trailerSeq", "");
                    SessionState.SetBool("trailerSeqStarted", false);
                    Log("sequence done");
                    EditorApplication.isPlaying = false;
                }
                return;
            }

            string pending = SessionState.GetString("trailerStills", "");
            if (pending == "") return;
            TrailerRig rig = UnityEngine.Object.FindFirstObjectByType<TrailerRig>();
            if (rig == null) return;
            if (!SessionState.GetBool("trailerStillsStarted", false))
            {
                SessionState.SetBool("trailerStillsStarted", true);
                string[] a = pending.Split('|');
                List<float> ts = new List<float>();
                foreach (string s in a[3].Split(',')) ts.Add(float.Parse(s, System.Globalization.CultureInfo.InvariantCulture));
                rig.CaptureStills(a[1], a[2], ts.ToArray());
                Log("capturing " + a[2]);
            }
            else if (rig.stillsDone)
            {
                SessionState.SetString("trailerStills", "");
                SessionState.SetBool("trailerStillsStarted", false);
                Log("stills done");
                EditorApplication.isPlaying = false;
            }
            return;
        }

        if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!File.Exists(CmdPath)) return;
        string cmd = File.ReadAllText(CmdPath).Trim();
        File.Delete(CmdPath);
        Log("cmd: " + cmd);
        try
        {
            if (cmd == "compile")
            {
                AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
                UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
            }
            else if (cmd == "build")
            {
                TrailerSceneBuilder.BuildAll();
            }
            else if (cmd.StartsWith("record|"))
            {
                EditorSceneManager.OpenScene("Assets/Scenes/Trailer/Trailer_Sequence.unity");
                SessionState.SetString("trailerRec", cmd.Split('|')[1]);
                SessionState.SetBool("trailerRecStarted", false);
                EditorApplication.isPlaying = true;
            }
            else if (cmd.StartsWith("seq|"))
            {
                EditorSceneManager.OpenScene("Assets/Scenes/Trailer/Trailer_Sequence.unity");
                SessionState.SetString("trailerSeq", cmd.Split('|')[1]);
                SessionState.SetBool("trailerSeqStarted", false);
                EditorApplication.isPlaying = true;
            }
            else if (cmd.StartsWith("stills|"))
            {
                string[] a = cmd.Split('|');
                EditorSceneManager.OpenScene(a[1]);
                SessionState.SetString("trailerStills", a[1] + "|" + a[2] + "|" + a[3] + "|" + a[4]);
                SessionState.SetBool("trailerStillsStarted", false);
                EditorApplication.isPlaying = true;
            }
        }
        catch (Exception e)
        {
            Log("ERROR " + e);
        }
    }
}
