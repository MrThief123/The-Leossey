// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
// Thickens the crowd in Ep2_Train without rebuilding the scene.
//
//     Tools > Leossey > Thicken Ep2 Passengers
//
// Deliberately NOT part of TrainBlockoutBuilder: that tool deletes and
// regenerates the whole blockout, which would throw away the imported train
// art, the longer carriage and the phone props. This one only adds, it clones
// an existing passenger so every copy inherits the same mesh, material, phone
// child and hazard tuning, and it removes its own previous additions first so
// it can be re-run while tuning.
//
// Two rules shape where the extras go.
//
// Escalation: the GDD calls rising density the difficulty curve for this
// episode, so spacing tightens from the rear of the train to the front.
//
// Crowding: a passenger's reach covers the aisle from its own side to 1.3 m
// past the centre line, so two on opposite sides close together leave no lane
// and the grab cannot be dodged. That is deliberate at the front. A grab costs
// time rather than killing, so a packed carriage reads as the crowd closing in
// and charges the player seconds for pushing through -- which is the point of
// the Sirens. The only hard floor is that bodies must not overlap.

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TrainPassengerDensity
{
    private const string ExtraPrefix = "Passenger_Extra_";

    // Target metres between passengers at the rear of the train and at the
    // front. The rear stays close to what it was; the front is where the
    // extras land.
    private const float SpacingAtBack = 4.6f;
    private const float SpacingAtFront = 1.8f;

    // Bodies are ~0.7 m across, so this is the physical floor rather than a
    // design one.
    private const float MinSeparation = 1.35f;

    private const float AisleOffset = 0.85f;

    [MenuItem("Tools/Leossey/Thicken Ep2 Passengers")]
    public static void Thicken()
    {
        var all = Object.FindObjectsByType<ContactHazard>(FindObjectsSortMode.None)
            .Where(h => h.name.StartsWith("Passenger"))
            .Select(h => h.gameObject)
            .ToList();

        // Idempotent: clear what this tool added last time, so re-running
        // retunes rather than stacking a second crowd on the first.
        foreach (var extra in all.Where(g => g.name.StartsWith(ExtraPrefix)).ToList())
        {
            Undo.DestroyObjectImmediate(extra);
        }

        var original = all
            .Where(g => !g.name.StartsWith(ExtraPrefix))
            .OrderBy(g => g.transform.position.z)
            .ToList();

        if (original.Count < 2)
        {
            Debug.LogError("Need the original passengers in the open scene -- is Ep2_Train loaded?");
            return;
        }

        var template = original[0];
        var parent = template.transform.parent;
        var y = template.transform.position.y;

        var backZ = original.First().transform.position.z;
        var frontZ = original.Last().transform.position.z;

        // Everyone currently standing, as (z, side).
        var placed = original
            .Select(g => (z: g.transform.position.z, side: Mathf.Sign(g.transform.position.x)))
            .ToList();

        var added = 0;

        // Walk the gaps between the passengers already standing, rather than
        // marching a fixed step down the carriage: a blind march lands most of
        // its slots on top of someone and gets skipped, which is why an
        // earlier version of this added nothing at all.
        var anchors = placed.OrderBy(p => p.z).ToList();

        for (var i = 0; i < anchors.Count - 1; i++)
        {
            var from = anchors[i].z;
            var to = anchors[i + 1].z;
            var gap = to - from;

            var target = Mathf.Lerp(
                SpacingAtBack, SpacingAtFront,
                Mathf.InverseLerp(backZ, frontZ, (from + to) * 0.5f));

            var count = Mathf.Max(0, Mathf.RoundToInt(gap / target) - 1);

            for (var k = 1; k <= count; k++)
            {
                var z = from + gap * k / (count + 1.0f);

                var side = ChooseSide(placed, z);
                if (side == 0.0f) continue;

                var copy = Object.Instantiate(template, parent);
                copy.name = $"{ExtraPrefix}{added:00}";
                copy.transform.position = new Vector3(side * AisleOffset, y, z);

                // A fresh phase, stepped by an amount sharing no factor with
                // the 0.43 the original crowd used, or the new arrivals lunge
                // in time with the old ones.
                var hazard = copy.GetComponent<ContactHazard>();
                if (hazard != null)
                {
                    var serialised = new SerializedObject(hazard);
                    serialised.FindProperty("phase").floatValue = (added * 0.31f) % 2.4f;
                    serialised.ApplyModifiedPropertiesWithoutUndo();
                }

                Undo.RegisterCreatedObjectUndo(copy, "Thicken Ep2 Passengers");
                placed.Add((z, side));
                added++;
            }
        }

        Debug.Log($"Added {added} passengers ({original.Count} -> {original.Count + added}). "
                  + "Save the scene to keep them.");
    }

    // Prefers the side opposite the nearest neighbour so the player weaves,
    // and falls back to the other side if a body is already there. 0 means
    // both are occupied and the slot is skipped.
    private static float ChooseSide(List<(float z, float side)> placed, float z)
    {
        // Prefer the side opposite the nearest neighbour, so the player is
        // made to weave rather than hold one wall the whole way.
        var nearest = placed.OrderBy(p => Mathf.Abs(p.z - z)).First();
        var preferred = -nearest.side;

        if (Fits(placed, z, preferred)) return preferred;
        if (Fits(placed, z, -preferred)) return -preferred;
        return 0.0f;
    }

    private static bool Fits(List<(float z, float side)> placed, float z, float side)
    {
        // Only same-side neighbours can physically collide; someone across
        // the aisle is never in the way.
        return !placed.Any(other =>
            Mathf.Approximately(other.side, side) && Mathf.Abs(other.z - z) < MinSeparation);
    }
}
