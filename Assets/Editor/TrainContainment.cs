// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
//     Tools > Leossey > Seal Ep2 Carriage
//
// Stops Leo leaving the train.
//
// The carriage is only visually enclosed. The far wall is a sill, a header
// and pillars every 5 m, which leaves a 4.7 m opening between each pair of
// pillars from y 0.45 up to 2.75. The near wall is a 0.45 m sill and nothing
// else at all -- deliberately, because the camera looks over it into the
// carriage, and a near wall at head height would hide Leo behind it.
//
// So the fix cannot be "make the walls taller": the near wall is short on
// purpose and raising it costs the shot the whole episode is framed around.
// Instead this hangs collision-only boxes on the exact same line as the
// sills, running the full length and the full height of the carriage. The
// boundary becomes one unbroken plane at every height, the camera sees
// exactly what it saw before, and the visible sill, pillars and header carry
// on being decoration.
//
// Ends included: the floor stops at z -30 and 80 with nothing across either
// opening, so walking back far enough simply drops Leo off the train.
//
// Idempotent: clears its own previous output first.

using UnityEditor;
using UnityEngine;

public static class TrainContainment
{
    private const string RootName = "Containment";

    // Matches Wall_Near_Sill / Wall_Far_Sill exactly, so the collision line is
    // the same at ankle height as at head height and there is no ledge for the
    // character controller to catch on.
    private const float WallX = 1.80f;
    private const float WallThickness = 0.15f;

    // Leo's controller is 2.0 m; a little over that stops anything pushing him
    // over the top, without reaching so high it fouls the billboards.
    private const float Height = 2.8f;

    // The floor is 110 m long centred on z = 25.
    private const float CentreZ = 25.0f;
    private const float Length = 110.0f;
    private const float FloorHalfWidth = 1.8f;

    [MenuItem("Tools/Leossey/Seal Ep2 Carriage")]
    public static void Seal()
    {
        var existing = GameObject.Find(RootName);
        if (existing != null) Undo.DestroyObjectImmediate(existing);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Seal Ep2 Carriage");

        var y = Height * 0.5f;

        Barrier(root, "Side_Near", new Vector3(-WallX, y, CentreZ),
            new Vector3(WallThickness, Height, Length));

        Barrier(root, "Side_Far", new Vector3(WallX, y, CentreZ),
            new Vector3(WallThickness, Height, Length));

        // Just inside each end of the floor, so Leo stops on the deck rather
        // than on the lip of it.
        var end = CentreZ + Length * 0.5f - 0.3f;

        Barrier(root, "End_Back", new Vector3(0.0f, y, CentreZ - Length * 0.5f + 0.3f),
            new Vector3(FloorHalfWidth * 2.0f, Height, 0.4f));

        Barrier(root, "End_Front", new Vector3(0.0f, y, end),
            new Vector3(FloorHalfWidth * 2.0f, Height, 0.4f));

        Debug.Log("Carriage sealed: both sides and both ends, collision only. "
                  + "Save the scene to keep it.");
    }

    private static void Barrier(GameObject parent, string name, Vector3 position, Vector3 size)
    {
        var box = new GameObject(name);
        box.transform.SetParent(parent.transform, false);
        box.transform.position = position;

        // A BoxCollider rather than a scaled primitive: no mesh, no material,
        // no renderer, so this costs nothing to draw and cannot be seen.
        var collider = box.AddComponent<BoxCollider>();
        collider.size = size;

        Undo.RegisterCreatedObjectUndo(box, "Seal Ep2 Carriage");
    }
}
