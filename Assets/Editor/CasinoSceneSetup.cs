// COMP30019 - Graphics and Interaction
//
// Run this once from Unity: COMP30019 → Setup Casino Scene
// Open Ep3_Casino first, then run. Idempotent — re-running cleans up and
// re-creates all casino objects, so run it any time the layout needs resetting.
// All coordinates below are arena-local: if a "Casino_Arena" root exists (made
// by COMP30019 → Place Casino On Rooftop) the stations, diamond and door are
// built under it and move with it; otherwise they are placed at the world origin.
//
// Layout (Leo starts at z = -6, facing +Z):
//
//                     [Station 3]           z = 6.5
//
//              [NW wall]   [NE wall]
//           [W]     diamond hollow    [E]   z = 3 (diamond centre)
//              [SW wall]   [SE wall]
//
//   [Station 1]                [Station 2]  z = 0
//
//          ====[wall]==[DOOR]==[wall]====   z = 9 (back wall / exit)
//
// The door blocker (fills the doorway) is hidden by CasinoFogController as
// soon as clarity reaches 1 (all three stations solved).

using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class CasinoSceneSetup
{
    private const string MaterialPath  = "Assets/Materials/CasinoMindFog.mat";
    private const string ArenaRootName = "Casino_Arena";

    // Casino accent colour: purple #8A4FD1
    private static readonly Color Accent      = new Color(0.54f, 0.31f, 0.82f);
    private static readonly Color DoorColour  = new Color(0.25f, 0.14f, 0.40f);
    private static readonly Color WallColour  = new Color(0.30f, 0.18f, 0.48f);

    [MenuItem("COMP30019/Setup Casino Scene")]
    public static void Run()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (mat == null)
        {
            Debug.LogError(
                $"CasinoSceneSetup: material not found at {MaterialPath}.");
            return;
        }

        RemoveExisting();

        // ── 1. Fog overlay canvas ─────────────────────────────────────────
        CreateFogCanvas(mat);

        // ── 2. Match stations (layer 8 = PlayerController's interact layer) ──
        // Triangle layout: two side stations and one at the far end.
        var s1 = CreateStation("Station1", new Vector3(-5f,  0.5f, 0f),  0);
        var s2 = CreateStation("Station2", new Vector3( 5f,  0.5f, 0f),  1);
        var s3 = CreateStation("Station3", new Vector3( 0f,  0.5f, 9.0f), 2);

        // ── 3. Hollow diamond decoration (centred at z = 3) ───────────────
        CreateDiamond();

        // ── 4. Back wall with door blocker + trigger zone ─────────────────
        GameObject trigger;
        var blocker = CreateDoor(out trigger);

        // ── 5. CasinoManager ──────────────────────────────────────────────
        var manager = new GameObject("CasinoManager");
        var ctrl    = manager.AddComponent<CasinoFogController>();

        var so = new SerializedObject(ctrl);
        so.FindProperty("fogMaterial")        .objectReferenceValue = mat;
        so.FindProperty("station1Transform")  .objectReferenceValue = s1.transform;
        so.FindProperty("station2Transform")  .objectReferenceValue = s2.transform;
        so.FindProperty("station3Transform")  .objectReferenceValue = s3.transform;
        so.FindProperty("doorBlocker")        .objectReferenceValue = blocker;
        so.FindProperty("doorTrigger")        .objectReferenceValue =
            trigger.GetComponent<DoorTrigger>();
        so.ApplyModifiedProperties();

        WireStation(s1, ctrl, 0);
        WireStation(s2, ctrl, 1);
        WireStation(s3, ctrl, 2);

        // If the arena has been placed on the rooftop (COMP30019 → Place Casino
        // On Rooftop), the layout above is in arena-local space.
        AdoptIntoArena(s1);
        AdoptIntoArena(s2);
        AdoptIntoArena(s3);
        AdoptIntoArena(GameObject.Find("Casino_Diamond"));
        AdoptIntoArena(GameObject.Find("Casino_Door"));

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log(
            "CasinoSceneSetup: done.\n" +
            "ACTION REQUIRED: drag the PauseMenu GameObject into\n" +
            "CasinoManager → CasinoFogController → Game Flow, then save.");
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static void CreateFogCanvas(Material mat)
    {
        var canvasGO = new GameObject("FogCanvas");
        var canvas   = canvasGO.AddComponent<Canvas>();
        canvas.renderMode  = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -10; // behind HUD canvas (order 0)

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode        = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        var imageGO = new GameObject("FogOverlay");
        imageGO.transform.SetParent(canvasGO.transform, false);

        var rt        = imageGO.AddComponent<RectTransform>();
        rt.anchorMin  = Vector2.zero;
        rt.anchorMax  = Vector2.one;
        rt.offsetMin  = Vector2.zero;
        rt.offsetMax  = Vector2.zero;

        imageGO.AddComponent<CanvasRenderer>();

        var img            = imageGO.AddComponent<Image>();
        img.material       = mat;
        img.color          = Color.white;
        img.raycastTarget  = false;
    }

    private static GameObject CreateStation(string name, Vector3 pos, int index)
    {
        var go   = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name  = name;
        go.transform.position = pos;
        go.transform.localScale = new Vector3(1f, 1f, 1f);

        // Must match PlayerController.interactableLayers (m_Bits: 256 = Layer 8).
        go.layer = 8;

        Tint(go, Accent);
        go.AddComponent<CasinoPuzzleStation>();
        AddStationProps(go, index);
        return go;
    }

    // Lets a player tell the three games apart before interacting. Props are
    // collider-free children of the station cube.
    //   0: three cups on the cube      1: round card table      2: slot cabinet
    private static void AddStationProps(GameObject station, int index)
    {
        var existing = station.transform.Find("Props");
        if (existing != null) Object.DestroyImmediate(existing.gameObject);

        var props = new GameObject("Props");
        props.transform.SetParent(station.transform, false);

        // Cube top is at local y = 0.5.
        switch (index)
        {
            case 0:
                for (var i = -1; i <= 1; i++)
                {
                    AddProp(props, PrimitiveType.Cylinder, $"Cup{i + 1}",
                        new Vector3(i * 0.32f, 0.72f, 0f), new Vector3(0.26f, 0.22f, 0.26f), Accent);
                }
                break;

            case 1:
                AddProp(props, PrimitiveType.Cylinder, "Table",
                    new Vector3(0f, 0.56f, 0f), new Vector3(1.7f, 0.06f, 1.7f), WallColour);
                AddProp(props, PrimitiveType.Cube, "Card",
                    new Vector3(-0.25f, 0.63f, 0.1f), new Vector3(0.28f, 0.02f, 0.4f), new Color(0.93f, 0.93f, 0.96f));
                AddProp(props, PrimitiveType.Cube, "Card2",
                    new Vector3(0.2f, 0.63f, -0.05f), new Vector3(0.28f, 0.02f, 0.4f), new Color(0.93f, 0.93f, 0.96f));
                break;

            default:
                AddProp(props, PrimitiveType.Cube, "Cabinet",
                    new Vector3(0f, 1.3f, 0f), new Vector3(0.9f, 1.6f, 0.7f), DoorColour);
                AddProp(props, PrimitiveType.Cube, "Reels",
                    new Vector3(0f, 1.55f, -0.36f), new Vector3(0.7f, 0.4f, 0.04f), Accent);
                AddProp(props, PrimitiveType.Cylinder, "Lever",
                    new Vector3(0.55f, 1.4f, 0f), new Vector3(0.08f, 0.3f, 0.08f), new Color(0.8f, 0.2f, 0.28f));
                break;
        }
    }

    private static void AddProp(GameObject parent, PrimitiveType type, string label,
        Vector3 localPos, Vector3 localScale, Color colour)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = label;
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;

        Object.DestroyImmediate(go.GetComponent<Collider>());
        Tint(go, colour);
    }

    [MenuItem("COMP30019/Add Casino Station Props")]
    public static void AddPropsToExistingStations()
    {
        for (var i = 0; i < 3; i++)
        {
            var station = GameObject.Find($"Station{i + 1}");
            if (station == null)
            {
                Debug.LogWarning($"CasinoSceneSetup: Station{i + 1} not found in the open scene.");
                continue;
            }

            AddStationProps(station, i);
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }

    // Hollow diamond: 4 thin wall panels at 45° angles.
    // Diamond centre (0, 0, 3), radius 2.5.
    //   N = (0, 0, 5.5)   E = (2.5, 0, 3)
    //   S = (0, 0, 0.5)   W = (-2.5, 0, 3)
    private static void CreateDiamond()
    {
        var parent = new GameObject("Casino_Diamond");

        // Each wall connects two adjacent corners of the diamond.
        // Centre of wall = midpoint of the two corners.
        // Length = distance between corners (2.5√2 ≈ 3.54 for this diamond).
        // Rotation Y is the bearing of the wall direction.
        //
        //  NE wall:  N(0,5.5) → E(2.5,3)   bearing ~135°
        //  SE wall:  E(2.5,3) → S(0,0.5)   bearing ~225°
        //  SW wall:  S(0,0.5) → W(-2.5,3)  bearing ~315°
        //  NW wall:  W(-2.5,3) → N(0,5.5)  bearing ~45°

        const float wallLen   = 3.54f;
        const float wallThick = 0.22f;
        const float wallH     = 1.4f;

        CreateWall(parent, "NE", new Vector3( 1.25f, wallH * 0.5f,  4.25f), 135f, wallThick, wallH, wallLen);
        CreateWall(parent, "SE", new Vector3( 1.25f, wallH * 0.5f,  1.75f), 225f, wallThick, wallH, wallLen);
        CreateWall(parent, "SW", new Vector3(-1.25f, wallH * 0.5f,  1.75f), 315f, wallThick, wallH, wallLen);
        CreateWall(parent, "NW", new Vector3(-1.25f, wallH * 0.5f,  4.25f),  45f, wallThick, wallH, wallLen);
    }

    private static void CreateWall(GameObject parent, string label,
        Vector3 centre, float bearingY, float thick, float height, float length)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = $"DiamondWall_{label}";
        go.transform.SetParent(parent.transform);
        go.transform.position    = centre;
        go.transform.rotation    = Quaternion.Euler(0f, bearingY, 0f);
        go.transform.localScale  = new Vector3(thick, height, length);
        Tint(go, WallColour);
    }

    // Back wall with a door opening in the centre.
    // Returns the door blocker and (via out) the invisible trigger zone.
    private static GameObject CreateDoor(out GameObject triggerZone)
    {
        var parent = new GameObject("Casino_Door");

        const float doorW     = 2.2f;
        const float doorH     = 2.4f;
        const float wallH     = 3.0f;
        const float wallZ     = 13.0f;
        const float wallThick = 0.3f;

        CreateBox(parent, "WallLeft",
            new Vector3(-4.6f, wallH * 0.5f, wallZ),
            new Vector3(7.6f, wallH, wallThick), WallColour);

        CreateBox(parent, "WallRight",
            new Vector3( 4.6f, wallH * 0.5f, wallZ),
            new Vector3(7.6f, wallH, wallThick), WallColour);

        CreateBox(parent, "DoorLintel",
            new Vector3(0f, doorH + 0.15f, wallZ),
            new Vector3(doorW + 0.3f, 0.3f, wallThick), WallColour);

        CreateBox(parent, "DoorPillarL",
            new Vector3(-doorW * 0.5f - 0.15f, doorH * 0.5f, wallZ),
            new Vector3(0.3f, doorH, wallThick), DoorColour);

        CreateBox(parent, "DoorPillarR",
            new Vector3( doorW * 0.5f + 0.15f, doorH * 0.5f, wallZ),
            new Vector3(0.3f, doorH, wallThick), DoorColour);

        // Blocker fills the opening until all stations are cleared.
        var blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blocker.name = "DoorBlocker";
        blocker.transform.SetParent(parent.transform);
        blocker.transform.position   = new Vector3(0f, doorH * 0.5f, wallZ);
        blocker.transform.localScale = new Vector3(doorW, doorH, wallThick);
        Tint(blocker, DoorColour);

        // Invisible trigger zone just past the wall plane. Starts disabled;
        // CasinoFogController enables it when the door blocker is removed.
        // Sized to match the door opening so only passing through fires it.
        var tz = new GameObject("DoorTriggerZone");
        tz.transform.SetParent(parent.transform);
        tz.transform.position = new Vector3(0f, doorH * 0.5f, wallZ + 0.6f);
        var col         = tz.AddComponent<BoxCollider>();
        col.isTrigger   = true;
        col.size        = new Vector3(doorW, doorH, 0.5f);
        tz.AddComponent<DoorTrigger>();
        tz.SetActive(false); // enabled by CasinoFogController on completion

        triggerZone = tz;
        return blocker;
    }

    private static void CreateBox(GameObject parent, string label,
        Vector3 pos, Vector3 scale, Color colour)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = label;
        go.transform.SetParent(parent.transform);
        go.transform.position   = pos;
        go.transform.localScale = scale;
        Tint(go, colour);
    }

    private static void WireStation(GameObject station, CasinoFogController ctrl, int idx)
    {
        var ps = station.GetComponent<CasinoPuzzleStation>();
        var so = new SerializedObject(ps);
        so.FindProperty("fogController") .objectReferenceValue = ctrl;
        so.FindProperty("stationIndex")  .intValue = idx;
        so.ApplyModifiedProperties();
    }

    private static void Tint(GameObject go, Color colour)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = new Material(r.sharedMaterial)
            { color = colour };
    }

    // Parents a freshly built object under Casino_Arena, keeping its current
    // position as the arena-local position. No-op if there is no arena root.
    private static void AdoptIntoArena(GameObject go)
    {
        var arena = GameObject.Find(ArenaRootName);
        if (arena == null || go == null) return;
        go.transform.SetParent(arena.transform, false);
    }

    private static void RemoveExisting()
    {
        foreach (var name in new[]
        {
            "FogCanvas", "CasinoManager",
            "Station1", "Station2", "Station3",
            "Casino_Diamond", "Casino_Door"
        })
        {
            var existing = GameObject.Find(name);
            if (existing != null) Object.DestroyImmediate(existing);
        }
    }
}
