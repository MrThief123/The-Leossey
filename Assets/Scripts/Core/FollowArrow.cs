// COMP30019 - Graphics and Interaction

using UnityEngine;

// A floating guide arrow that hovers over Leo and points at whatever the
// current objective wants him walking towards. In Episode 1 that's the
// camera once the spear is assembled, then the train platform once the
// camera is down. Built from a plain triangle mesh at runtime so episodes
// don't need an arrow sprite shipped alongside them, and driven through
// static calls the same way episodes already drive HUD.SetObjective.
public class FollowArrow : MonoBehaviour
{
    private const float HoverHeight = 2.4f;
    private const float BobAmount = 0.15f;
    private const float BobSpeed = 2.0f;

    // Green for "head this way", red for "you've been stuck a while -- here".
    private static readonly Color DefaultColor = new Color(0.25f, 0.95f, 0.35f, 1.0f);

    private static FollowArrow current;

    private Transform player;
    private Transform target;
    private MeshRenderer meshRenderer;

    // Points the arrow at a new target, creating it on first use. Passing
    // null hides it, same as Hide() -- callers don't have to special-case
    // "nothing to point at yet".
    public static void PointTo(Transform target) => PointTo(target, DefaultColor);

    public static void PointTo(Transform target, Color color)
    {
        if (current == null) current = Create();
        current.target = target;
        current.gameObject.SetActive(target != null);
        if (current.meshRenderer != null) current.meshRenderer.sharedMaterial.color = color;
    }

    public static void Hide()
    {
        if (current != null) current.gameObject.SetActive(false);
    }

    private static FollowArrow Create()
    {
        var holder = new GameObject("FollowArrow");
        var arrow = holder.AddComponent<FollowArrow>();

        var leo = GameObject.FindGameObjectWithTag("Player");
        arrow.player = leo != null ? leo.transform : null;

        BuildMesh(holder);
        arrow.meshRenderer = holder.GetComponent<MeshRenderer>();
        return arrow;
    }

    private void OnDestroy()
    {
        if (current == this) current = null;
    }

    // A flat chevron pointing along local +Z. Drawn rather than imported so
    // the episode needs no extra art just to show the player where to go.
    private static void BuildMesh(GameObject holder)
    {
        var mesh = new Mesh { name = "FollowArrowMesh" };
        mesh.vertices = new[]
        {
            new Vector3(-0.18f, 0.0f, -0.3f),
            new Vector3(0.18f, 0.0f, -0.3f),
            new Vector3(0.0f, 0.0f, 0.45f),
            new Vector3(-0.07f, 0.0f, -0.3f),
            new Vector3(0.07f, 0.0f, -0.3f),
            new Vector3(-0.07f, 0.0f, -0.65f),
            new Vector3(0.07f, 0.0f, -0.65f),
        };
        // Both winding orders, so the arrow reads whichever way the camera
        // ends up looking at this near-horizontal mesh.
        mesh.triangles = new[]
        {
            0, 2, 1, 0, 1, 2,
            3, 6, 5, 3, 5, 6,
            3, 4, 6, 3, 6, 4,
        };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        holder.AddComponent<MeshFilter>().sharedMesh = mesh;

        var renderer = holder.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = new Material(Shader.Find("Unlit/Color")) { color = DefaultColor };
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private void Update()
    {
        if (this.player == null) return;

        // The target can go away mid-point (a spear piece gets collected
        // and destroyed under us) -- hide rather than freeze in place
        // pointing at where it used to be.
        if (this.target == null)
        {
            gameObject.SetActive(false);
            return;
        }

        var toTarget = this.target.position - this.player.position;
        toTarget.y = 0.0f;
        if (toTarget.sqrMagnitude < 0.01f) return;

        var bob = Mathf.Sin(Time.time * BobSpeed) * BobAmount;
        transform.position = this.player.position + Vector3.up * (HoverHeight + bob);

        // Flat and horizontal, pointing along the ground towards the target
        // -- no pitch, so it never tips down into the floor.
        transform.rotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
    }
}
