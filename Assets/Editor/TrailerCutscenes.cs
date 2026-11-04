// COMP30019 - Graphics and Interaction
// GRA-92: Cutscenes across the game

using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Ease = TrailerRig.Ease;

// The in-game cutscenes that weren't trailer shots: built the same way as
// the staged shots (one TrailerRig per scene, see TrailerSceneBuilder), with
// the same helpers. Menu: Trailer > Build Cutscenes. Only builds these
// scenes, so the trailer shots are never touched.
//
// The story text isn't in here -- IntroCutscene shows it as captions over
// the shot, so a shot's duration is roughly the time its lines take to read.
public static partial class TrailerSceneBuilder
{
    private const string PenPath = "Assets/Art/Kenney/Characters/character-female-d.fbx";

    [MenuItem("Trailer/Build Cutscenes")]
    public static void BuildCutscenes()
    {
        BuildEyeDown();
        BuildStation();
        BuildTrainArrival();
        BuildEvaTalk();
        BuildDroneOpening();
        BuildPenReveal();
        BuildBlackout();
        AddCutsceneMusic();
        AssetDatabase.SaveAssets();
        TrailerControl.Log("CUTSCENES OK");
    }

    // The first shot of each chapter's intro sets the music for the cutscene.
    // Chapters II-IV copy the opening's music settings from Trailer_Agamemnon
    // but only loop The Odyssey's opening chords (cut before the guitar comes
    // in), and the chapter's own song fades in when the episode loads. Chapter I's intro copies Ep1_Office's track instead, so the
    // opening hands straight over to it (MusicPlayer won't restart a song
    // that's already playing).
    [MenuItem("Trailer/Add Cutscene Music")]
    public static void AddCutsceneMusic()
    {
        string[,] pairs =
        {
            { "Ep1_Office", "Trailer_IntroOffice" },
            { "Trailer/Trailer_Agamemnon", "Trailer_Station" },
            { "Trailer/Trailer_Agamemnon", "Trailer_TrainArrival" },
            { "Trailer/Trailer_Agamemnon", "Trailer_IntroHouse" },
        };

        for (int i = 0; i < pairs.GetLength(0); i++)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + pairs[i, 0] + ".unity");
            var source = Object.FindFirstObjectByType<SceneMusic>();
            if (source == null)
            {
                Debug.LogWarning(pairs[i, 0] + " has no SceneMusic; skipped.");
                continue;
            }
            var from = new SerializedObject(source);
            Object track = from.FindProperty("track").objectReferenceValue;
            Object group = from.FindProperty("musicGroup").objectReferenceValue;
            float volume = from.FindProperty("volume").floatValue;
            if (pairs[i, 0] == "Trailer/Trailer_Agamemnon")
            {
                track = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/Cutscene_OdysseyChords.wav");
            }

            var scene = EditorSceneManager.OpenScene(SceneDir + "/" + pairs[i, 1] + ".unity");
            var music = Object.FindFirstObjectByType<SceneMusic>();
            if (music == null) music = new GameObject("Music").AddComponent<SceneMusic>();
            var to = new SerializedObject(music);
            to.FindProperty("track").objectReferenceValue = track;
            to.FindProperty("musicGroup").objectReferenceValue = group;
            to.FindProperty("volume").floatValue = volume;
            to.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene);
        }
    }

    // ------------------------------------------------------ Ep1: eye down

    // The spear sticks out of the dead camera; it sparks, sags and goes dark.
    // Then Leo, hurt, stumbles out of cover as the exit lights up green.
    private static void BuildEyeDown()
    {
        Stage st = NewStage("Trailer_EyeDown", new Color(0.04f, 0.045f, 0.06f), new Color(0.05f, 0.03f, 0.04f), 0.03f, new Color(0.03f, 0.015f, 0.02f));
        TrailerRig rig = st.rig;
        rig.duration = 5.0f;

        Material floor = Mat("IO_Floor", new Color(0.06f, 0.065f, 0.075f), Color.black, 0.3f, 0.65f);
        Material wall = Mat("IO_Wall", new Color(0.09f, 0.1f, 0.12f), Color.black, 0.0f, 0.2f);
        Material strip = Mat("CS_RedStrip", new Color(0.3f, 0.02f, 0.02f), new Color(2.2f, 0.12f, 0.08f), 0, 0.3f);
        Material metal = Mat("IO_Metal", new Color(0.05f, 0.05f, 0.06f), Color.black, 0.9f, 0.5f);
        Material eye = Mat("CS_DyingEye", new Color(0.5f, 0.02f, 0.02f), new Color(3.5f, 0.15f, 0.1f), 0, 0.8f);
        Material wood = Mat("CS_SpearWood", new Color(0.35f, 0.22f, 0.12f), Color.black, 0, 0.3f);
        Material steel = Mat("CS_SpearTip", new Color(0.6f, 0.6f, 0.65f), Color.black, 1.0f, 0.8f);
        Material spark = Mat("CS_Spark", new Color(1.0f, 0.6f, 0.2f), new Color(4.0f, 2.2f, 0.6f), 0, 0.5f);
        Material green = Mat("CS_ExitGreen", new Color(0.05f, 0.4f, 0.1f), new Color(0.3f, 3.0f, 0.6f), 0, 0.3f);
        Material cone = SpriteMat("IO_Cone", new Color(1.0f, 0.08f, 0.05f, 0.07f));

        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, 5), new Vector3(0.8f, 1, 1.6f), floor);
        Prim("WallL", PrimitiveType.Cube, null, new Vector3(-3.8f, 1.6f, 5), new Vector3(0.2f, 3.2f, 16), wall);
        Prim("WallR", PrimitiveType.Cube, null, new Vector3(3.8f, 1.6f, 5), new Vector3(0.2f, 3.2f, 16), wall);
        Prim("Ceiling", PrimitiveType.Cube, null, new Vector3(0, 3.25f, 5), new Vector3(7.8f, 0.1f, 16), wall);
        Prim("EndWall", PrimitiveType.Cube, null, new Vector3(0, 1.6f, 9.5f), new Vector3(7.8f, 3.2f, 0.2f), wall);
        Prim("BackWall", PrimitiveType.Cube, null, new Vector3(0, 1.6f, -3.0f), new Vector3(7.8f, 3.2f, 0.2f), wall);

        // Desks down both sides, the emergency strips that die with the eye.
        var emergency = new List<Light>();
        for (int i = 0; i < 3; i++)
        {
            float z = 1.0f + i * 3.0f;
            Prefab("Assets/VNB - Office Set/Prefabs/Office/desk_1.prefab", new Vector3(-2.6f, 0, z), 90);
            Prefab("Assets/VNB - Office Set/Prefabs/Office/desk_1.prefab", new Vector3(2.6f, 0, z), -90);
            GameObject s = Prim("Strip", PrimitiveType.Cube, null, new Vector3(0, 3.15f, z), new Vector3(0.12f, 0.04f, 1.6f), strip);
            rig.toggles.Add(new TrailerRig.Toggle { go = s, on = -1, off = 1.5f + i * 0.15f });
            Light l = AddLight("Emergency" + i, LightType.Point, new Color(1, 0.12f, 0.08f), 0.8f, new Vector3(0, 2.9f, z), 6);
            rig.lights.Add(new TrailerRig.LightAnim { light = l, t0 = 0, t1 = 1.5f + i * 0.15f, intA = 0.8f, intB = 0.0f, flickerAmp = 0.9f, flickerFreq = 14 + i, seed = i * 3 });
        }

        // The camera hub on the end wall, with the spear in its eye.
        GameObject pivot = new GameObject("CyclopsPivot");
        pivot.transform.SetPositionAndRotation(new Vector3(0, 2.5f, 8.8f), Quaternion.Euler(13, 180, 0));
        Prim("Housing", PrimitiveType.Cube, pivot.transform, new Vector3(0, 0.05f, 0.35f), new Vector3(1.8f, 1.2f, 0.9f), metal);
        GameObject eyeBall = Prim("Eye", PrimitiveType.Sphere, pivot.transform, Vector3.zero, new Vector3(0.65f, 0.65f, 0.65f), eye);
        GameObject spear = new GameObject("Spear");
        spear.transform.SetParent(pivot.transform, false);
        spear.transform.localPosition = new Vector3(0.05f, 0.02f, -0.75f);
        spear.transform.localRotation = Quaternion.Euler(84, 6, 0);
        Prim("Shaft", PrimitiveType.Cylinder, spear.transform, Vector3.zero, new Vector3(0.05f, 0.75f, 0.05f), wood);
        Prim("Tip", PrimitiveType.Capsule, spear.transform, new Vector3(0, 0.78f, 0), new Vector3(0.09f, 0.14f, 0.09f), steel);

        Light gaze = AddLight("Gaze", LightType.Spot, new Color(1, 0.1f, 0.06f), 4, pivot.transform.position, 20);
        gaze.spotAngle = 28;
        gaze.transform.SetParent(pivot.transform, true);
        gaze.transform.localRotation = Quaternion.identity;
        rig.lights.Add(new TrailerRig.LightAnim { light = gaze, t0 = 0.2f, t1 = 1.4f, intA = 4, intB = 0, flickerAmp = 0.9f, flickerFreq = 18 });
        GameObject beam = Cone(pivot.transform, 2.2f, 9.0f, cone);
        rig.toggles.Add(new TrailerRig.Toggle { go = beam, on = -1, off = 1.1f });
        rig.glows.Add(new TrailerRig.Glow { renderer = eyeBall.GetComponent<Renderer>(), t0 = 0.3f, t1 = 1.5f, a = new Color(3.5f, 0.15f, 0.1f), b = Color.black });

        // Sparks burst off the lens and fall.
        System.Random rnd = new System.Random(4);
        Vector3 lens = pivot.transform.TransformPoint(new Vector3(0, 0, -0.3f));
        for (int i = 0; i < 12; i++)
        {
            GameObject sp = Prim("Spark", PrimitiveType.Cube, null, lens, Vector3.one * 0.035f, spark);
            float t0 = 0.15f + (i % 4) * 0.25f;
            Vector3 dir = new Vector3((float)rnd.NextDouble() - 0.5f, (float)rnd.NextDouble() * 0.6f - 0.9f, -(float)rnd.NextDouble());
            MovePos(rig, sp.transform, t0, t0 + 0.7f, lens + dir * 1.6f, Ease.Out);
            rig.toggles.Add(new TrailerRig.Toggle { go = sp, on = t0, off = t0 + 0.7f });
        }
        Light flash = AddLight("SparkFlash", LightType.Point, new Color(1, 0.6f, 0.25f), 0, lens + new Vector3(0, 0, -0.4f), 5);
        rig.lights.Add(new TrailerRig.LightAnim { light = flash, t0 = 0.15f, t1 = 1.2f, intA = 3, intB = 0, flickerAmp = 1.0f, flickerFreq = 25 });

        // The hub sags on its mount as it dies.
        MoveRot(rig, pivot.transform, 1.3f, 2.0f, new Vector3(40, 180, -9), Ease.In);
        rig.hits.Add(new TrailerRig.Hit { t = 0.15f, amp = 0.015f });
        rig.hits.Add(new TrailerRig.Hit { t = 2.0f, amp = 0.02f });

        // The exit: a door on the right wall that lights green.
        GameObject door = Prim("ExitFrame", PrimitiveType.Cube, null, new Vector3(3.68f, 1.1f, 3.6f), new Vector3(0.05f, 2.2f, 1.2f), green);
        rig.toggles.Add(new TrailerRig.Toggle { go = door, on = 2.9f });
        Light exitLight = AddLight("ExitLight", LightType.Point, new Color(0.3f, 1.0f, 0.4f), 0, new Vector3(3.3f, 1.4f, 3.6f), 3.5f);
        rig.lights.Add(new TrailerRig.LightAnim { light = exitLight, t0 = 2.9f, t1 = 3.2f, intA = 0, intB = 1.5f });

        // Leo gets up from behind the desk and stumbles toward it, hurt.
        GameObject leo = MakeLeo(new Vector3(0.2f, 0, 0.8f), 0);
        ArmsDown(rig, leo);
        Hurt(rig, leo, 2.3f);
        Stumble(rig, leo, 2.5f, 4.9f, new Vector3(0.6f, 0, 3.0f), 4);
        Transform head = Bone(leo.transform, "Head");
        Phase(rig, head, 2.9f, 3.4f, Quaternion.AngleAxis(35, Vector3.up) * Quaternion.AngleAxis(-8, leo.transform.right) * head.rotation);

        Light key = AddLight("LeoKey", LightType.Spot, new Color(0.7f, 0.8f, 1.0f), 3.0f, new Vector3(-1.5f, 2.8f, 4.5f), 9);
        key.transform.rotation = Quaternion.LookRotation(new Vector3(0.4f, 1.2f, 2.0f) - key.transform.position);
        key.spotAngle = 55;
        AddLight("Cold", LightType.Directional, new Color(0.5f, 0.6f, 0.9f), 0.15f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(60, -20, 0);

        Vector3 hub = pivot.transform.position;
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 2.4f,
            posA = hub + new Vector3(-1.7f, -1.3f, -4.6f), posB = hub + new Vector3(-1.4f, -1.2f, -3.9f),
            lookA = hub + new Vector3(0, -0.2f, 0), lookB = hub + new Vector3(0, -0.4f, 0), fovA = 40, fovB = 38, ease = Ease.Out,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 2.4f, t1 = 5.0f,
            posA = new Vector3(1.6f, 1.1f, 5.6f), posB = new Vector3(1.5f, 1.15f, 5.2f),
            lookA = new Vector3(0.3f, 1.2f, 1.5f), lookB = new Vector3(0.6f, 1.3f, 2.8f), fovA = 44, fovB = 42, ease = Ease.InOut,
        });

        SaveStage(st);
    }

    // ---------------------------------------------------- Ep2: the station

    // Leo limps down a rainy platform, then the train pulls in and he boards.
    private static void BuildStation()
    {
        Stage st = NewStage("Trailer_Station", new Color(0.07f, 0.06f, 0.11f), new Color(0.12f, 0.07f, 0.17f), 0.014f, new Color(0.06f, 0.04f, 0.1f));
        TrailerRig rig = st.rig;
        rig.duration = 7.0f;

        StationSet(rig);

        // The train pulls in and stops with its middle door at x = 1.5. The
        // door panels ride along as its children until it has stopped; only
        // then do their own moves (world space, no hold) take over.
        Transform doorL, doorR;
        Vector3 stop = new Vector3(1.5f - 9.6f, 0, 6);
        Transform train = MakeTrain(new Vector3(-40, 0, 6), out doorL, out doorR);
        MovePos(rig, train, 2.6f, 4.7f, stop, Ease.Out);
        foreach (Transform door in new[] { doorL, doorR })
        {
            Vector3 shut = stop + door.localPosition;
            float dx = door == doorL ? -0.7f : 0.7f;
            rig.moves.Add(new TrailerRig.Move { target = door, t0 = 4.8f, t1 = 5.2f, pos = true, hold = false, posA = shut, posB = shut + new Vector3(dx, 0, 0), ease = Ease.Out });
        }

        // Leo limps along the platform (+x), then steps in through the door.
        GameObject leo = MakeLeo(new Vector3(-6.0f, 0.6f, 3.2f), 90);
        ArmsDown(rig, leo);
        Hurt(rig, leo, 0.0f);
        Stumble(rig, leo, 0.0f, 4.9f, new Vector3(1.5f, 0.6f, 3.2f), 9);
        MovePos(rig, leo.transform, 5.3f, 6.1f, new Vector3(1.5f, 0.6f, 5.4f), Ease.InOut);
        rig.toggles.Add(new TrailerRig.Toggle { go = leo, on = -1, off = 6.2f });

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 2.6f,
            posA = new Vector3(1.0f, 1.55f, 2.3f), posB = new Vector3(0.8f, 1.5f, 2.4f), follow = leo.transform,
            lookA = new Vector3(0, 1.2f, 0), lookB = new Vector3(0, 1.2f, 0), fovA = 38, fovB = 38, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 2.6f, t1 = 7.0f,
            posA = new Vector3(0.0f, 1.9f, -3.8f), posB = new Vector3(0.6f, 1.8f, -2.6f),
            lookA = new Vector3(-0.5f, 1.6f, 4.5f), lookB = new Vector3(1.2f, 1.5f, 4.5f), fovA = 50, fovB = 46, ease = Ease.InOut, shake = 0.002f,
        });

        SaveStage(st);
    }

    // ----------------------------------------------- Ep3: off the train

    // The train's stopped; Leo stumbles out and limps toward the casino
    // across the street as pink fog rolls in.
    private static void BuildTrainArrival()
    {
        Stage st = NewStage("Trailer_TrainArrival", new Color(0.1f, 0.05f, 0.11f), new Color(0.3f, 0.09f, 0.26f), 0.02f, new Color(0.12f, 0.04f, 0.12f));
        TrailerRig rig = st.rig;
        rig.duration = 6.2f;

        StationSet(rig);

        Transform doorL, doorR;
        MakeTrain(new Vector3(1.5f - 9.6f, 0, 6), out doorL, out doorR);
        doorL.localPosition += new Vector3(-0.7f, 0, 0);
        doorR.localPosition += new Vector3(0.7f, 0, 0);

        // The casino on the far side of the platform, facing the train.
        Material facade = Mat("CS_CasinoWall", new Color(0.08f, 0.03f, 0.08f), Color.black, 0.3f, 0.5f);
        Material gold = Mat("CS_Gold", new Color(0.5f, 0.35f, 0.1f), new Color(1.6f, 1.0f, 0.2f), 0.6f, 0.5f);
        Material pink = Mat("CS_Pink", new Color(0.6f, 0.1f, 0.4f), new Color(3.0f, 0.35f, 1.6f), 0, 0.5f);
        Material entry = Mat("CS_Entry", new Color(0.9f, 0.6f, 0.3f), new Color(3.0f, 1.8f, 0.8f), 0, 0.3f);
        Prim("Casino", PrimitiveType.Cube, null, new Vector3(1.5f, 6.0f, -14.0f), new Vector3(22, 12, 2), facade);
        Prim("Entry", PrimitiveType.Cube, null, new Vector3(1.5f, 1.7f, -12.95f), new Vector3(3.6f, 3.4f, 0.1f), entry);
        Prim("Canopy", PrimitiveType.Cube, null, new Vector3(1.5f, 3.6f, -12.4f), new Vector3(6.0f, 0.25f, 1.4f), gold);
        for (int i = 0; i < 2; i++) Prim("Trim", PrimitiveType.Cube, null, new Vector3(1.5f, 4.2f + i * 4.6f, -12.95f), new Vector3(20, 0.12f, 0.1f), pink);
        for (int i = 0; i < 10; i++)
        {
            float a = 360.0f * i / 10;
            GameObject p = Prim("Petal", PrimitiveType.Sphere, null, Vector3.zero, new Vector3(0.6f, 0.12f, 1.8f), pink);
            p.transform.position = new Vector3(1.5f, 9.6f, -12.8f) + Quaternion.Euler(0, 0, a) * new Vector3(0, 0.9f, 0);
            p.transform.rotation = Quaternion.Euler(0, 0, a) * Quaternion.Euler(90, 0, 0);
        }
        TextMeshPro sign = MakeText("Sign", null, new Vector3(1.5f, 6.2f, -12.9f), new Vector3(0, 180, 0), 30, new Vector2(20, 4), new Color(1.0f, 0.55f, 0.85f), TextAlignmentOptions.Center);
        sign.text = "CASINO";
        sign.characterSpacing = 30;
        Light signLight = AddLight("SignGlow", LightType.Point, new Color(1.0f, 0.3f, 0.75f), 4.0f, new Vector3(1.5f, 6.0f, -10.5f), 16);
        rig.lights.Add(new TrailerRig.LightAnim { light = signLight, t0 = 0, t1 = rig.duration, intA = 4, intB = 4, flickerAmp = 0.35f, flickerFreq = 7 });
        AddLight("EntryGlow", LightType.Point, new Color(1.0f, 0.7f, 0.4f), 3.0f, new Vector3(1.5f, 1.8f, -11.0f), 10);
        Prim("Street", PrimitiveType.Plane, null, new Vector3(1.5f, 0.0f, -10), new Vector3(3, 1, 1), Mat("CS_WetStreet", new Color(0.04f, 0.03f, 0.06f), Color.black, 0.5f, 0.9f));

        // Leo comes out of the door toward us, then limps away to the casino.
        GameObject leo = MakeLeo(new Vector3(1.5f, 0.6f, 5.0f), 180);
        ArmsDown(rig, leo);
        Hurt(rig, leo, 0.0f);
        Stumble(rig, leo, 0.2f, 2.6f, new Vector3(1.5f, 0.6f, 2.4f), 4);
        Stumble(rig, leo, 2.6f, 6.2f, new Vector3(1.5f, 0.6f, -2.6f), 6);

        // Pink fog drifting across between Leo and the casino.
        Material fog = SpriteMat("CS_Fog", new Color(1.0f, 0.55f, 0.9f, 0.16f));
        for (int i = 0; i < 6; i++)
        {
            float z = -1.0f - i * 1.6f;
            float t0 = 2.8f + i * 0.35f;
            GameObject f = Prim("Fog" + i, PrimitiveType.Quad, null, new Vector3(i % 2 == 0 ? -14 : 17, 1.4f + (i % 3) * 0.6f, z), new Vector3(14, 4.5f, 1), fog);
            f.transform.rotation = Quaternion.Euler(0, 180, 0);
            MovePos(rig, f.transform, t0, t0 + 3.4f, new Vector3(1.5f + (i % 2 == 0 ? -2 : 2), f.transform.position.y, z), Ease.Out);
        }

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 2.6f,
            posA = new Vector3(2.3f, 1.6f, 1.0f), posB = new Vector3(2.2f, 1.55f, 0.6f),
            lookA = new Vector3(1.5f, 1.4f, 4.6f), lookB = new Vector3(1.5f, 1.35f, 3.0f), fovA = 42, fovB = 42, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 2.6f, t1 = 6.2f,
            posA = new Vector3(2.1f, 2.0f, 4.4f), posB = new Vector3(1.9f, 1.9f, 3.4f),
            lookA = new Vector3(1.5f, 2.6f, -12), lookB = new Vector3(1.5f, 3.0f, -12), fovA = 48, fovB = 46, ease = Ease.Linear,
        });

        SaveStage(st);
    }

    // -------------------------------------------------- Ep3: EVA and Leo

    // Cut on IntroCutscene.EvaLines: a shot per line, alternating between
    // the hologram host and Leo, who half-forgets and then remembers Pen.
    private static void BuildEvaTalk()
    {
        Stage st = NewStage("Trailer_EvaTalk", new Color(0.14f, 0.05f, 0.14f), new Color(0.3f, 0.09f, 0.26f), 0.04f, new Color(0.2f, 0.06f, 0.18f));
        TrailerRig rig = st.rig;

        float[] cut = new float[IntroCutscene.EvaLines.Length + 1];
        for (int i = 0; i < IntroCutscene.EvaLines.Length; i++) cut[i + 1] = cut[i] + IntroCutscene.ReadTime(IntroCutscene.EvaLines[i]);
        rig.duration = cut[cut.Length - 1];

        Material floor = Mat("IC_Floor", new Color(0.05f, 0.02f, 0.06f), Color.black, 0.1f, 0.3f);
        Material gold = Mat("IC_Gold", new Color(0.4f, 0.28f, 0.08f), new Color(0.06f, 0.035f, 0.005f), 0.2f, 0.25f);
        Material petal = Mat("IC_Petal", new Color(0.7f, 0.1f, 0.4f), new Color(3.0f, 0.35f, 1.6f), 0, 0.5f);
        Material petalInner = Mat("IC_PetalInner", new Color(0.8f, 0.3f, 0.5f), new Color(3.4f, 1.0f, 1.9f), 0, 0.5f);
        Material holo = Mat("CS_EvaHolo", new Color(0.3f, 0.8f, 0.95f), new Color(0.1f, 0.45f, 0.6f), 0, 0.4f);
        Material machine = Mat("IC_Machine", new Color(0.12f, 0.03f, 0.1f), Color.black, 0.8f, 0.6f);
        Material[] screens =
        {
            Mat("IC_ScreenGold", new Color(0.4f, 0.3f, 0.05f), new Color(3.0f, 2.0f, 0.3f), 0, 0.3f),
            Mat("IC_ScreenPink", new Color(0.4f, 0.05f, 0.25f), new Color(3.0f, 0.3f, 1.4f), 0, 0.3f),
            Mat("IC_ScreenCyan", new Color(0.05f, 0.3f, 0.4f), new Color(0.3f, 2.2f, 3.0f), 0, 0.3f),
        };

        Prim("Floor", PrimitiveType.Plane, null, Vector3.zero, new Vector3(3, 1, 3), floor);
        Prim("GoldRing", PrimitiveType.Cylinder, null, new Vector3(0, 0.02f, 0), new Vector3(7.0f, 0.02f, 7.0f), gold);
        Prim("Dais", PrimitiveType.Cylinder, null, new Vector3(0, 0.15f, 0), new Vector3(3.2f, 0.15f, 3.2f), gold);

        GameObject lotus = new GameObject("Lotus");
        lotus.transform.position = new Vector3(0, 0.3f, 0);
        for (int ring = 0; ring < 2; ring++)
        {
            int count = ring == 0 ? 12 : 8;
            for (int i = 0; i < count; i++)
            {
                float a = 360.0f * i / count + ring * 15;
                GameObject p = Prim("Petal", PrimitiveType.Sphere, lotus.transform, Vector3.zero, new Vector3(0.45f - ring * 0.1f, 0.1f, 1.5f - ring * 0.4f), ring == 0 ? petal : petalInner);
                p.transform.localPosition = Quaternion.Euler(0, a, 0) * new Vector3(0, 0.35f + ring * 0.3f, ring == 0 ? 1.0f : 0.55f);
                p.transform.localRotation = Quaternion.Euler(-(25 + ring * 25), a, 0);
            }
        }
        MoveRot(rig, lotus.transform, 0, rig.duration, new Vector3(0, 90, 0), Ease.Linear);
        rig.moves[rig.moves.Count - 1].eulA = Vector3.zero;

        // EVA: Pen's model again, as a cyan hologram, facing Leo.
        GameObject eva = MakePen(new Vector3(0, 1.2f, 0), 180, 1.8f);
        eva.name = "EVA";
        foreach (Renderer r in eva.GetComponentsInChildren<Renderer>())
        {
            Material[] ms = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < ms.Length; i++) ms[i] = holo;
            r.sharedMaterials = ms;
        }
        Prim("HoloBase", PrimitiveType.Cylinder, null, new Vector3(0, 1.2f, 0), new Vector3(1.0f, 0.01f, 1.0f), holo);
        Light evaLight = AddLight("EvaGlow", LightType.Point, new Color(0.3f, 0.9f, 1.0f), 3.0f, new Vector3(0, 2.4f, -0.8f), 8);
        rig.lights.Add(new TrailerRig.LightAnim { light = evaLight, t0 = 0, t1 = rig.duration, intA = 3, intB = 4.5f, flickerAmp = 0.35f, flickerFreq = 10 });

        for (int i = 0; i < 9; i++)
        {
            float a = i * 40.0f;
            Vector3 pos = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 6.0f);
            GameObject m = Prim("Slot", PrimitiveType.Cube, null, pos + Vector3.up * 1.0f, new Vector3(1.0f, 2.0f, 0.8f), machine);
            m.transform.rotation = Quaternion.Euler(0, a + 180, 0);
            Prim("Screen", PrimitiveType.Quad, m.transform, new Vector3(0, 0.15f, -0.52f), new Vector3(0.8f, 0.5f, 1), screens[i % 3]);
            Light l = AddLight("SlotLight" + i, LightType.Point, i % 3 == 0 ? new Color(1, 0.7f, 0.2f) : i % 3 == 1 ? new Color(1, 0.2f, 0.7f) : new Color(0.2f, 0.9f, 1), 1.4f, pos + new Vector3(0, 1.5f, 0) - m.transform.forward * 0.8f, 5);
            rig.lights.Add(new TrailerRig.LightAnim { light = l, t0 = 0, t1 = rig.duration, intA = 1.4f, intB = 1.4f, flickerAmp = 0.5f, flickerFreq = 9 + i, seed = i });
        }

        // Leo in front of the dais, looking up at her.
        GameObject leo = MakeLeo(new Vector3(0, 0, -3.0f), 0);
        ArmsDown(rig, leo);
        Transform lr = leo.transform;
        Transform head = Bone(lr, "Head");
        Vector3 face = head.position + new Vector3(0, 0.1f, 0);
        Quaternion headRest = head.rotation;
        Phase(rig, head, -1, -0.99f, Quaternion.AngleAxis(-14, lr.right) * headRest);
        // Line 2: he can't remember -- head drops.
        Phase(rig, head, cut[1] + 0.4f, cut[2] - 0.4f, Quaternion.AngleAxis(22, lr.right) * headRest);
        // Line 4: he remembers Pen -- head comes up, warm light finds him.
        Phase(rig, head, cut[3] + 0.6f, cut[3] + 1.6f, Quaternion.AngleAxis(-12, lr.right) * headRest);
        Light warm = AddLight("Memory", LightType.Spot, new Color(1.0f, 0.65f, 0.3f), 0, face + new Vector3(-1.2f, 0.6f, 1.2f), 6);
        warm.transform.rotation = Quaternion.LookRotation(face - warm.transform.position);
        warm.spotAngle = 40;
        rig.lights.Add(new TrailerRig.LightAnim { light = warm, t0 = cut[3] + 0.6f, t1 = cut[3] + 1.8f, intA = 0, intB = 6 });
        Light cyanFace = AddLight("CyanFace", LightType.Spot, new Color(0.3f, 0.9f, 1.0f), 5, face + new Vector3(0.4f, 0.8f, 1.6f), 6);
        cyanFace.transform.rotation = Quaternion.LookRotation(face - cyanFace.transform.position);
        cyanFace.spotAngle = 40;
        AddLight("Fill", LightType.Directional, new Color(0.7f, 0.4f, 0.8f), 0.35f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(55, 20, 0);

        Vector3 evaFace = new Vector3(0, 2.75f, 0);
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = cut[0], t1 = cut[1],
            posA = new Vector3(0.7f, 1.3f, -4.2f), posB = new Vector3(0.6f, 1.35f, -3.7f),
            lookA = evaFace + new Vector3(0, -0.7f, 0), lookB = evaFace + new Vector3(0, -0.6f, 0), fovA = 42, fovB = 40, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = cut[1], t1 = cut[2],
            posA = face + new Vector3(0.35f, 0.1f, 1.2f), posB = face + new Vector3(0.3f, 0.05f, 1.0f),
            lookA = face, lookB = face + new Vector3(0, -0.05f, 0), fovA = 34, fovB = 32, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = cut[2], t1 = cut[3],
            posA = new Vector3(-4.2f, 3.6f, -4.6f), posB = new Vector3(-2.6f, 3.3f, -5.6f),
            lookA = new Vector3(0, 1.2f, -0.8f), lookB = new Vector3(0, 1.2f, -0.8f), fovA = 46, fovB = 46, ease = Ease.InOut,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = cut[3], t1 = cut[4],
            posA = face + new Vector3(-0.3f, 0.0f, 1.1f), posB = face + new Vector3(-0.25f, 0.0f, 0.85f),
            lookA = face, lookB = face, fovA = 34, fovB = 30, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = cut[4], t1 = cut[5],
            posA = new Vector3(4.6f, 1.9f, -2.9f), posB = new Vector3(4.2f, 1.9f, -2.6f),
            lookA = new Vector3(0, 1.8f, -1.3f), lookB = new Vector3(0, 1.9f, -1.3f), fovA = 52, fovB = 50, ease = Ease.Linear,
        });

        SaveStage(st);
    }

    // ----------------------------------------------- Ep4: the drones arrive

    // Home, at last -- and the drones rise over the roof, eyes snapping red.
    // Then Leo, lit red, clenches his fist.
    private static void BuildDroneOpening()
    {
        Stage st = NewStage("Trailer_DroneOpening", new Color(0.12f, 0.1f, 0.16f), new Color(0.1f, 0.1f, 0.18f), 0.016f, new Color(0.04f, 0.04f, 0.1f));
        TrailerRig rig = st.rig;
        rig.duration = 8.4f;

        Material road = Mat("IH_Road", new Color(0.04f, 0.045f, 0.07f), Color.black, 0.5f, 0.9f);
        Material grass = Mat("IH_Grass", new Color(0.04f, 0.08f, 0.06f), Color.black, 0, 0.2f);
        Material warm = Mat("IH_Warm", new Color(0.6f, 0.4f, 0.15f), new Color(3.0f, 1.8f, 0.6f), 0, 0.3f);
        Material cone = SpriteMat("IH_Cone", new Color(0.7f, 0.85f, 1.0f, 0.05f));

        Prim("Road", PrimitiveType.Plane, null, new Vector3(0, -0.02f, -3), new Vector3(5, 1, 1.4f), road);
        Prim("Lawn", PrimitiveType.Plane, null, new Vector3(0, 0, 8), new Vector3(5, 1, 1.4f), grass);

        GameObject house = Prefab("Assets/Art/Kenney/Suburban/building-type-h.fbx", new Vector3(0, 0, 9.5f), 180);
        Bounds hb = Bnd(house);
        house.transform.localScale = Vector3.one * (7.0f / Mathf.Max(hb.size.x, hb.size.z));
        hb = Bnd(house);
        house.transform.position += new Vector3(-hb.center.x, -hb.min.y, 0);
        hb = Bnd(house);
        Prim("WindowGlow", PrimitiveType.Quad, null, new Vector3(hb.center.x + hb.size.x * 0.18f, hb.min.y + 1.9f, hb.min.z - 0.03f), new Vector3(1.4f, 1.1f, 1), warm);
        AddLight("PorchLight", LightType.Point, new Color(1.0f, 0.65f, 0.3f), 1.2f, new Vector3(hb.center.x - hb.size.x * 0.2f, hb.min.y + 2.4f, hb.min.z - 0.7f), 6);

        GameObject f0 = Prefab("Assets/Art/Kenney/Suburban/fence.fbx", new Vector3(0, 0, 4.8f), 0);
        float fw = Mathf.Max(0.5f, Bnd(f0).size.x);
        for (int i = -9; i <= 9; i++)
        {
            GameObject f = i == 0 ? f0 : Prefab("Assets/Art/Kenney/Suburban/fence.fbx", Vector3.zero, 0);
            f.transform.position = new Vector3(i * fw, 0, 4.8f);
        }
        Rain(new Vector3(0, 12, 6), new Vector3(30, 24, 0.1f));

        // The drones rise from behind the roof, one at a time, then the rest.
        float roof = hb.max.y;
        var drones = new List<GameObject>();
        for (int i = 0; i < 9; i++)
        {
            float x = i == 0 ? 0.0f : (i % 2 == 0 ? 1 : -1) * (1.2f + (i / 2) * 1.5f);
            float z = 12.0f + (i % 3) * 1.2f;
            float riseAt = i == 0 ? 0.3f : (i < 5 ? 2.2f + i * 0.3f : 4.0f + i * 0.12f);
            GameObject d = MakeDrone(rig, "Drone" + i, new Vector3(x, roof - 1.5f, z), 180);
            MovePos(rig, d.transform, riseAt, riseAt + 1.3f, new Vector3(x, roof + 1.4f + (i % 4) * 0.7f, z - 1.0f), Ease.Out);
            float on = riseAt + 1.0f;
            rig.glows.Add(new TrailerRig.Glow { renderer = LensRenderer(d), t0 = on, t1 = on + 0.08f, a = new Color(0.02f, 0, 0), b = new Color(2.6f, 0.25f, 0.2f) });
            Light red = AddLight("Red" + i, LightType.Point, new Color(1, 0.12f, 0.08f), 0, d.transform.position, 4);
            red.transform.SetParent(d.transform, true);
            red.transform.localPosition = new Vector3(0, -0.15f, 0.7f);
            rig.lights.Add(new TrailerRig.LightAnim { light = red, t0 = on, t1 = on + 0.08f, intA = 0, intB = 3 });
            drones.Add(d);
        }
        rig.hits.Add(new TrailerRig.Hit { t = 1.3f, amp = 0.012f });

        // Two searchlights sweep the lawn once the swarm is up.
        for (int i = 0; i < 2; i++)
        {
            GameObject pivot = new GameObject("SweepPivot" + i);
            pivot.transform.SetParent(drones[i + 1].transform, false);
            Light sp = AddLight("Search" + i, LightType.Spot, new Color(0.75f, 0.88f, 1.0f), 8, Vector3.zero, 24);
            sp.spotAngle = 30;
            sp.transform.SetParent(pivot.transform, false);
            sp.transform.localPosition = Vector3.zero;
            Cone(pivot.transform, 2.2f, 12.0f, cone);
            rig.moves.Add(new TrailerRig.Move { target = pivot.transform, t0 = 3.0f, t1 = rig.duration, rot = true, hold = true, eulA = new Vector3(40, i == 0 ? 160 : 200, 0), eulB = new Vector3(50, i == 0 ? 200 : 160, 0), ease = Ease.InOut });
        }

        // Leo in the road, back to us for the wide; red finds his face.
        GameObject leo = MakeLeo(new Vector3(0, 0, -1.2f), 0);
        ArmsDown(rig, leo);
        Transform lr = leo.transform;
        Transform head = Bone(lr, "Head");
        Vector3 face = head.position;
        Phase(rig, head, 6.2f, 6.9f, Quaternion.AngleAxis(-16, lr.right) * head.rotation);
        ClenchFist(rig, leo, 7.0f, 7.4f);
        rig.hits.Add(new TrailerRig.Hit { t = 7.4f, amp = 0.01f });
        Light redFace = AddLight("RedFace", LightType.Spot, new Color(1, 0.1f, 0.08f), 0, face + new Vector3(0.5f, 1.8f, 3.0f), 8);
        redFace.transform.rotation = Quaternion.LookRotation(face - redFace.transform.position);
        redFace.spotAngle = 45;
        rig.lights.Add(new TrailerRig.LightAnim { light = redFace, t0 = 5.9f, t1 = 6.4f, intA = 0, intB = 4, flickerAmp = 0.1f, flickerFreq = 6 });
        AddLight("Moon", LightType.Directional, new Color(0.4f, 0.5f, 0.9f), 0.3f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(40, 20, 0);
        AddLight("StreetLamp", LightType.Point, new Color(1.0f, 0.75f, 0.45f), 2.5f, new Vector3(-3.0f, 4.0f, -2.0f), 10);

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 2.2f,
            posA = new Vector3(2.4f, 0.5f, 1.6f), posB = new Vector3(2.4f, 0.45f, 1.9f),
            lookA = new Vector3(0, roof, 11), lookB = new Vector3(0, roof + 1.2f, 11), fovA = 50, fovB = 50, ease = Ease.Out,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 2.2f, t1 = 4.1f,
            posA = new Vector3(-3.0f, 1.2f, 1.5f), posB = new Vector3(-2.2f, 1.3f, 1.8f),
            lookA = new Vector3(0, roof + 1.0f, 11), lookB = new Vector3(0, roof + 1.6f, 11), fovA = 46, fovB = 46, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 4.1f, t1 = 6.0f,
            posA = new Vector3(0.8f, 1.8f, -3.6f), posB = new Vector3(1.2f, 3.6f, -6.0f),
            lookA = new Vector3(0, roof, 10), lookB = new Vector3(0, roof + 0.6f, 10), fovA = 50, fovB = 54, ease = Ease.InOut,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 6.0f, t1 = 8.4f,
            posA = face + new Vector3(0.55f, -0.25f, 1.3f), posB = face + new Vector3(0.45f, -0.25f, 1.05f),
            lookA = face + new Vector3(0, -0.05f, 0), lookB = face + new Vector3(0, -0.02f, 0), fovA = 36, fovB = 33, ease = Ease.Linear, shake = 0.002f,
        });

        SaveStage(st);
    }

    // --------------------------------------------------------- Ending: Pen

    // Straight on from Trailer_Home: the camera moves in on Pen in the
    // doorway, she turns -- and glitches. A subscription panel blinks up.
    private static void BuildPenReveal()
    {
        Stage st = NewStage("Trailer_PenReveal", new Color(0.07f, 0.045f, 0.04f), new Color(0.05f, 0.07f, 0.12f), 0.018f, new Color(0.02f, 0.03f, 0.07f));
        TrailerRig rig = st.rig;
        rig.duration = 4.6f;

        Material wood = Mat("H_Wood", new Color(0.3f, 0.18f, 0.1f), Color.black, 0.0f, 0.5f);
        Material wall = Mat("H_Wall", new Color(0.2f, 0.14f, 0.11f), Color.black, 0.0f, 0.15f);
        Material wet = Mat("H_Wet", new Color(0.04f, 0.05f, 0.09f), Color.black, 0.5f, 0.9f);
        Material block = Mat("H_Block", new Color(0.05f, 0.05f, 0.08f), Color.black, 0.1f, 0.3f);
        Material panelM = Mat("CS_SubPanel", new Color(0.02f, 0.12f, 0.18f), new Color(0.08f, 0.4f, 0.55f), 0, 0.2f);

        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, -2), new Vector3(0.7f, 1, 0.9f), wood);
        Prim("Ceiling", PrimitiveType.Cube, null, new Vector3(0, 3.05f, -2), new Vector3(7, 0.1f, 8.4f), wall);
        Prim("WallL", PrimitiveType.Cube, null, new Vector3(-3.4f, 1.5f, -2), new Vector3(0.2f, 3, 8.4f), wall);
        Prim("WallR", PrimitiveType.Cube, null, new Vector3(3.4f, 1.5f, -2), new Vector3(0.2f, 3, 8.4f), wall);
        Prim("DoorWallL", PrimitiveType.Cube, null, new Vector3(-2.5f, 1.5f, 1.2f), new Vector3(3.0f, 3, 0.2f), wall);
        Prim("DoorWallR", PrimitiveType.Cube, null, new Vector3(2.5f, 1.5f, 1.2f), new Vector3(3.0f, 3, 0.2f), wall);
        Prim("Lintel", PrimitiveType.Cube, null, new Vector3(0, 2.6f, 1.2f), new Vector3(2.1f, 0.9f, 0.2f), wall);
        Prim("Street", PrimitiveType.Plane, null, new Vector3(0, -0.02f, 14), new Vector3(3, 1, 2.6f), wet);
        Skyline(3, 22, 32, 30, -30, 2.1f, block, new[] { Mat("H_NeonPink", new Color(0.3f, 0.02f, 0.15f), new Color(3.0f, 0.2f, 1.2f), 0, 0.2f), Mat("H_NeonCyan", new Color(0.02f, 0.2f, 0.3f), new Color(0.2f, 2.2f, 3.0f), 0, 0.2f) }, 1);
        Rain(new Vector3(0, 12, 8), new Vector3(26, 20, 0.1f));

        // Pen in the doorway, back to us as Trailer_Home left her; she turns.
        GameObject pen = MakePen(new Vector3(0, 0, 0.45f), -10, 1.65f);
        MoveRot(rig, pen.transform, 0.3f, 1.5f, new Vector3(0, -180, 0), Ease.InOut);
        Vector3 k = pen.transform.localScale;
        Glitch(rig, pen.transform, k, new[] { 2.0f, 2.15f, 2.5f, 2.6f, 3.2f, 3.3f, 3.35f });
        Renderer body = pen.GetComponentInChildren<Renderer>();
        rig.glows.Add(new TrailerRig.Glow { renderer = body, t0 = 2.0f, t1 = 2.6f, a = Color.black, b = new Color(0.2f, 0.9f, 1.3f) });
        Light holoLight = AddLight("Holo", LightType.Point, new Color(0.3f, 0.9f, 1.0f), 0, new Vector3(0, 1.5f, -0.4f), 4);
        rig.lights.Add(new TrailerRig.LightAnim { light = holoLight, t0 = 2.0f, t1 = 2.6f, intA = 0, intB = 2.5f, flickerAmp = 0.8f, flickerFreq = 16 });

        // The subscription panel beside her.
        GameObject panel = Prim("SubPanel", PrimitiveType.Quad, null, new Vector3(-0.95f, 1.45f, 0.1f), new Vector3(1.1f, 0.65f, 1), panelM);
        panel.transform.rotation = Quaternion.Euler(0, 15, 0);
        TextMeshPro sub = MakeText("SubText", panel.transform, new Vector3(0, 0, -0.01f), Vector3.zero, 7.0f, new Vector2(10.0f, 6.0f), new Color(0.65f, 1.0f, 1.0f), TextAlignmentOptions.Center);
        sub.transform.localScale = new Vector3(1.0f / 1.1f, 1.0f / 0.65f, 1) * 0.1f;
        sub.text = "PEN  //  GPT COMPANION\n$13.99 / MONTH\nAUTO-RENEW: ON";
        rig.toggles.Add(new TrailerRig.Toggle { go = panel, on = 2.6f });

        Light lamp = AddLight("LampWarm", LightType.Point, new Color(1.0f, 0.65f, 0.35f), 1.3f, new Vector3(-2.0f, 1.7f, -1.0f), 8);
        rig.lights.Add(new TrailerRig.LightAnim { light = lamp, t0 = 0, t1 = rig.duration, intA = 1.3f, intB = 1.3f, flickerAmp = 0.05f, flickerFreq = 4 });
        AddLight("RoomFill", LightType.Point, new Color(1.0f, 0.7f, 0.45f), 0.6f, new Vector3(0, 2.4f, -1.8f), 7);
        AddLight("NeonCyan", LightType.Point, new Color(0.2f, 0.8f, 1.0f), 2.0f, new Vector3(-1.0f, 1.8f, 5), 8);

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = rig.duration,
            posA = new Vector3(0.4f, 1.45f, -4.4f), posB = new Vector3(-0.1f, 1.4f, -2.5f),
            lookA = new Vector3(0, 1.45f, 3), lookB = new Vector3(-0.4f, 1.15f, 0.4f), fovA = 37, fovB = 44, ease = Ease.InOut,
        });

        SaveStage(st);
    }

    // ------------------------------------------------- Ending: the blackout

    // Rebuilds just this shot, so the other cutscene scenes aren't touched.
    [MenuItem("Trailer/Build Blackout")]
    public static void BuildBlackoutOnly()
    {
        BuildBlackout();
        AssetDatabase.SaveAssets();
        TrailerControl.Log("BLACKOUT OK");
    }

    // Leo and Pen from behind, watching the city. District by district the
    // lights go out; the drones lose power and drop. Pen stays lit but
    // glitches once the power dies. They reach for each other and hold hands, and
    // the game freezes on the last frame under the title card
    // (IntroCutscene.Ending), so there is no cut to black.
    private static void BuildBlackout()
    {
        Stage st = NewStage("Trailer_Blackout", new Color(0.06f, 0.05f, 0.09f), new Color(0.08f, 0.06f, 0.12f), 0.01f, new Color(0.05f, 0.04f, 0.09f));
        TrailerRig rig = st.rig;
        rig.duration = 10.0f;

        Material roof = Mat("CS_Roof", new Color(0.05f, 0.05f, 0.06f), Color.black, 0.2f, 0.4f);
        Material block = Mat("C_Block", new Color(0.07f, 0.06f, 0.09f), Color.black, 0.1f, 0.3f);
        Material window = Mat("C_Window", new Color(0.3f, 0.2f, 0.1f), new Color(1.6f, 1.05f, 0.5f), 0.0f, 0.2f);
        Material neon = Mat("H_NeonPink", new Color(0.3f, 0.02f, 0.15f), new Color(3.0f, 0.2f, 1.2f), 0, 0.2f);

        Prim("Roof", PrimitiveType.Cube, null, new Vector3(0, -0.5f, 0), new Vector3(12, 1, 6), roof);
        Prim("Railing", PrimitiveType.Cube, null, new Vector3(0, 0.95f, 2.6f), new Vector3(12, 0.06f, 0.06f), roof);
        for (int i = -5; i <= 5; i++) Prim("Post", PrimitiveType.Cube, null, new Vector3(i * 1.1f, 0.5f, 2.6f), new Vector3(0.05f, 0.9f, 0.05f), roof);
        Prim("Ground", PrimitiveType.Plane, null, new Vector3(0, -14, 30), new Vector3(10, 1, 6), roof);

        // Six districts, from the edges in, each a group of lit windows and
        // a glow light that goes out together.
        List<GameObject> districts = Skyline(11, 26, 46, 48, -48, 2.0f, block, new[] { window, window, neon }, 6);
        float[] outAt = { 1.4f, 4.6f, 2.0f, 3.9f, 2.7f, 5.3f };
        for (int i = 0; i < districts.Count; i++)
        {
            Light glow = AddLight("DistrictGlow" + i, LightType.Point, new Color(1.0f, 0.75f, 0.45f), 4, new Vector3(-48 + (i + 0.5f) * 16, 6, 22), 26);
            glow.transform.SetParent(districts[i].transform, true);
            rig.toggles.Add(new TrailerRig.Toggle { go = districts[i], on = -1, off = outAt[i] });
            rig.hits.Add(new TrailerRig.Hit { t = outAt[i], amp = 0.004f });
        }

        // Drones hang over the street, then lose power and fall.
        for (int i = 0; i < 6; i++)
        {
            Vector3 p = new Vector3(-6 + i * 2.4f, 2.0f + (i % 3) * 0.8f, 9 + (i % 2) * 3);
            GameObject d = MakeDrone(rig, "Drone" + i, p, 180);
            float dead = 4.0f + i * 0.15f;
            rig.glows.Add(new TrailerRig.Glow { renderer = LensRenderer(d), t0 = dead, t1 = dead + 0.1f, a = new Color(2.6f, 0.25f, 0.2f), b = Color.black });
            MovePos(rig, d.transform, dead + 0.2f, dead + 1.4f, p + new Vector3(0, -18, 0), Ease.In);
            MoveRot(rig, d.transform, dead + 0.2f, dead + 1.4f, new Vector3(30 + i * 20, 180 + i * 25, 40), Ease.In);
        }

        // The two of them at the railing, backs to us.
        GameObject leo = MakeLeo(new Vector3(-0.45f, 0, 2.0f), 0);
        ArmsDown(rig, leo);
        GameObject pen = MakePen(new Vector3(0.45f, 0, 2.0f), 0, 1.65f);

        // Pen stays lit, but when the last district goes out her glow, head
        // and body together, starts cutting in and out, and keeps doing it
        // over the frozen last frame until the player moves on.
        Color penGlow = new Color(0.15f, 0.6f, 0.9f);
        foreach (Renderer part in pen.GetComponentsInChildren<Renderer>())
        {
            rig.glows.Add(new TrailerRig.Glow { renderer = part, t0 = 5.3f, t1 = 9999.0f, a = penGlow, b = penGlow, flickerFreq = 3.0f });
        }

        HoldHands(rig, leo, pen);

        Light moon = AddLight("Moon", LightType.Directional, new Color(0.4f, 0.5f, 0.9f), 0.35f, Vector3.zero, 0);
        moon.transform.rotation = Quaternion.Euler(25, 160, 0);
        Light rim = AddLight("CityRim", LightType.Spot, new Color(1.0f, 0.7f, 0.45f), 4, new Vector3(0, 2.5f, 6), 12);
        rim.transform.rotation = Quaternion.LookRotation(new Vector3(0, 1.3f, 2.0f) - rim.transform.position);
        rim.spotAngle = 50;
        rig.lights.Add(new TrailerRig.LightAnim { light = rim, t0 = 3.5f, t1 = 5.5f, intA = 4, intB = 0.4f });

        // With the city dark, a soft moonlit rim from beyond the railing keeps
        // the two of them readable as silhouettes in the last shot.
        Light coupleRim = AddLight("CoupleRim", LightType.Spot, new Color(0.55f, 0.65f, 1.0f), 0, new Vector3(0, 3.2f, 5.5f), 12);
        coupleRim.transform.rotation = Quaternion.LookRotation(new Vector3(0, 1.0f, 2.0f) - coupleRim.transform.position);
        coupleRim.spotAngle = 45;
        rig.lights.Add(new TrailerRig.LightAnim { light = coupleRim, t0 = 6.0f, t1 = 7.5f, intA = 0, intB = 2.5f });

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 3.6f,
            posA = new Vector3(0.2f, 2.2f, -4.0f), posB = new Vector3(0.1f, 2.0f, -3.3f),
            lookA = new Vector3(0, 3.0f, 30), lookB = new Vector3(0, 2.8f, 30), fovA = 50, fovB = 48, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 3.6f, t1 = 7.6f,
            posA = new Vector3(-1.7f, 1.4f, 0.0f), posB = new Vector3(-1.6f, 1.4f, 0.4f),
            lookA = new Vector3(0.6f, 2.2f, 14), lookB = new Vector3(0.6f, 1.6f, 14), fovA = 46, fovB = 44, ease = Ease.Linear,
        });

        // Wide from behind as they take hands, slowly pushing in. The game
        // freezes on this shot's last frame for the title card.
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 6.0f, t1 = 10.0f,
            posA = new Vector3(0.0f, 2.0f, -4.2f), posB = new Vector3(0.0f, 1.9f, -3.6f),
            lookA = new Vector3(0, 1.2f, 12), lookB = new Vector3(0, 1.3f, 12), fovA = 40, fovB = 38, ease = Ease.Out,
        });

        SaveStage(st);
    }

    // After the drones drop, Leo and Pen take a step in towards each other,
    // reach for each other's hand, and lean their heads together. Both face
    // +z with Leo on the left, so Leo uses his right arm and Pen the arm on
    // Leo's side. The angles are the knobs to tune if the hands don't meet.
    private static void HoldHands(TrailerRig rig, GameObject leo, GameObject pen)
    {
        // Pen is much shorter than Leo, so they meet halfway: Leo's hand comes
        // down and in towards her, and she lifts her arm up to it.
        Transform r = leo.transform;
        Vector3 reach = (Vector3.down + r.right * 0.26f).normalized;
        ArmPose(rig, Bone(r, "UpperArm.R"), Bone(r, "LowerArm.R"), Bone(r, "Wrist.R"), reach, reach, 6.4f, 7.6f);
        Transform leoHead = Bone(r, "Head");
        Phase(rig, leoHead, 7.4f, 8.4f, Quaternion.AngleAxis(-8, Vector3.forward) * leoHead.rotation);

        // Pen's Kenney rig has one bone per arm and an idle animation. Start
        // from the idle's first frame so the reach is measured from how her
        // arms really hang. These poses don't hold before they start, so the
        // idle keeps playing until then.
        Animator anim = pen.GetComponentInChildren<Animator>();
        anim.runtimeAnimatorController.animationClips[0].SampleAnimation(anim.gameObject, 0.0f);

        Transform armL = Bone(pen.transform, "arm-left"), armR = Bone(pen.transform, "arm-right");
        Transform arm = armL.position.x < armR.position.x ? armL : armR;
        rig.poses.Add(new TrailerRig.Pose
        {
            bone = arm, t0 = 6.4f, t1 = 7.6f, hold = false,
            rotA = arm.rotation, rotB = Quaternion.AngleAxis(-110, Vector3.forward) * arm.rotation,
        });

        Transform penHead = Bone(pen.transform, "head");
        rig.poses.Add(new TrailerRig.Pose
        {
            bone = penHead, t0 = 7.4f, t1 = 8.4f, hold = false,
            rotA = penHead.rotation, rotB = Quaternion.AngleAxis(10, Vector3.forward) * penHead.rotation,
        });
    }

    // ------------------------------------------------------------- helpers

    // Pen (Kenney female model) with her idle loop, feet on pos.y.
    private static GameObject MakePen(Vector3 pos, float yaw, float height)
    {
        GameObject pen = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PenPath));
        PrefabUtility.UnpackPrefabInstance(pen, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        pen.name = "Pen";
        Animator anim = pen.GetComponentInChildren<Animator>();
        if (anim == null) anim = pen.AddComponent<Animator>();
        anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ArtDir + "/PenIdle.controller");
        anim.applyRootMotion = false;
        Bounds b = Bnd(pen);
        float k = height / b.size.y;
        pen.transform.localScale = Vector3.one * k;
        pen.transform.SetPositionAndRotation(new Vector3(pos.x, pos.y - b.min.y * k, pos.z), Quaternion.Euler(0, yaw, 0));
        return pen;
    }

    // Leo hunched over, one hand clutching his side. Call after ArmsDown.
    private static void Hurt(TrailerRig rig, GameObject leo, float t)
    {
        Transform r = leo.transform;
        Vector3 fwd = r.forward, right = r.right;
        Transform torso = Bone(r, "Torso"), head = Bone(r, "Head");
        Phase(rig, torso, t, t + 0.3f, Quaternion.AngleAxis(16, right) * torso.rotation);
        Phase(rig, head, t, t + 0.3f, Quaternion.AngleAxis(24, right) * head.rotation);
        ArmPose(rig, Bone(r, "UpperArm.R"), Bone(r, "LowerArm.R"), Bone(r, "Wrist.R"),
            (Vector3.down * 0.85f + fwd * 0.35f).normalized, (-right * 0.9f + fwd * 0.35f + Vector3.down * 0.15f).normalized, t, t + 0.3f);
    }

    // Leo limps from where he is to `to` (facing must not change): the root
    // slides with a dip every other step, the legs swing in turn, then settle.
    private static void Stumble(TrailerRig rig, GameObject leo, float t0, float t1, Vector3 to, int steps)
    {
        Transform r = leo.transform;
        Vector3 from = lastPos.ContainsKey(r) ? lastPos[r] : r.position;
        Vector3 fwd = (to - from).normalized;
        Transform ulR = Bone(r, "UpperLeg.R"), llR = Bone(r, "LowerLeg.R"), footR = Bone(r, "Foot.R");
        Transform ulL = Bone(r, "UpperLeg.L"), llL = Bone(r, "LowerLeg.L"), footL = Bone(r, "Foot.L");

        float dt = (t1 - t0) / steps;
        for (int i = 0; i < steps; i++)
        {
            float a = t0 + i * dt, b = a + dt;
            float s = i % 2 == 0 ? 1.0f : -1.0f;
            float dip = i % 2 == 0 ? 0.06f : 0.0f;
            MovePos(rig, r, a, b, Vector3.Lerp(from, to, (i + 1.0f) / steps) + Vector3.down * dip, Ease.InOut);
            Phase(rig, ulR, a, b, Aim(ulR, llR, Vector3.down + fwd * 0.45f * s));
            Phase(rig, llR, a, b, Aim(llR, footR, Vector3.down + fwd * (s > 0 ? 0.05f : -0.5f)));
            Phase(rig, ulL, a, b, Aim(ulL, llL, Vector3.down - fwd * 0.35f * s));
            Phase(rig, llL, a, b, Aim(llL, footL, Vector3.down + fwd * (s < 0 ? 0.05f : -0.5f)));
        }

        MovePos(rig, r, t1, t1 + 0.15f, to, Ease.Out);
        Phase(rig, ulR, t1, t1 + 0.2f, Aim(ulR, llR, Vector3.down));
        Phase(rig, llR, t1, t1 + 0.2f, Aim(llR, footR, Vector3.down));
        Phase(rig, ulL, t1, t1 + 0.2f, Aim(ulL, llL, Vector3.down));
        Phase(rig, llL, t1, t1 + 0.2f, Aim(llL, footL, Vector3.down));
    }

    // Right hand curls into a fist (same curl as Trailer_DroneBurst's).
    private static void ClenchFist(TrailerRig rig, GameObject leo, float t0, float t1)
    {
        Transform wrist = Bone(leo.transform, "Wrist.R");
        foreach (Transform fb in wrist.GetComponentsInChildren<Transform>())
        {
            string n = fb.name;
            bool finger = n.StartsWith("Index") || n.StartsWith("Middle") || n.StartsWith("Ring") || n.StartsWith("Pinky") || n.StartsWith("Thumb");
            if (fb == wrist || !finger || n.EndsWith("_end")) continue;
            Vector3 axis = n.StartsWith("Thumb") ? new Vector3(0, 1, 0) : new Vector3(0, 0, 1);
            float curl = n.StartsWith("Thumb") ? 45 : 70;
            rig.poses.Add(new TrailerRig.Pose { bone = fb, local = true, t0 = t0, t1 = t1, rotA = fb.localRotation, rotB = fb.localRotation * Quaternion.AngleAxis(curl, axis), ease = Ease.Out });
        }
    }

    // Snaps a transform's scale wide-and-short and back at each pair of
    // times, like a hologram losing signal.
    private static void Glitch(TrailerRig rig, Transform t, Vector3 rest, float[] at)
    {
        Vector3 bad = new Vector3(rest.x * 1.25f, rest.y * 0.92f, rest.z);
        for (int i = 0; i < at.Length; i++)
        {
            Vector3 a = i % 2 == 0 ? rest : bad, b = i % 2 == 0 ? bad : rest;
            rig.moves.Add(new TrailerRig.Move { target = t, t0 = at[i], t1 = at[i] + 0.01f, scale = true, hold = i == 0, scaleA = a, scaleB = b, ease = Ease.Linear });
        }
        rig.moves.Add(new TrailerRig.Move { target = t, t0 = at[at.Length - 1] + 0.05f, t1 = at[at.Length - 1] + 0.06f, scale = true, hold = false, scaleA = bad, scaleB = rest, ease = Ease.Linear });
    }

    // A wet platform at y = 0.6 running along x, rails behind it at z = 6,
    // a holo station sign, rain and a skyline beyond.
    private static void StationSet(TrailerRig rig)
    {
        Material ground = Mat("IT_Ground", new Color(0.05f, 0.05f, 0.07f), Color.black, 0.4f, 0.8f);
        Material slab = Mat("CS_Platform", new Color(0.09f, 0.09f, 0.11f), Color.black, 0.4f, 0.85f);
        Material edge = Mat("CS_PlatformEdge", new Color(0.6f, 0.5f, 0.1f), new Color(0.9f, 0.7f, 0.1f), 0, 0.5f);
        Material rail = Mat("IT_Rail", new Color(0.3f, 0.3f, 0.34f), Color.black, 1.0f, 0.7f);
        Material poleM = Mat("IT_Pole", new Color(0.08f, 0.08f, 0.1f), Color.black, 0.8f, 0.4f);
        Material blockM = Mat("IT_Block", new Color(0.06f, 0.05f, 0.09f), Color.black, 0.1f, 0.3f);
        Material neonC = Mat("IT_NeonCyan", new Color(0.02f, 0.2f, 0.3f), new Color(0.2f, 2.0f, 3.0f), 0, 0.2f);
        Material lampM = Mat("CS_PlatformLamp", new Color(0.8f, 0.9f, 1.0f), new Color(1.6f, 1.9f, 2.4f), 0, 0.3f);
        Material signM = Mat("CS_StationSign", new Color(0.02f, 0.12f, 0.18f), new Color(0.05f, 0.3f, 0.45f), 0, 0.2f);

        Prim("Ground", PrimitiveType.Plane, null, new Vector3(0, -0.02f, 8), new Vector3(10, 1, 4), ground);
        Prim("Platform", PrimitiveType.Cube, null, new Vector3(0, 0.3f, -1.0f), new Vector3(60, 0.6f, 11.2f), slab);
        Prim("Edge", PrimitiveType.Cube, null, new Vector3(0, 0.605f, 4.3f), new Vector3(60, 0.01f, 0.25f), edge);
        for (int r = 0; r < 2; r++) Prim("Rail", PrimitiveType.Cube, null, new Vector3(0, 0.1f, 5.3f + r * 1.4f), new Vector3(120, 0.12f, 0.1f), rail);

        // Platform lamps, flickering, and the canopy posts.
        for (int i = 0; i < 6; i++)
        {
            float x = -12 + i * 5.0f;
            Prim("Post", PrimitiveType.Cylinder, null, new Vector3(x, 2.1f, 1.0f), new Vector3(0.12f, 1.5f, 0.12f), poleM);
            Prim("Lamp", PrimitiveType.Cube, null, new Vector3(x, 3.55f, 1.6f), new Vector3(0.18f, 0.06f, 1.4f), lampM);
            Light l = AddLight("PlatformLight" + i, LightType.Point, new Color(0.75f, 0.85f, 1.0f), 1.8f, new Vector3(x, 3.3f, 1.8f), 7);
            rig.lights.Add(new TrailerRig.LightAnim { light = l, t0 = 0, t1 = 99, intA = 1.8f, intB = 1.8f, flickerAmp = i == 2 ? 0.8f : 0.15f, flickerFreq = 8 + i, seed = i });
        }
        Prim("Canopy", PrimitiveType.Cube, null, new Vector3(0, 3.7f, 1.4f), new Vector3(40, 0.1f, 3.2f), poleM);

        // The sign: where this line goes.
        GameObject sign = Prim("Sign", PrimitiveType.Quad, null, new Vector3(-3.5f, 2.7f, 2.2f), new Vector3(2.4f, 0.6f, 1), signM);
        sign.transform.rotation = Quaternion.Euler(0, 20, 0);
        TextMeshPro st = MakeText("SignText", sign.transform, new Vector3(0, 0, -0.01f), Vector3.zero, 3.0f, new Vector2(22, 5), new Color(0.6f, 1.0f, 1.0f), TextAlignmentOptions.Center);
        st.transform.localScale = new Vector3(1.0f / 2.4f, 1.0f / 0.6f, 1) * 0.1f;
        st.text = "LINE 2  >  ITHACA";

        System.Random rnd = new System.Random(8);
        for (int i = 0; i < 36; i++)
        {
            float x = -70 + i * 4.0f + (float)rnd.NextDouble() * 2;
            float h = 10 + (float)rnd.NextDouble() * 30;
            Prim("Tower", PrimitiveType.Cube, null, new Vector3(x, h / 2, 26 + (float)rnd.NextDouble() * 14), new Vector3(3.5f, h, 4), blockM);
            Prim("Light", PrimitiveType.Quad, null, new Vector3(x, 3 + (float)rnd.NextDouble() * h * 0.7f, 23.9f), new Vector3(0.6f, 0.4f, 1), neonC);
        }
        Rain(new Vector3(0, 12, 4), new Vector3(30, 24, 0.1f));
        AddLight("Cold", LightType.Directional, new Color(0.5f, 0.55f, 0.9f), 0.3f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(40, 30, 0);
        AddLight("TrackGlow", LightType.Point, new Color(1.0f, 0.4f, 0.9f), 2.0f, new Vector3(0, 2.5f, 8.0f), 14);
    }

    // Three carriages along x (the IntroTrain look), the platform side at
    // z - 1.25. The middle carriage has a lit doorway at local x = 9.6.
    private static Transform MakeTrain(Vector3 pos, out Transform doorL, out Transform doorR)
    {
        Material body = Mat("IT_Body", new Color(0.12f, 0.12f, 0.16f), Color.black, 0.8f, 0.5f);
        Material win = Mat("IT_Window", new Color(0.3f, 0.35f, 0.5f), new Color(0.7f, 0.9f, 1.4f), 0, 0.3f);
        Material winP = Mat("IT_WindowPink", new Color(0.4f, 0.1f, 0.3f), new Color(1.6f, 0.3f, 1.0f), 0, 0.3f);
        Material stripe = Mat("IT_Stripe", new Color(0.4f, 0.05f, 0.25f), new Color(2.5f, 0.15f, 1.2f), 0, 0.3f);
        Material inside = Mat("CS_DoorInside", new Color(0.4f, 0.45f, 0.6f), new Color(0.5f, 0.6f, 0.9f), 0, 0.3f);
        Material panel = Mat("CS_DoorPanel", new Color(0.2f, 0.2f, 0.25f), Color.black, 0.8f, 0.6f);

        GameObject train = new GameObject("Train");
        train.transform.position = pos;
        Transform t = train.transform;
        for (int c = 0; c < 3; c++)
        {
            float cx = c * 9.6f;
            Prim("Carriage", PrimitiveType.Cube, t, new Vector3(cx, 1.95f, 0), new Vector3(9.2f, 2.6f, 2.5f), body);
            Prim("Stripe", PrimitiveType.Cube, t, new Vector3(cx, 0.95f, -1.26f), new Vector3(9.22f, 0.12f, 0.04f), stripe);
            for (int w = 0; w < 6; w++)
            {
                float wx = cx - 3.6f + w * 1.45f;
                if (c == 1 && Mathf.Abs(wx - cx) < 1.0f) continue;
                Prim("Window", PrimitiveType.Quad, t, new Vector3(wx, 2.3f, -1.27f), new Vector3(1.0f, 0.75f, 1), (w + c) % 2 == 0 ? win : winP);
            }
        }
        Prim("Doorway", PrimitiveType.Quad, t, new Vector3(9.6f, 1.75f, -1.27f), new Vector3(1.3f, 2.1f, 1), inside);
        doorL = Prim("DoorL", PrimitiveType.Cube, t, new Vector3(9.6f - 0.33f, 1.75f, -1.3f), new Vector3(0.66f, 2.1f, 0.04f), panel).transform;
        doorR = Prim("DoorR", PrimitiveType.Cube, t, new Vector3(9.6f + 0.33f, 1.75f, -1.3f), new Vector3(0.66f, 2.1f, 0.04f), panel).transform;
        AddLight("DoorGlow", LightType.Point, new Color(0.75f, 0.85f, 1.0f), 1.5f, pos + new Vector3(9.6f, 1.8f, -2.0f), 4).transform.SetParent(t, true);
        return t;
    }

    private static void Rain(Vector3 pos, Vector3 size)
    {
        GameObject rain = new GameObject("Rain");
        rain.transform.position = pos;
        rain.transform.rotation = Quaternion.Euler(90, 0, 0);
        ParticleSystem ps = rain.AddComponent<ParticleSystem>();
        var main = ps.main; main.startLifetime = 1.0f; main.startSpeed = 14; main.startSize = 0.01f; main.maxParticles = 4000; main.prewarm = true; main.loop = true;
        main.startColor = new Color(0.7f, 0.85f, 1.0f, 0.5f);
        var em = ps.emission; em.rateOverTime = 2500;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = size;
        var psr = rain.GetComponent<ParticleSystemRenderer>();
        psr.renderMode = ParticleSystemRenderMode.Stretch; psr.lengthScale = 3;
        psr.sharedMaterial = SpriteMat("H_Rain", Color.white);
    }

    // A row of towers with lit windows. Windows (and anything parented later)
    // are split left to right into `groups` districts that can be switched off.
    private static List<GameObject> Skyline(int seed, float zMin, float zMax, int count, float xMin, float xStep, Material block, Material[] lights, int groups)
    {
        var districts = new List<GameObject>();
        for (int g = 0; g < groups; g++) districts.Add(new GameObject("District" + g));

        System.Random rnd = new System.Random(seed);
        for (int i = 0; i < count; i++)
        {
            float x = xMin + i * xStep + (float)rnd.NextDouble() * 1.5f;
            float h = 6 + (float)rnd.NextDouble() * 22;
            float w = 3 + (float)rnd.NextDouble() * 3;
            float z = zMin + (float)rnd.NextDouble() * (zMax - zMin);
            Prim("Block", PrimitiveType.Cube, null, new Vector3(x, h / 2, z), new Vector3(w, h, 4), block);
            Transform group = districts[i * groups / count].transform;
            int wins = 2 + rnd.Next(6);
            for (int k = 0; k < wins; k++)
            {
                Prim("Win", PrimitiveType.Quad, group,
                    new Vector3(x + ((float)rnd.NextDouble() - 0.5f) * (w - 1), 1 + (float)rnd.NextDouble() * (h - 2), z - 2.02f),
                    new Vector3(0.5f, 0.7f, 1), lights[rnd.Next(lights.Length)]);
            }
        }
        return districts;
    }
}
