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

    // Metres of reach. Was 1.3, which is wider than the passenger's arms
    // look, so grabs landed from outside any visible reach -- the most
    // reported problem in the think-aloud sessions (T2, T3, T4, T5 and Q4).
    // 1.05 sits between the two: 0.9 was small enough that Leo could walk
    // into a passenger without being taken. It also relaxes the
    // aisle-sealing constraint in TrainPassengerDensity: a passenger at
    // x = +/-0.85 now denies only sqrt(1.05^2 - 0.85^2) = 0.62 m of the centre
    // line instead of 0.98 m, so the existing layout stays valid and simply
    // becomes more passable. Frequency, not reach, carries the difficulty.
    private const float Radius = 1.05f;

    // Seconds of each cycle that can actually catch.
    private const float Reach = 0.7f;

    // Seconds of standing in range before being caught regardless of cycle.
    // This is the second way to be caught and the one with no telegraph: at
    // 0.3 s a passenger standing upright on their phone could take Leo with
    // about a quarter of a second of arms-out warning. 0.4 s widens that
    // without letting Leo walk clean through someone: at 0.6 s he could brush
    // past a passenger who was not mid-reach and never be caught at all.
    private const float Linger = 0.4f;

    // Extension at which PassengerReach starts the arms-out animation. Also
    // serialized per passenger, so it needs the same sweep. Lowered from 0.15
    // so the arms begin moving earlier in both the telegraph and the linger.
    private const float ReachThreshold = 0.08f;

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

            var reach = passenger.GetComponent<PassengerReach>();
            if (reach == null) continue;

            var reachSerialised = new SerializedObject(reach);
            reachSerialised.FindProperty("threshold").floatValue = ReachThreshold;
            reachSerialised.ApplyModifiedProperties();
        }

        // Phases were spread for the old interval; wrap them into the new one
        // or a chunk of the crowd ends up lunging together.
        for (var i = 0; i < passengers.Length; i++)
        {
            var serialised = new SerializedObject(passengers[i]);
            serialised.FindProperty("phase").floatValue = (i * 0.37f) % Interval;
            serialised.ApplyModifiedProperties();
        }

        Debug.Log($"Tuned {passengers.Length} passengers: interval {Interval}s, radius {Radius}m, "
                  + $"linger {Linger}s, reach threshold {ReachThreshold}. "
                  + "Save the scene to keep it.");
    }
}
