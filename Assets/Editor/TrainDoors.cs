// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
//     Tools > Leossey > Add Ep2 Carriage Doors
//
// Drops a sliding door into each of the four gate openings already standing in
// the scene, so the carriage joins become something Leo has to work through
// rather than walk through. Idempotent: clears its own doors first.

using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TrainDoors
{
    private const string DoorName = "Door_";

    // The gate panels leave a gap this wide between them.
    private const float DoorWidth = 1.29f;
    private const float DoorHeight = 2.4f;
    private const float DoorThickness = 0.14f;

    private const string DoorMaterialPath = "Assets/Materials/TrainDoor.mat";

    [MenuItem("Tools/Leossey/Add Ep2 Carriage Doors")]
    public static void Build()
    {
        var root = GameObject.Find("TrainBlockout");
        if (root == null)
        {
            Debug.LogError("No TrainBlockout in the scene -- is Ep2_Train open?");
            return;
        }

        foreach (var old in root.GetComponentsInChildren<Transform>(true)
                     .Where(t => t != null && t.name.StartsWith(DoorName))
                     .Select(t => t.gameObject).ToList())
        {
            Undo.DestroyObjectImmediate(old);
        }

        // Read the gate positions out of the scene rather than hard-coding
        // them, so moving a gate moves its door with it.
        var gates = root.GetComponentsInChildren<Transform>(true)
            .Where(t => t.name.StartsWith("Gate_") && t.name.EndsWith("_L"))
            .Select(t => t.position.z)
            .Distinct()
            .OrderBy(z => z)
            .ToList();

        if (gates.Count == 0)
        {
            Debug.LogError("No Gate_*_L objects found -- nothing to hang doors on.");
            return;
        }

        var parent = root.transform.Find("Gates") ?? root.transform;
        var material = DoorMaterial();

        for (var i = 0; i < gates.Count; i++)
        {
            var door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = $"{DoorName}{i:00}";
            door.transform.SetParent(parent, false);
            door.transform.position = new Vector3(0.0f, DoorHeight * 0.5f, gates[i]);
            door.transform.localScale = new Vector3(DoorWidth, DoorHeight, DoorThickness);
            door.GetComponent<MeshRenderer>().sharedMaterial = material;

            // PlayerController's overlap scan is masked to the Interactable
            // layer, so a door left on Default is invisible to the interaction
            // system and never shows a prompt however close the player stands.
            var layer = LayerMask.NameToLayer("Interactable");
            if (layer < 0)
            {
                Debug.LogError("No 'Interactable' layer in this project -- doors will not prompt.");
            }
            else
            {
                door.layer = layer;
            }

            door.AddComponent<CarriageDoor>();
            Undo.RegisterCreatedObjectUndo(door, "Add Ep2 Carriage Doors");
        }

        Debug.Log($"Hung {gates.Count} doors at z = {string.Join(", ", gates)}. Save the scene to keep them.");
    }

    // Episode 2's cyan, dimmed: the doors should read as powered transit
    // hardware rather than as another concrete slab, so the player can see at
    // a glance that they are the thing blocking the way.
    private static Material DoorMaterial()
    {
        var existing = AssetDatabase.LoadAssetAtPath<Material>(DoorMaterialPath);
        if (existing != null) return existing;

        var material = new Material(Shader.Find("Standard"))
        {
            color = new Color(0.16f, 0.34f, 0.37f, 1.0f)
        };
        material.SetFloat("_Glossiness", 0.45f);
        AssetDatabase.CreateAsset(material, DoorMaterialPath);
        AssetDatabase.SaveAssets();
        return material;
    }
}
