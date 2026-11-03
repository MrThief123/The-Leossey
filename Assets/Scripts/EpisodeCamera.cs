// COMP30019 - Graphics and Interaction

using UnityEngine;

// The shared third-person camera rig. Per the GDD's camera perspective
// section, the angle is fixed and the player cannot rotate it -- the rig only
// tracks Leo's position, smoothing the follow so the frame doesn't snap.
//
// This extends the "track the protagonist" component from workshop 3: rather
// than sitting still and rotating to look at the target, the rig holds a
// constant orientation and moves to keep the target framed.
// https://github.com/feit-comp30019/workshop-3
public class EpisodeCamera : MonoBehaviour
{
    [Header("Framing")]
    // Pitch is deliberately shallower than a Stardew-style top-down view: the
    // office's camera-Cyclops and the billboards outside the train windows are
    // both vertical set pieces, and a steep angle hides them.
    [SerializeField] private float pitch = 48.0f;
    [SerializeField] private float yaw = 0.0f;
    [SerializeField] private float distance = 12.0f;

    // Raises the point the camera frames, so Leo sits slightly below centre
    // and the player can see more of what is ahead of him.
    [SerializeField] private float height = 1.5f;

    [Header("Follow")]
    // Roughly the time in seconds the rig takes to catch up to the target.
    // Zero locks the camera to Leo exactly; larger values lag further behind.
    [SerializeField] private float damping = 0.2f;

    // Left empty in the prefab: the rig finds Leo by tag at runtime, so
    // dropping both prefabs into a scene is all the setup an episode needs.
    [SerializeField] private Transform target;

    // Exposed so an episode can author camera beats -- Episode 4 widens the
    // frame for the larger later waves and pushes in for the reunion. Only the
    // distance moves; the pitch and yaw stay fixed and the player still cannot
    // rotate the rig, so the GDD's fixed-angle camera is unaffected.
    //
    // DesiredPosition() already reads this every frame, so a change takes
    // effect on the next LateUpdate with no further plumbing.
    public float Distance
    {
        get => this.distance;
        set => this.distance = value;
    }

    private Vector3 followVelocity;

    private void Start()
    {
        ResolveTarget();

        transform.rotation = Rotation();

        // Start already framed, otherwise the camera visibly flies in from
        // wherever it was left in the scene on the first frame.
        if (this.target != null)
        {
            transform.position = DesiredPosition();
        }
    }

    // LateUpdate, not Update: by this point Leo has already moved for this
    // frame, so the camera frames where he actually is. Following in Update()
    // would track his previous position and judder by one frame.
    private void LateUpdate()
    {
        ResolveTarget();
        if (this.target == null) return;

        // Reapplied every frame so that changing the angle in the inspector
        // while the game is running takes effect immediately.
        transform.rotation = Rotation();

        transform.position = Vector3.SmoothDamp(
            transform.position, DesiredPosition(), ref this.followVelocity, this.damping);
    }

    // Jump straight to Leo, for when he is teleported (Ep4's retry at the
    // gate) and the usual smooth follow would fly across the level.
    public void SnapToTarget()
    {
        ResolveTarget();
        if (this.target == null) return;

        transform.position = DesiredPosition();
        this.followVelocity = Vector3.zero;
    }

    private void ResolveTarget()
    {
        if (this.target != null) return;

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            this.target = player.transform;
        }
    }

    private Quaternion Rotation()
    {
        return Quaternion.Euler(this.pitch, this.yaw, 0.0f);
    }

    private Vector3 DesiredPosition()
    {
        // Step back from the focus point along the camera's own facing, so
        // adjusting the pitch orbits the rig around Leo rather than sliding it
        // across the floor.
        var focus = this.target.position + this.height * Vector3.up;
        return focus - Rotation() * Vector3.forward * this.distance;
    }
}
