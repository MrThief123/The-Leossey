// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)
//
//     Tools > Leossey > Model Ep2 Passengers
//
// Turns the capsule passengers into people.
//
// They reuse LEO'S OWN MODEL, recoloured into dull greys. That is deliberate
// rather than lazy: Mythica's premise is that everyone is an interchangeable
// phone addict, and Leo is one of them -- he is just the one not looking at
// his phone. Same silhouette, different palette, and the only thing setting
// him apart is the white shirt and red tie. It also means no new asset import
// (GRA-57) and no extra licence line, since the Quaternius parts are already
// in the repo and already credited.
//
// Leo.controller's default state is the locomotion blend tree, which rests in
// Idle while nothing drives its Speed parameter. Passengers never set it, so
// they stand and breathe without needing a controller of their own.
//
// Idempotent: clears its own previous output and rebuilds.

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TrainPassengerModels
{
    private const string LeoPath = "Assets/Prefabs/Leo.prefab";
    private const string Dir = "Assets/Materials/Passenger";
    private const string ModelName = "Model";

    // Feet on the floor. The capsule sat at y 0.9 because that is a capsule's
    // centre; a character's origin is between its feet.
    private const float FloorY = 0.0f;

    // Held in front at chest height, angled up toward the face.
    private static readonly Vector3 PhoneOffset = new Vector3(0.16f, 1.15f, 0.26f);
    private static readonly Vector3 PhoneScale = new Vector3(0.08f, 0.14f, 0.012f);
    private static readonly Vector3 PhoneTilt = new Vector3(-35.0f, 0.0f, 0.0f);

    // The telegraph lean, in degrees. ContactHazard ships at 55, which read
    // fine on a capsule but on a body pivoting about its feet looks like
    // falling over. Now that the arms-out animation carries the telegraph,
    // the tilt only has to support it.
    private const float HumanLean = 12.0f;

    // Three tones so a carriage is not one person copied 26 times.
    // Shirts, one per passenger. Chosen to clear three things:
    //
    //   Leo is white shirt + red tie, and must stay the only one who looks
    //   like that, so nothing here is white or pillar-box red.
    //   Amber belongs to the house in Episode 4. The GDD is explicit that it
    //   appears nowhere else, so arriving home reads as arriving.
    //   Bright cyan is the billboards, which are the assessed shader work.
    //   Nothing in the carriage should compete with them for the eye.
    //
    // What is left is blue, green, pink, jade, lavender and cream. Saturated
    // on purpose: the carriage is dark and the camera is a long way back, so
    // anything subtle just turns into another grey shape.
    private static readonly Color[] Shirts =
    {
        new Color(0.250f, 0.550f, 0.920f),   // bright blue
        new Color(0.400f, 0.780f, 0.330f),   // bright green
        new Color(0.900f, 0.380f, 0.620f),   // hot pink
        new Color(0.200f, 0.720f, 0.600f),   // jade, kept green of cyan
        new Color(0.620f, 0.520f, 0.900f),   // lavender, lighter than Ep3 purple
        new Color(0.890f, 0.855f, 0.690f),   // cream
    };

    // Dark, so a bright shirt reads as a shirt rather than a single block of
    // colour. Each is roughly its shirt's hue taken well down in value.
    private static readonly Color[] Ties =
    {
        new Color(0.080f, 0.170f, 0.330f),
        new Color(0.120f, 0.260f, 0.110f),
        new Color(0.330f, 0.090f, 0.200f),
        new Color(0.060f, 0.240f, 0.200f),
        new Color(0.200f, 0.160f, 0.330f),
        new Color(0.330f, 0.300f, 0.200f),
    };

    private static readonly Color[] Trousers =
    {
        new Color(0.225f, 0.235f, 0.270f),
        new Color(0.300f, 0.280f, 0.255f),
        new Color(0.175f, 0.195f, 0.215f),
    };

    private static readonly Color[] Hairs =
    {
        new Color(0.115f, 0.105f, 0.100f),
        new Color(0.260f, 0.195f, 0.135f),
        new Color(0.400f, 0.385f, 0.370f),
    };

    private static readonly Color[] Skins =
    {
        new Color(0.655f, 0.545f, 0.465f),
        new Color(0.510f, 0.390f, 0.310f),
        new Color(0.380f, 0.280f, 0.225f),
    };

    // The screen they are all staring into. Cold, not Ep2's billboard cyan, so
    // the shader showcase stays the brightest thing in the carriage.
    private static readonly Color Screen = new Color(0.62f, 0.74f, 0.86f);

    [MenuItem("Tools/Leossey/Model Ep2 Passengers")]
    public static void Build()
    {
        var leo = AssetDatabase.LoadAssetAtPath<GameObject>(LeoPath);
        if (leo == null) { Debug.LogError($"No Leo prefab at {LeoPath}."); return; }

        var template = leo.transform.Find(ModelName);
        if (template == null) { Debug.LogError("Leo has no Model child."); return; }

        System.IO.Directory.CreateDirectory(Dir);

        var shirts = Shirts.Select((c, i) => Opaque($"Commuter_Shirt_{i}", c)).ToArray();
        var ties = Ties.Select((c, i) => Opaque($"Commuter_Tie_{i}", c)).ToArray();
        var trousers = Trousers.Select((c, i) => Opaque($"Commuter_Trousers_{i}", c)).ToArray();
        var hairs = Hairs.Select((c, i) => Opaque($"Commuter_Hair_{i}", c)).ToArray();
        var skins = Skins.Select((c, i) => Opaque($"Commuter_Skin_{i}", c)).ToArray();
        var screen = Glow("Commuter_Screen", Screen);

        var passengers = Object.FindObjectsByType<ContactHazard>(FindObjectsSortMode.None)
            .Where(h => h.name.StartsWith("Passenger"))
            .OrderBy(h => h.transform.position.z)
            .ToList();

        if (passengers.Count == 0)
        {
            Debug.LogError("No passengers in the open scene -- is Ep2_Train loaded?");
            return;
        }

        var random = new System.Random(30019);
        var done = 0;

        foreach (var passenger in passengers)
        {
            var root = passenger.gameObject;

            // The capsule itself.
            var filter = root.GetComponent<MeshFilter>();
            if (filter != null) Undo.DestroyObjectImmediate(filter);

            var renderer = root.GetComponent<MeshRenderer>();
            if (renderer != null) Undo.DestroyObjectImmediate(renderer);

            // Our own previous output, so re-running does not stack models.
            var old = root.transform.Find(ModelName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            // A capsule was scaled to fake a body. A character is already the
            // right size, so the root goes back to unit scale and sits on the
            // floor rather than hovering at its own half-height.
            var position = root.transform.position;
            root.transform.position = new Vector3(position.x, FloorY, position.z);
            root.transform.localScale = Vector3.one;

            var model = Object.Instantiate(template.gameObject, root.transform);
            model.name = ModelName;
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;

            // One outfit per passenger. Shirt and tie share an index so the
            // pairing stays deliberate; everything else is picked freely.
            var outfit = random.Next(shirts.Length);
            var shirt = shirts[outfit];
            var tie = ties[outfit];
            var legs = trousers[random.Next(trousers.Length)];
            var hair = hairs[random.Next(hairs.Length)];
            var skin = skins[random.Next(skins.Length)];

            foreach (var skinned in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                skinned.sharedMaterials = skinned.sharedMaterials
                    .Select(m => Recolour(m, shirt, tie, legs, hair, skin))
                    .ToArray();
            }

            // AlwaysAnimate, NOT CullCompletely. The Animator lives on
            // CharacterArmature, whose children are bones -- the four skinned
            // meshes are its SIBLINGS under Model. Unity decides visibility
            // from renderers inside the Animator's own hierarchy, finds none,
            // decides the passenger is never on screen and skips animating it
            // altogether. The result is a carriage full of T-poses.
            foreach (var animator in model.GetComponentsInChildren<Animator>())
            {
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.applyRootMotion = false;
            }

            // Arms out when Leo gets close, using Leo.controller's Push state.
            if (root.GetComponent<PassengerReach>() == null)
            {
                Undo.AddComponent<PassengerReach>(root);
            }

            var hazard = new SerializedObject(passenger);
            hazard.FindProperty("lean").floatValue = HumanLean;
            hazard.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(passenger);

            Phone(root.transform, screen);

            Undo.RegisterCreatedObjectUndo(model, "Model Ep2 Passengers");
            done++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Modelled {done} passengers from Leo's rig, {Shirts.Length} outfits, "
                  + $"telegraph lean {HumanLean} degrees, arms out on approach. "
                  + "Save the scene to keep them.");
    }

    // Leo's materials are named, so the swap is by name rather than by slot
    // order -- slot order differs between the body, head and legs meshes.
    private static Material Recolour(Material original, Material shirt, Material tie,
        Material trousers, Material hair, Material skin)
    {
        if (original == null) return shirt;

        // By name, not by slot order: the body, head and legs meshes do not
        // agree on which slot is which.
        var name = original.name;
        if (name.Contains("Tie")) return tie;
        if (name.Contains("Shirt") || name.Contains("Suit")) return shirt;
        if (name.Contains("Pants") || name.Contains("Legs")) return trousers;
        if (name.Contains("Hair")) return hair;
        if (name.Contains("Skin") || name.Contains("Head") || name.Contains("Body")) return skin;

        return shirt;
    }

    private static void Phone(Transform parent, Material screen)
    {
        var existing = parent.Find("Phone");
        if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

        var phone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        phone.name = "Phone";
        phone.transform.SetParent(parent, false);
        phone.transform.localPosition = PhoneOffset;
        phone.transform.localRotation = Quaternion.Euler(PhoneTilt);
        phone.transform.localScale = PhoneScale;
        phone.GetComponent<MeshRenderer>().sharedMaterial = screen;

        // Nothing out here is reachable, and every collider is one more thing
        // the player's interact scan has to sift through.
        Object.DestroyImmediate(phone.GetComponent<Collider>());
        Undo.RegisterCreatedObjectUndo(phone, "Model Ep2 Passengers");
    }

    private static Material Fetch(string name, string shader)
    {
        var path = $"{Dir}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null || material.shader == null || material.shader.name != shader)
        {
            material = new Material(Shader.Find(shader));
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(material, path);
        }

        material.enableInstancing = true;
        return material;
    }

    // Create OR update. Returning an existing asset untouched means every
    // retune after the first run is silently discarded, which is exactly what
    // went wrong with the skyline materials.
    private static Material Opaque(string name, Color colour)
    {
        var material = Fetch(name, "Standard");
        material.color = colour;
        material.SetFloat("_Glossiness", 0.12f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material Glow(string name, Color colour)
    {
        // Unlit, so a phone screen reads as lit from within without depending
        // on the carriage's lighting or on Standard's emission keyword, which
        // does not survive being set from an editor script.
        var material = Fetch(name, "Unlit/Color");
        material.SetColor("_Color", colour);
        EditorUtility.SetDirty(material);
        return material;
    }
}
