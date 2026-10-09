using UnityEngine;

// Pulses the spear piece's emission so it reads as "glowing" rather than a
// flat bright shape, without touching the shared material (per-instance via
// MaterialPropertyBlock so all pieces can still share one Material asset).
[RequireComponent(typeof(Renderer))]
public class SpearPieceGlow : MonoBehaviour
{
    [SerializeField] private Color baseEmission = new Color(1f, 0.25f, 0.25f) * 0.6f;
    [SerializeField] private float minMultiplier = 0.35f;
    [SerializeField] private float maxMultiplier = 1.4f;
    [SerializeField] private float pulseSpeed = 2.2f;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private Renderer _renderer;
    private MaterialPropertyBlock _block;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _block = new MaterialPropertyBlock();
    }

    private void Update()
    {
        var t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
        var multiplier = Mathf.Lerp(minMultiplier, maxMultiplier, t);

        _renderer.GetPropertyBlock(_block);
        _block.SetColor(EmissionColorId, baseEmission * multiplier);
        _renderer.SetPropertyBlock(_block);
    }
}
