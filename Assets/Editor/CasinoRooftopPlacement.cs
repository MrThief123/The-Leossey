// COMP30019 - Graphics and Interaction
//
// COMP30019 -> Place Casino On Rooftop
// Run with Ep3_Casino open and the rooftop prop already placed in the scene.
// Rescales the rooftop so its recessed top deck fits the gameplay arena, moves
// the whole arena onto that deck under a single "Casino_Arena" root, and gives
// the deck a floor and invisible edge walls (the prop has no colliders).
// Idempotent: re-running just re-fits everything. It marks the scene dirty but
// does not save.

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CasinoRooftopPlacement
{
    private const string RooftopNamePrefix = "rooftop_1_hd_jfg_roblox_showcase_prop";
    private const string ArenaRootName     = "Casino_Arena";
    private const string BoundsName        = "Rooftop_Bounds";

    // Measured from the .glb mesh, in model units at instance scale 1:
    // the recessed floor is a 4.62 square at height 42.29; the surrounding rim
    // tops out at 42.54.
    private const float ModelFloorHeight = 42.29f;
    private const float ModelRimHeight   = 42.54f;
    private const float ModelFloorSize   = 4.62f;

    private const float RooftopScale = 5f;

    // Extents of the gameplay arena in its own space (Casino_Arena local).
    // x: door wall ends at +/-8.4. z: from Leo's start (-6, plus capsule radius)
    // to the far side of the door trigger zone.
    private const float ArenaMinZ = -6.3f;
    private const float ArenaMaxZ = 13.85f;
    private const float ArenaHalfWidth = 8.4f;

    private const float EdgeWallHeight    = 3f;
    private const float EdgeWallThickness = 1f;
    private const float PlaneMeshSize     = 10f;

    private static readonly string[] ArenaObjects =
    {
        "Ground", "Station1", "Station2", "Station3",
        "Casino_Diamond", "Casino_Door", "EVA", "Leo", "EpisodeCamera"
    };

    [MenuItem("COMP30019/Place Casino On Rooftop")]
    public static void Run()
    {
        var scene = SceneManager.GetActiveScene();

        var rooftop = FindRooftop(scene);
        if (rooftop == null) return;

        if (Quaternion.Angle(rooftop.rotation, Quaternion.Euler(-90f, 0f, 0f)) > 1f)
        {
            Debug.LogError(
                $"CasinoRooftopPlacement: '{rooftop.name}' rotation is {rooftop.eulerAngles}; " +
                "expected (-90, 0, 0). Measurements assume the imported orientation.");
            return;
        }

        Undo.SetCurrentGroupName("Place Casino On Rooftop");
        int undoGroup = Undo.GetCurrentGroup();

        Undo.RecordObject(rooftop, "Rescale rooftop");
        rooftop.localScale = Vector3.one * RooftopScale;

        float floorSize = ModelFloorSize * RooftopScale;
        Vector3 floorCentre = rooftop.position + Vector3.up * (ModelFloorHeight * RooftopScale);

        WarnIfBoundsDisagree(rooftop, floorCentre);

        float arenaCentreZ = (ArenaMinZ + ArenaMaxZ) * 0.5f;
        float arenaLength  = ArenaMaxZ - ArenaMinZ;
        float marginX = floorSize * 0.5f - ArenaHalfWidth;
        float marginZ = (floorSize - arenaLength) * 0.5f;
        if (marginX < 0f || marginZ < 0f)
        {
            Debug.LogWarning(
                $"CasinoRooftopPlacement: arena does not fit the deck " +
                $"(margin x {marginX:F2}, z {marginZ:F2}). Increase RooftopScale.");
        }

        var arena = GetOrCreateArenaRoot(scene);

        foreach (var name in ArenaObjects)
            Adopt(scene, arena.transform, name);

        // The root's own position is the arena's local origin; shift it so the
        // arena's centre lands on the middle of the deck.
        Undo.RecordObject(arena.transform, "Move arena");
        arena.transform.position = floorCentre - new Vector3(0f, 0f, arenaCentreZ);

        FitGround(arena.transform, floorSize, arenaCentreZ);
        BuildEdgeWalls(arena.transform, floorSize, arenaCentreZ);

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = arena;

        Debug.Log(
            $"CasinoRooftopPlacement: rooftop scale {RooftopScale}, deck {floorSize:F2} square " +
            $"at {floorCentre}. Arena margin: x {marginX:F2}, z {marginZ:F2}. " +
            "Save the scene when happy.");
    }

    private static Transform FindRooftop(Scene scene)
    {
        var matches = new List<Transform>();
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.StartsWith(RooftopNamePrefix)) matches.Add(t);
            }
        }

        // The model has child nodes that may share the prefix; the instance
        // root is the one with no matching ancestor.
        matches.RemoveAll(t => t.parent != null && t.parent.name.StartsWith(RooftopNamePrefix));

        if (matches.Count != 1)
        {
            Debug.LogError(
                $"CasinoRooftopPlacement: expected exactly one '{RooftopNamePrefix}*' in the open scene, " +
                $"found {matches.Count}. Open Ep3_Casino with the rooftop placed.");
            return null;
        }
        return matches[0];
    }

    private static void WarnIfBoundsDisagree(Transform rooftop, Vector3 floorCentre)
    {
        var renderers = rooftop.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;

        var bounds = renderers[0].bounds;
        foreach (var r in renderers) bounds.Encapsulate(r.bounds);

        float expectedTop = floorCentre.y + (ModelRimHeight - ModelFloorHeight) * RooftopScale;
        if (Mathf.Abs(bounds.max.y - expectedTop) > 0.02f * bounds.size.y ||
            Mathf.Abs(bounds.center.x - floorCentre.x) > 0.5f ||
            Mathf.Abs(bounds.center.z - floorCentre.z) > 0.5f)
        {
            Debug.LogWarning(
                $"CasinoRooftopPlacement: rooftop renderer bounds (max y {bounds.max.y:F2}, " +
                $"centre {bounds.center}) don't match the measured deck (top {expectedTop:F2}, " +
                $"centre {floorCentre}). Check the placement visually.");
        }
    }

    private static GameObject GetOrCreateArenaRoot(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name == ArenaRootName) return root;
        }

        var go = new GameObject(ArenaRootName);
        Undo.RegisterCreatedObjectUndo(go, "Create Casino_Arena");
        return go;
    }

    // Reparents a root-level scene object under the arena, keeping its current
    // position so its layout becomes the arena-local layout.
    private static void Adopt(Scene scene, Transform arena, string objectName)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != objectName) continue;
            // Root-level positions are the original origin-based layout, so
            // they become the arena-local layout verbatim.
            var t = root.transform;
            var pos = t.position;
            var rot = t.rotation;
            Undo.SetTransformParent(t, arena, "Parent to Casino_Arena");
            t.localPosition = pos;
            t.localRotation = rot;
            return;
        }

        if (arena.Find(objectName) == null)
            Debug.LogWarning($"CasinoRooftopPlacement: '{objectName}' not found in the scene; skipped.");
    }

    private static void FitGround(Transform arena, float floorSize, float arenaCentreZ)
    {
        var ground = arena.Find("Ground");
        if (ground == null) return;

        Undo.RecordObject(ground, "Fit ground");
        ground.localPosition = new Vector3(0f, 0f, arenaCentreZ);
        ground.localRotation = Quaternion.identity;
        float s = floorSize / PlaneMeshSize;
        ground.localScale = new Vector3(s, 1f, s);

        // Collider only: the rooftop's own texture is the visible floor.
        var renderer = ground.GetComponent<Renderer>();
        if (renderer != null)
        {
            Undo.RecordObject(renderer, "Hide ground");
            renderer.enabled = false;
        }

        if (ground.GetComponent<Collider>() == null)
            Undo.AddComponent<MeshCollider>(ground.gameObject);
    }

    private static void BuildEdgeWalls(Transform arena, float floorSize, float arenaCentreZ)
    {
        var old = arena.Find(BoundsName);
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        var parent = new GameObject(BoundsName);
        Undo.RegisterCreatedObjectUndo(parent, "Create Rooftop_Bounds");
        parent.transform.SetParent(arena, false);
        parent.transform.localPosition = new Vector3(0f, 0f, arenaCentreZ);

        float half = floorSize * 0.5f;
        float offset = half + EdgeWallThickness * 0.5f;
        float length = floorSize + EdgeWallThickness * 2f;
        float y = EdgeWallHeight * 0.5f;

        AddWall(parent.transform, "Wall_N", new Vector3(0f, y,  offset), new Vector3(length, EdgeWallHeight, EdgeWallThickness));
        AddWall(parent.transform, "Wall_S", new Vector3(0f, y, -offset), new Vector3(length, EdgeWallHeight, EdgeWallThickness));
        AddWall(parent.transform, "Wall_E", new Vector3( offset, y, 0f), new Vector3(EdgeWallThickness, EdgeWallHeight, length));
        AddWall(parent.transform, "Wall_W", new Vector3(-offset, y, 0f), new Vector3(EdgeWallThickness, EdgeWallHeight, length));
    }

    private static void AddWall(Transform parent, string name, Vector3 localPos, Vector3 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var col = go.AddComponent<BoxCollider>();
        col.size = size;
    }
}
