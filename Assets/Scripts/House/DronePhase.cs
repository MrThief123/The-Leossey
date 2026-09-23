// COMP30019 - Graphics and Interaction

using UnityEngine;

// Gives each drone its own phase offset for COMP30019/DroneShader, so a swarm
// sharing one material doesn't deform in lockstep.
[RequireComponent(typeof(MeshRenderer))]
public class DronePhase : MonoBehaviour
{
    // Hash the property name once instead of on every call.
    private static readonly int PhaseId = Shader.PropertyToID("_Phase");

    private void Awake()
    {
        // A property block rather than a material instance: setting a material
        // property directly would clone the material for every drone.
        var block = new MaterialPropertyBlock();
        var target = GetComponent<MeshRenderer>();

        // Read first, so we don't wipe anything else set on this renderer.
        target.GetPropertyBlock(block);
        block.SetFloat(PhaseId, Random.Range(0.0f, 2.0f * Mathf.PI));
        target.SetPropertyBlock(block);
    }
}
