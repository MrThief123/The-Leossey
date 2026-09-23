// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52
//
// Editor-only tool: stamps out the Episode 2 greybox from Unity primitives.
// The train is pillars, slabs, passengers and billboards, so generating it is
// both quicker and easier to retune than
// placing thirty objects by hand -- change a constant below and run the menu
// item again.
//
//     Tools > Leossey > Build Ep2 Train Blockout
//
// Geometry only. Lighting, the camera rig and Leo's spawn are ordinary scene
// settings, authored once in the inspector like every other episode. Nothing
// here ships in the WebGL build: Unity strips anything under Assets/Editor.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class TrainBlockoutBuilder
{
    private const string RootName = "TrainBlockout";

    // The carriage runs along +Z: "toward the front of the train" is the
    // direction Leo walks for the whole episode.
    private const float CarriageLength = 110.0f;
    private const float CarriageStartZ = -30.0f;
    private const float CarriageHalfWidth = 1.8f;
    private const float CarriageHeight = 3.2f;

    // Window gap in the far wall, so the billboards show through.
    private const float SillHeight = 0.45f;
    private const float HeaderBase = 2.75f;
    private const float PillarSpacing = 5.0f;
    private const float PillarWidth = 0.28f;
    private const float WallThickness = 0.15f;

    // Deliberately tall slabs rather than neat panels: whatever slice of them
    // the window happens to frame, there is billboard there.
    // Enough panels to cover the whole train.
    private const int BillboardCount = 15;
    private const float BillboardSpacing = 11.0f;
    private const float BillboardWidth = 7.0f;
    private const float BillboardTall = 7.0f;
    private const float BillboardRowStartZ = CarriageStartZ - 20.0f;

    // Equal carriages with a doorway between each.
    private const int CarriageCount = 5;
    private const float DoorwayWidth = 1.3f;

    // Passengers thin out at the back and crowd toward the front: that
    // escalation is the difficulty curve, not decoration. Spacing shrinks by
    // a fixed ratio each step and is floored so they never fully block the way.
    private const float PassengerFirstGap = 6.5f;
    private const float PassengerGapDecay = 0.96f;
    private const float PassengerMinGap = 3.5f;
    private const int PassengerLimit = 48;

    // Grab radius reaches past the middle, so Leo has to weave.
    private const float PassengerAisleOffset = 0.85f;
    private const float PassengerRadius = 1.3f;

    // No passengers right next to a doorway.
    private const float PassengerGateClearance = 2.0f;

    private const string SurfaceMaterialPath = "Assets/Materials/TrainSurface.mat";
    private const string HologramMaterialPath = "Assets/Materials/HologramBillboard.mat";
    private const string PassengerMaterialPath = "Assets/Materials/Passenger.mat";
    private const string PhoneMaterialPath = "Assets/Materials/PassengerPhone.mat";

    [MenuItem("Tools/Leossey/Build Ep2 Train Blockout")]
    public static void Build()
    {
        var surface = Load(SurfaceMaterialPath);
        var hologram = Load(HologramMaterialPath);
        if (surface == null || hologram == null) return;

        // #8C8F94, the GDD's "Dust" swatch -- its stated job is keeping
        // silhouettes visible against the background, which is exactly what a
        // passenger has to do against a concrete floor in a dark carriage.
        var passenger = LoadOrCreate(PassengerMaterialPath, new Color(0.549f, 0.561f, 0.580f, 1.0f));

        // Cyan phone so passengers don't look like Leo.
        var phone = LoadOrCreate(PhoneMaterialPath, new Color(0.247f, 0.878f, 0.910f, 1.0f), "Unlit/Color");

        // Idempotent: running twice replaces the blockout rather than stacking
        // a second carriage on top of the first.
        var existing = Find(RootName);
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build Train Blockout");

        BuildCarriage(root.transform, surface);
        BuildGates(root.transform, surface);
        BuildPassengers(root.transform, passenger, phone);
        BuildBillboards(root.transform, hologram);
        ReuseTemplateGround(surface);

        // The rules live on their own object so the timer and goal can be
        // retuned in the inspector without touching this file.
        var episode = new GameObject("Episode");
        episode.transform.SetParent(root.transform, false);
        var rules = new SerializedObject(episode.AddComponent<TrainEpisode>());
        rules.FindProperty("goalZ").floatValue = CarriageStartZ + CarriageLength - 4.0f;
        rules.ApplyModifiedPropertiesWithoutUndo();

        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Ep2 train blockout rebuilt.");
    }

    private static void BuildCarriage(Transform parent, Material surface)
    {
        var carriage = new GameObject("Carriage");
        carriage.transform.SetParent(parent, false);

        var centreZ = CarriageStartZ + CarriageLength * 0.5f;

        // Floor, sunk by half its thickness so the walkable surface sits at
        // y = 0 and the CharacterController doesn't spawn inside it.
        Slab(carriage.transform, "Floor", surface,
            new Vector3(0.0f, -0.1f, centreZ),
            new Vector3(CarriageHalfWidth * 2.0f, 0.2f, CarriageLength));

        // Far wall: full height, window band left open.
        Slab(carriage.transform, "Wall_Far_Sill", surface,
            new Vector3(CarriageHalfWidth, SillHeight * 0.5f, centreZ),
            new Vector3(WallThickness, SillHeight, CarriageLength));

        Slab(carriage.transform, "Wall_Far_Header", surface,
            new Vector3(CarriageHalfWidth, (HeaderBase + CarriageHeight) * 0.5f, centreZ),
            new Vector3(WallThickness, CarriageHeight - HeaderBase, CarriageLength));

        for (var i = 0; i <= Mathf.FloorToInt(CarriageLength / PillarSpacing); i++)
        {
            Slab(carriage.transform, $"Wall_Far_Pillar_{i:00}", surface,
                new Vector3(CarriageHalfWidth, (SillHeight + HeaderBase) * 0.5f,
                            CarriageStartZ + i * PillarSpacing),
                new Vector3(WallThickness, HeaderBase - SillHeight, PillarWidth));
        }

        // Near wall: sill only, and no ceiling. The camera sits off to -X and
        // above, so either would stand between it and the carriage. Cutting
        // them away is the usual fix and still reads as an enclosed space.
        Slab(carriage.transform, "Wall_Near_Sill", surface,
            new Vector3(-CarriageHalfWidth, SillHeight * 0.5f, centreZ),
            new Vector3(WallThickness, SillHeight, CarriageLength));

        Slab(carriage.transform, "GrabRail", surface,
            new Vector3(0.0f, CarriageHeight - 0.4f, centreZ),
            new Vector3(0.07f, 0.07f, CarriageLength));
    }


    private static void BuildGates(Transform parent, Material surface)
    {
        var gates = new GameObject("Gates");
        gates.transform.SetParent(parent, false);

        var panelWidth = CarriageHalfWidth - DoorwayWidth * 0.5f;
        var panelCentre = DoorwayWidth * 0.5f + panelWidth * 0.5f;

        for (var i = 1; i < CarriageCount; i++)
        {
            for (var side = -1; side <= 1; side += 2)
            {
                Slab(gates.transform, $"Gate_{i:00}_{(side < 0 ? "L" : "R")}", surface,
                    new Vector3(side * panelCentre, CarriageHeight * 0.5f, GateZ(i)),
                    new Vector3(panelWidth, CarriageHeight, 0.2f));
            }
        }
    }

    private static float GateZ(int i)
    {
        return CarriageStartZ + i * CarriageLength / CarriageCount;
    }

    private static void BuildPassengers(Transform parent, Material surface, Material phone)
    {
        var passengers = new GameObject("Passengers");
        passengers.transform.SetParent(parent, false);

        var z = CarriageStartZ + 7.0f;
        var gap = PassengerFirstGap;
        var placed = 0;

        while (z < CarriageStartZ + CarriageLength - 6.0f && placed < PassengerLimit)
        {
            for (var i = 1; i < CarriageCount; i++)
            {
                if (Mathf.Abs(z - GateZ(i)) < PassengerGateClearance)
                {
                    z = GateZ(i) + PassengerGateClearance;
                }
            }

            // Alternate sides of the aisle so there is always a way past, and
            // the player is weaving rather than walking a straight line.
            var side = placed % 2 == 0 ? -1.0f : 1.0f;

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = $"Passenger_{placed:00}";
            body.transform.SetParent(passengers.transform, false);
            body.transform.position = new Vector3(side * PassengerAisleOffset, 0.9f, z);
            body.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
            body.GetComponent<MeshRenderer>().sharedMaterial = surface;

            // Phone at chest height, facing the aisle.
            var handset = GameObject.CreatePrimitive(PrimitiveType.Cube);
            handset.name = "Phone";
            handset.transform.position = new Vector3(side * (PassengerAisleOffset - 0.4f), 1.3f, z);
            handset.transform.localScale = new Vector3(0.12f, 0.3f, 0.22f);
            handset.transform.SetParent(body.transform, true);
            Object.DestroyImmediate(handset.GetComponent<Collider>());
            handset.GetComponent<MeshRenderer>().sharedMaterial = phone;

            var hazard = body.AddComponent<ContactHazard>();
            var serialised = new SerializedObject(hazard);

            // Spread the crowd across the cycle so they reach one at a time.
            serialised.FindProperty("phase").floatValue = placed * 0.43f;

            serialised.FindProperty("radius").floatValue = PassengerRadius;
            serialised.ApplyModifiedPropertiesWithoutUndo();

            Undo.RegisterCreatedObjectUndo(body, "Build Train Blockout");

            gap = Mathf.Max(PassengerMinGap, gap * PassengerGapDecay);
            z += gap;
            placed++;
        }

        Debug.Log($"Placed {placed} passengers.");
    }
    private static void BuildBillboards(Transform parent, Material hologram)
    {
        var billboards = new GameObject("Billboards");
        billboards.transform.SetParent(parent, false);

        for (var i = 0; i < BillboardCount; i++)
        {
            var panel = GameObject.CreatePrimitive(PrimitiveType.Quad);
            panel.name = $"Billboard_{i:00}";
            panel.transform.SetParent(billboards.transform, false);

            // Staggered depth so the row doesn't read as one flat wall, and
            // yawed off square because a panel exactly perpendicular to the
            // carriage gets almost no fresnel response.
            panel.transform.position = new Vector3(
                10.0f + (i % 3) * 4.0f,
                BillboardTall * 0.5f - 1.2f,
                BillboardRowStartZ + i * BillboardSpacing);
            panel.transform.rotation = Quaternion.Euler(0.0f, -90.0f + (i % 2 == 0 ? 16.0f : -12.0f), 0.0f);
            panel.transform.localScale = new Vector3(BillboardWidth, BillboardTall, 1.0f);

            // Background dressing only -- the GDD is explicit that billboards
            // never block, detect or fail Leo.
            Object.DestroyImmediate(panel.GetComponent<Collider>());
            panel.GetComponent<MeshRenderer>().sharedMaterial = hologram;

            var billboard = panel.AddComponent<Billboard>();
            var serialised = new SerializedObject(billboard);
            serialised.FindProperty("rowStart").floatValue = BillboardRowStartZ;
            serialised.FindProperty("span").floatValue = BillboardCount * BillboardSpacing;
            serialised.ApplyModifiedPropertiesWithoutUndo();

            Undo.RegisterCreatedObjectUndo(panel, "Build Train Blockout");
        }
    }

    // Every other episode keeps the template's Ground plane -- Ep 4 has one
    // too -- so Episode 2 reuses it as the trackside ground rather than adding
    // a second floor object under a different name. The built-in Plane
    // primitive is 10 units across at scale 1.
    private static void ReuseTemplateGround(Material surface)
    {
        var ground = Find("Ground");
        if (ground == null)
        {
            Debug.LogWarning("No Ground object in this scene -- skipped.");
            return;
        }

        Undo.RecordObject(ground, "Reuse Ground as trackside");
        Undo.RecordObject(ground.transform, "Reuse Ground as trackside");

        ground.SetActive(true);
        ground.transform.SetPositionAndRotation(
            new Vector3(12.0f, -0.25f, CarriageStartZ + CarriageLength * 0.5f), Quaternion.identity);
        ground.transform.localScale = new Vector3(9.0f, 1.0f, (CarriageLength + 120.0f) / 10.0f);

        var renderer = ground.GetComponent<MeshRenderer>();
        if (renderer == null) return;

        Undo.RecordObject(renderer, "Reuse Ground as trackside");
        renderer.sharedMaterial = surface;
    }

    private static GameObject Slab(Transform parent, string name, Material material,
        Vector3 position, Vector3 scale)
    {
        var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
        slab.name = name;
        slab.transform.SetParent(parent, false);
        slab.transform.position = position;
        slab.transform.localScale = scale;
        slab.GetComponent<MeshRenderer>().sharedMaterial = material;
        Undo.RegisterCreatedObjectUndo(slab, "Build Train Blockout");
        return slab;
    }

    // GameObject.Find skips inactive objects, and the template's Ground starts
    // out switched off, so the scene roots are walked instead.
    private static GameObject Find(string name)
    {
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == name) return root;
        }

        return null;
    }

    // The surface and hologram materials are authored assets; the passenger
    // one is pure greybox tint, so it is made on demand rather than being one
    // more thing to hand-create before the tool will run.
    private static Material LoadOrCreate(string path, Color colour, string shader = "Standard")
    {
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        var material = new Material(Shader.Find(shader)) { color = colour };
        material.SetFloat("_Glossiness", 0.1f);
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
        return material;
    }

    private static Material Load(string path)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Debug.LogError($"Material missing at {path}.");
        }

        return material;
    }
}
