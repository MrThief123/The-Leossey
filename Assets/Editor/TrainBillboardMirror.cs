// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
//     Tools > Leossey > Mirror Ep2 Billboards
//
// Every trackside billboard sits on the +X side of the line, so the left half
// of the frame is empty sky. The Ep2 camera runs at yaw 0, straight down the
// carriage, which makes the two sides equally visible -- there is no reason
// for the city to only exist on one side.
//
// Mirrors rather than adds: each copy is the reflection of a real billboard
// across the track, so spacing and depth stay the same and the row reads as
// one city rather than two unrelated rows. Idempotent.

using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TrainBillboardMirror
{
    private const string MirrorPrefix = "Billboard_L_";

    // Pushes the mirrored row along the track so left and right billboards
    // don't arrive in pairs, which reads as scenery on a conveyor.
    private const float StaggerZ = 5.5f;

    [MenuItem("Tools/Leossey/Mirror Ep2 Billboards")]
    public static void Mirror()
    {
        var group = GameObject.Find("Billboards");
        if (group == null)
        {
            Debug.LogError("No Billboards group in the scene -- is Ep2_Train open?");
            return;
        }

        var all = group.GetComponentsInChildren<Transform>(true)
            .Where(t => t.name.StartsWith("Billboard_"))
            .ToList();

        // Split before destroying: reading .name on a destroyed object throws,
        // so filtering the same list afterwards fails on any re-run.
        var mirrors = all.Where(t => t.name.StartsWith(MirrorPrefix))
            .Select(t => t.gameObject).ToList();

        var originals = all
            .Where(t => !t.name.StartsWith(MirrorPrefix) && t.position.x > 0.0f)
            .OrderBy(t => t.position.z)
            .ToList();

        foreach (var old in mirrors)
        {
            Undo.DestroyObjectImmediate(old);
        }

        if (originals.Count == 0)
        {
            Debug.LogError("No right-hand billboards found to mirror.");
            return;
        }

        var made = 0;
        foreach (var source in originals)
        {
            var copy = Object.Instantiate(source.gameObject, source.parent);
            copy.name = $"{MirrorPrefix}{made:00}";

            var position = source.position;
            copy.transform.position = new Vector3(-position.x, position.y, position.z + StaggerZ);

            // Reflecting across the track negates the yaw, so the panel still
            // faces the train instead of showing the city its back.
            var euler = source.eulerAngles;
            copy.transform.rotation = Quaternion.Euler(euler.x, -euler.y, euler.z);

            Undo.RegisterCreatedObjectUndo(copy, "Mirror Ep2 Billboards");
            made++;
        }

        Debug.Log($"Mirrored {made} billboards onto the left of the track. Save the scene to keep them.");
    }
}
