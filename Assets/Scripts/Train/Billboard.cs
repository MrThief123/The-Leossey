// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)

using UnityEngine;

// One trackside billboard. Gives the panel its own identity in the shader and
// slides it past the carriage.
//
// The phase is the important half. Every billboard shares a single material,
// so without a per-renderer seed they all display the same advertisement and
// glitch on the same frame. A MaterialPropertyBlock varies one float per
// renderer without cloning the material, which would leak a material per
// billboard and break batching. This is the same technique, for the same
// reason, as DronePhase does for COMP30019/DroneShader in Episode 4.
[RequireComponent(typeof(Renderer))]
public class Billboard : MonoBehaviour
{
    // Hashed once rather than on every call.
    private static readonly int PhaseId = Shader.PropertyToID("_Phase");
    private static readonly int AspectId = Shader.PropertyToID("_Aspect");

    [Header("Motion")]
    // Metres per second the scenery travels backwards past the carriage. The
    // train itself never moves: moving the world past a stationary player
    // keeps Leo's transform, and therefore the CharacterController and the
    // camera rig, at sane coordinates for the whole episode.
    [SerializeField] private float speed = 14.0f;

    // Set by the builder. Panels that pass rowStart jump to the other end.
    [SerializeField] private float rowStart = -50.0f;
    [SerializeField] private float span = 198.0f;

    private void Awake()
    {
        var block = new MaterialPropertyBlock();
        var target = GetComponent<Renderer>();

        // Read before writing: overwriting the block wholesale would discard
        // anything else already set on this renderer.
        target.GetPropertyBlock(block);
        block.SetFloat(PhaseId, Random.Range(0.0f, 2.0f * Mathf.PI));

        // Width over height, so the shader can keep the eye round.
        var scale = transform.lossyScale;
        block.SetFloat(AspectId, Mathf.Abs(scale.x / scale.y));

        target.SetPropertyBlock(block);
    }

    private void Update()
    {
        var position = transform.position;
        position.z -= this.speed * Time.deltaTime;

        // Wrapping by adding the span rather than snapping to a fixed value
        // preserves whatever sub-frame overshoot there was, so the row doesn't
        // develop gaps at low framerates.
        if (position.z < this.rowStart)
        {
            position.z += this.span;
        }

        transform.position = position;
    }
}
