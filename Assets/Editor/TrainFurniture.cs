// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
// Fills the carriage with bench seats and aisle luggage.
//
//     Tools > Leossey > Add Ep2 Seats and Luggage
//
// The carriage is a 3.6 m wide empty tube, so the only thing shaping the
// player's path is the passengers themselves. Benches along both walls cut the
// walkable strip to 2.3 m, which turns "walk past on the far side" into a real
// squeeze, and aisle luggage forces a committed side well before the passenger
// is in reach. Both add traversal time without adding a new mechanic to learn.
//
// Idempotent, like the passenger tools: it clears its own previous output
// first, so the numbers at the top can be retuned and re-run.

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TrainFurniture
{
    private const string SeatName = "Seat_";
    private const string LuggageName = "Luggage_";

    // Carriage interior, measured off the Floor and the side sills.
    private const float HalfWidth = 1.8f;
    private const float FromZ = -28.0f;
    private const float ToZ = 78.0f;

    // Benches sit against the walls. Depth is not a free choice: Leo's
    // CharacterController is 0.3 radius plus 0.08 skin, so he needs ~0.76 m of
    // clear floor, and a passenger's reach already eats into the aisle from
    // the other side. seatDepth + grabRadius must stay under about 1.75 or the
    // gap beside a passenger becomes narrower than Leo and every grab turns
    // unavoidable.
    private const float SeatDepth = 0.45f;
    private const float SeatHeight = 0.5f;
    private const float SeatRun = 4.0f;
    private const float SeatBreak = 1.6f;

    // Doorways must stay clear or the gates become impassable.
    private static readonly float[] GateZ = { -8.0f, 14.0f, 36.0f, 58.0f };
    private const float GateClearance = 2.2f;

    // Aisle luggage. Never centred, so there is always a way round.
    private const float LuggageSize = 0.6f;
    private const float LuggageHeight = 0.75f;
    private const float LuggageOffset = 0.5f;
    private const float LuggageEvery = 8.0f;
    private const float ClearOfPassenger = 2.2f;

    private const string SeatMaterialPath = "Assets/Materials/TrainSeat.mat";

    [MenuItem("Tools/Leossey/Add Ep2 Seats and Luggage")]
    public static void Build()
    {
        var root = GameObject.Find("TrainBlockout");
        if (root == null)
        {
            Debug.LogError("No TrainBlockout in the scene -- is Ep2_Train open?");
            return;
        }

        foreach (var old in root.GetComponentsInChildren<Transform>(true)
                     .Where(t => t != null && (t.name.StartsWith(SeatName) || t.name.StartsWith(LuggageName)))
                     .Select(t => t.gameObject).ToList())
        {
            Undo.DestroyObjectImmediate(old);
        }

        var material = SeatMaterial();
        var parent = new GameObject("Furniture").transform;
        parent.SetParent(root.transform, false);
        Undo.RegisterCreatedObjectUndo(parent.gameObject, "Add Ep2 Furniture");

        var seats = Benches(parent, material);
        var luggage = Luggage(parent, material);

        Debug.Log($"Placed {seats} bench runs and {luggage} pieces of luggage. Save the scene to keep them.");
    }

    private static int Benches(Transform parent, Material material)
    {
        var placed = 0;

        for (var z = FromZ; z < ToZ; z += SeatRun + SeatBreak)
        {
            var centre = z + SeatRun * 0.5f;

            // Skip any run that would sit across a doorway.
            if (GateZ.Any(gate => Mathf.Abs(gate - centre) < GateClearance + SeatRun * 0.5f)) continue;

            for (var side = -1; side <= 1; side += 2)
            {
                Block(parent, $"{SeatName}{placed:00}_{(side < 0 ? "L" : "R")}", material,
                    new Vector3(side * (HalfWidth - SeatDepth * 0.5f), SeatHeight * 0.5f, centre),
                    new Vector3(SeatDepth, SeatHeight, SeatRun));
            }

            placed++;
        }

        return placed;
    }

    private static int Luggage(Transform parent, Material material)
    {
        var passengers = Object.FindObjectsByType<ContactHazard>(FindObjectsSortMode.None)
            .Where(h => h.name.StartsWith("Passenger"))
            .Select(h => h.transform.position.z)
            .ToList();

        var placed = 0;

        for (var z = FromZ + LuggageEvery; z < ToZ; z += LuggageEvery)
        {
            if (GateZ.Any(gate => Mathf.Abs(gate - z) < GateClearance)) continue;

            // Luggage on top of a passenger would seal that half of the aisle
            // between the bag and their reach, with no way through.
            if (passengers.Any(p => Mathf.Abs(p - z) < ClearOfPassenger)) continue;

            var side = placed % 2 == 0 ? -1.0f : 1.0f;

            Block(parent, $"{LuggageName}{placed:00}", material,
                new Vector3(side * LuggageOffset, LuggageHeight * 0.5f, z),
                new Vector3(LuggageSize, LuggageHeight, LuggageSize));

            placed++;
        }

        return placed;
    }

    private static void Block(Transform parent, string name, Material material, Vector3 position, Vector3 scale)
    {
        var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.SetParent(parent, false);
        block.transform.position = position;
        block.transform.localScale = scale;
        block.GetComponent<MeshRenderer>().sharedMaterial = material;
        Undo.RegisterCreatedObjectUndo(block, "Add Ep2 Furniture");
    }

    // A touch lighter than the carriage concrete, so seats read as furniture
    // rather than as part of the floor -- GRA-52 asks for clearly visible and
    // distinguishable objects.
    private static Material SeatMaterial()
    {
        var existing = AssetDatabase.LoadAssetAtPath<Material>(SeatMaterialPath);
        if (existing != null) return existing;

        var material = new Material(Shader.Find("Standard"))
        {
            color = new Color(0.30f, 0.32f, 0.36f, 1.0f)
        };
        material.SetFloat("_Glossiness", 0.18f);
        AssetDatabase.CreateAsset(material, SeatMaterialPath);
        AssetDatabase.SaveAssets();
        return material;
    }
}
