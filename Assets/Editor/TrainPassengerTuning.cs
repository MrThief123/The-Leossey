// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
// Bulk-edits the hazard settings on every passenger in the open scene.
//
//     Tools > Leossey > Tune Ep2 Passenger Reach
//
// These four values are serialized per passenger, so changing the defaults in
// ContactHazard.cs does nothing to the 27 already standing in Ep2_Train --
// Unity keeps whatever was saved when each one was created. Hand-editing them
// one at a time is how tuning passes get abandoned halfway, so this does the
// sweep in one go.
//
// Raising interval or radius is the lever for how OFTEN the player is caught.
// How LONG each catch costs lives on TrainEpisode.holdSeconds instead.

using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TrainPassengerTuning
{
    // Seconds between one passenger's grabs. Lower means each passenger tries
    // more often, so more of them land as the player walks past.
    private const float Interval = 1.9f;

    // Metres of reach. Bounded by the seats: with 0.45 m benches the aisle is
    // 2.7 m, and a reach past ~1.3 leaves a gap beside the passenger narrower
    // than Leo can walk through. Frequency does the work instead.
    private const float Radius = 1.3f;

    // Seconds of each cycle that can actually catch.
    private const float Reach = 0.7f;

    // Seconds of standing in range before being caught regardless of cycle.
    private const float Linger = 0.3f;

    [MenuItem("Tools/Leossey/Tune Ep2 Passenger Reach")]
    public static void Tune()
    {
        var passengers = Object.FindObjectsByType<ContactHazard>(FindObjectsSortMode.None)
            .Where(h => h.name.StartsWith("Passenger"))
            .ToArray();

        if (passengers.Length == 0)
        {
            Debug.LogError("No passengers found -- is Ep2_Train the open scene?");
            return;
        }

        Undo.RecordObjects(passengers, "Tune Ep2 Passenger Reach");

        foreach (var passenger in passengers)
        {
            var serialised = new SerializedObject(passenger);
            serialised.FindProperty("interval").floatValue = Interval;
            serialised.FindProperty("radius").floatValue = Radius;
            serialised.FindProperty("reach").floatValue = Reach;
            serialised.FindProperty("linger").floatValue = Linger;
            serialised.ApplyModifiedProperties();
        }

        // Phases were spread for the old interval; wrap them into the new one
        // or a chunk of the crowd ends up lunging together.
        for (var i = 0; i < passengers.Length; i++)
        {
            var serialised = new SerializedObject(passengers[i]);
            serialised.FindProperty("phase").floatValue = (i * 0.37f) % Interval;
            serialised.ApplyModifiedProperties();
        }

        Debug.Log($"Tuned {passengers.Length} passengers: interval {Interval}s, radius {Radius}m. "
                  + "Save the scene to keep it.");
    }
}
