// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
// Sets the crowd in Ep2_Train without rebuilding the scene.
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
// Two rules shape the crowd.
//
// THE AISLE MUST STAY OPEN. A passenger standing at x = +/-0.85 reaches
// `radius` metres, so it denies the centre line for sqrt(r^2 - 0.85^2) either
// side of itself in z. Two passengers on OPPOSITE sides closer together than
// twice that distance therefore seal the carriage completely: there is no
// line through them at any speed. Now that a grab ends the run rather than
// costing seconds, a sealed aisle is not "hard", it is an unwinnable room.
// Every one of the eight sealed points measured in the old crowd sat in the
// front two sections, and every one was caused by this tool preferring the
// side OPPOSITE the nearest neighbour -- the rule meant to make the player
// weave is exactly the rule that walls them in once spacing gets tight.
//
// TARGETS ARE PER SECTION, not a spacing ramp. The train is divided by its
// doors, and the old ramp quantised so coarsely that a section could only be
// 8 passengers or 5, with nothing in between. Naming the count per section is
// both controllable and readable. Sections that cannot reach their target
// without sealing the aisle are reported rather than forced -- the front two
// are at their physical capacity with the passengers already in them.

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TrainPassengerDensity
{
    private const string ExtraPrefix = "Passenger_Extra_";

    // Passengers per section, from the rear of the train to the front. Section
    // 1 is where Leo starts and is left exactly as it was: it is the only
    // stretch that teaches the dodge before a mistake costs the run.
    //
    // The front two sit below their targets whatever is asked for -- their
    // originals are 3.5 m apart on alternating sides, so anything added
    // between two of them seals the aisle. The numbers there are aspirational
    // and the geometry clamps them; the console says so when it happens.
    private static readonly int[] SectionTargets = { 5, 5, 6, 6, 5 };

    // Bodies are ~0.7 m across, so this is the physical floor rather than a
    // design one.
    private const float MinSeparation = 1.35f;

    // Metres of clear track either side of a carriage door. A passenger
    // standing in the doorway overlaps the door panel, and forcing a door
    // takes a 1.3 s hold -- so a body on the threshold makes the door
    // unopenable rather than merely difficult.
    private const float DoorClearance = 2.0f;

    private const float AisleOffset = 0.85f;

    [MenuItem("Tools/Leossey/Thicken Ep2 Passengers")]
    public static void Thicken()
    {
        var all = Object.FindObjectsByType<ContactHazard>(FindObjectsSortMode.None)
            .Where(h => h.name.StartsWith("Passenger"))
            .Select(h => h.gameObject)
            .ToList();

        // Split the list BEFORE destroying anything. Reading .name on a
        // destroyed GameObject throws MissingReferenceException, so filtering
        // the same list afterwards blows up mid-run -- which is why this tool
        // appeared to work only on alternate runs.
        var extras = all.Where(g => g.name.StartsWith(ExtraPrefix)).ToList();

        var original = all
            .Where(g => !g.name.StartsWith(ExtraPrefix))
            .OrderBy(g => g.transform.position.z)
            .ToList();

        foreach (var extra in extras)
        {
            Undo.DestroyObjectImmediate(extra);
        }

        if (original.Count < 2)
        {
            Debug.LogError("Need the original passengers in the open scene -- is Ep2_Train loaded?");
            return;
        }

        var template = original[0];
        var parent = template.transform.parent;
        var y = template.transform.position.y;

        // Read the grab radius off the passengers themselves rather than
        // repeating it here, so retuning the hazard cannot silently invalidate
        // the spacing this tool guarantees.
        var radius = Radius(template);
        var halfLane = radius > AisleOffset
            ? Mathf.Sqrt(radius * radius - AisleOffset * AisleOffset)
            : 0.0f;
        var sealDistance = halfLane * 2.0f;

        // Doors first, gates as a fallback if this scene has not had doors
        // hung yet. Read from the scene rather than hard-coded, so moving a
        // gate moves its section boundary with it.
        var doorZ = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
            .Where(t => t.name.StartsWith("Door_") || t.name.StartsWith("Gate_"))
            .Select(t => t.position.z)
            .Distinct()
            .OrderBy(z => z)
            .ToList();

        var edges = new List<float> { float.NegativeInfinity };
        edges.AddRange(doorZ);
        edges.Add(float.PositiveInfinity);

        var placed = original
            .Select(g => (z: g.transform.position.z, side: Mathf.Sign(g.transform.position.x)))
            .ToList();

        var added = 0;
        var short_ = new List<string>();

        for (var s = 0; s + 1 < edges.Count; s++)
        {
            var low = edges[s];
            var high = edges[s + 1];
            var want = s < SectionTargets.Length ? SectionTargets[s] : 0;

            while (true)
            {
                var here = placed.Where(p => p.z > low && p.z < high)
                    .OrderBy(p => p.z)
                    .ToList();

                if (here.Count >= want || here.Count < 2) break;

                // Always split the widest gap left in the section, so the
                // crowd stays even instead of clumping behind the first slot
                // that happened to pass every check.
                var gaps = Enumerable.Range(0, here.Count - 1)
                    .Select(i => (a: here[i].z, b: here[i + 1].z))
                    .OrderByDescending(g => g.b - g.a)
                    .ToList();

                var slotted = false;

                foreach (var gap in gaps)
                {
                    var z = (gap.a + gap.b) * 0.5f;
                    if (doorZ.Any(d => Mathf.Abs(d - z) < DoorClearance)) continue;

                    var side = ChooseSide(placed, z, sealDistance);
                    if (side == 0.0f) continue;

                    var copy = Object.Instantiate(template, parent);
                    copy.name = $"{ExtraPrefix}{added:00}";
                    copy.transform.position = new Vector3(side * AisleOffset, y, z);

                    // A fresh phase, stepped by an amount sharing no factor
                    // with the 0.43 the original crowd used, or the new
                    // arrivals lunge in time with the old ones.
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
                    slotted = true;
                    break;
                }

                // Nowhere left that keeps a lane open: this section is at its
                // physical capacity, which is a fact about the geometry rather
                // than a failure worth forcing past.
                if (!slotted)
                {
                    var count = placed.Count(p => p.z > low && p.z < high);
                    short_.Add($"section {s + 1}: {count}/{want}");
                    break;
                }
            }
        }

        Debug.Log($"Crowd set: {original.Count} original + {added} added = {original.Count + added}. "
                  + $"Aisle stays open (no opposite-side pair within {sealDistance:0.00} m). "
                  + (short_.Count > 0 ? "At capacity -- " + string.Join(", ", short_) + ". " : "")
                  + "Save the scene to keep them.");
    }

    private static float Radius(GameObject passenger)
    {
        var hazard = passenger.GetComponent<ContactHazard>();
        if (hazard == null) return 1.3f;

        var property = new SerializedObject(hazard).FindProperty("radius");
        return property != null ? property.floatValue : 1.3f;
    }

    // Prefers the side opposite the nearest neighbour so the player weaves,
    // but never at the cost of sealing the aisle. 0 means neither side works
    // and the slot is skipped.
    private static float ChooseSide(List<(float z, float side)> placed, float z, float sealDistance)
    {
        var nearest = placed.OrderBy(p => Mathf.Abs(p.z - z)).First();
        var preferred = -nearest.side;

        foreach (var side in new[] { preferred, -preferred })
        {
            if (Fits(placed, z, side) && !Seals(placed, z, side, sealDistance)) return side;
        }

        return 0.0f;
    }

    private static bool Fits(List<(float z, float side)> placed, float z, float side)
    {
        // Only same-side neighbours can physically collide; someone across
        // the aisle is never in the way.
        return !placed.Any(other =>
            Mathf.Approximately(other.side, side) && Mathf.Abs(other.z - z) < MinSeparation);
    }

    // True when standing here would leave no line past this passenger and one
    // already across the aisle.
    private static bool Seals(List<(float z, float side)> placed, float z, float side,
        float sealDistance)
    {
        return placed.Any(other =>
            !Mathf.Approximately(other.side, side) && Mathf.Abs(other.z - z) < sealDistance);
    }
}
