// COMP30019 - Graphics and Interaction

using UnityEngine;

// Drives the Custom/SimpleBloom shader as a full-screen camera effect.
//
// There's no Post-Processing package in this project, so this uses Unity's
// built-in OnRenderImage hook instead: every frame, Unity hands this script
// the camera's finished image before it reaches the screen, and expects it
// back after whatever processing this does. That's the same mechanism the
// Post-Processing package itself is built on, just without the extra
// dependency for one effect.
//
// Attach this to the camera that actually renders the game view (the
// EpisodeCamera rig). With the flashlight as the brightest thing in most
// rooms once the environment lighting is turned down, this reads as the
// beam gently glowing on nearby surfaces rather than a sharp lit disc.
[RequireComponent(typeof(Camera))]
public class SimpleBloom : MonoBehaviour
{
    [Header("Bloom")]
    [SerializeField] private Shader bloomShader;

    // How bright a pixel needs to be before it contributes to the glow.
    // Scene lighting is intentionally dark (see RenderSettings ambient +
    // the Directional Light in Ep1_Office), so only the flashlight's hotspot
    // and similarly bright highlights should cross this.
    [SerializeField, Range(0.0f, 2.0f)]
    private float threshold = 0.8f;

    // How strongly the glow is added back over the sharp image.
    [SerializeField, Range(0.0f, 3.0f)]
    private float intensity = 0.6f;

    // Wider spacing = a softer, more spread-out glow; run multiple times
    // for a smoother falloff at a modest extra cost.
    [SerializeField, Range(0.5f, 4.0f)]
    private float blurSize = 1.5f;

    [SerializeField, Range(1, 4)]
    private int blurIterations = 2;

    // Bloom is rendered at a fraction of the screen resolution -- glow is
    // meant to look soft, so the blur hides the downscale, and it cuts the
    // per-pixel cost of every pass considerably.
    [SerializeField, Range(1, 4)]
    private int downsample = 2;

    private Material bloomMaterial;

    private void OnEnable()
    {
        // If no shader was manually assigned in the Inspector, find the
        // shader using its Unity shader name.
        if (this.bloomShader == null)
        {
            this.bloomShader = Shader.Find("Custom/SimpleBloom");
        }

        // Create a runtime material using the bloom shader.
        //
        // This is important: the material used for rendering is created here,
        // rather than being the material asset shown in the Project window.
        // The Inspector values below are therefore the actual source of truth
        // for the bloom settings.
        if (this.bloomShader != null)
        {
            this.bloomMaterial = new Material(this.bloomShader)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
        }
    }

    private void OnDisable()
    {
        // Clean up the runtime material when the component is disabled.
        if (this.bloomMaterial != null)
        {
            DestroyImmediate(this.bloomMaterial);
            this.bloomMaterial = null;
        }
    }

    private void OnRenderImage(
        RenderTexture source,
        RenderTexture destination
    )
    {
        // If no shader was found, pass the frame through untouched rather
        // than rendering nothing.
        if (this.bloomMaterial == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        // ------------------------------------------------------------
        // Pass the Inspector values from this C# component to the shader.
        // ------------------------------------------------------------

        // Controls which pixels are bright enough to produce bloom.
        this.bloomMaterial.SetFloat(
            "_Threshold",
            this.threshold
        );

        // Controls how strongly the blurred glow is added to the image.
        this.bloomMaterial.SetFloat(
            "_Intensity",
            this.intensity
        );

        // Controls how far apart the blur samples are.
        this.bloomMaterial.SetFloat(
            "_BlurSize",
            this.blurSize
        );

        // Calculate the smaller render texture used for the bloom.
        var width = Mathf.Max(
            1,
            source.width / this.downsample
        );

        var height = Mathf.Max(
            1,
            source.height / this.downsample
        );

        // ------------------------------------------------------------
        // Pass 0: Extract bright pixels.
        // ------------------------------------------------------------
        //
        // The shader receives the camera image and keeps only pixels
        // above the brightness threshold.

        var bright = RenderTexture.GetTemporary(
            width,
            height,
            0,
            source.format
        );

        Graphics.Blit(
            source,
            bright,
            this.bloomMaterial,
            0
        );

        // ------------------------------------------------------------
        // Pass 1: Blur the extracted bright pixels.
        // ------------------------------------------------------------
        //
        // Each iteration performs:
        //
        //     Horizontal blur
        //            ↓
        //     Vertical blur
        //
        // Doing the two directions separately is cheaper than using a
        // large 2D blur kernel.

        for (var i = 0; i < this.blurIterations; i++)
        {
            // -------------------------
            // Horizontal blur
            // -------------------------

            var horizontal = RenderTexture.GetTemporary(
                width,
                height,
                0,
                source.format
            );

            this.bloomMaterial.SetVector(
                "_BlurDir",
                new Vector4(1.0f, 0.0f, 0.0f, 0.0f)
            );

            Graphics.Blit(
                bright,
                horizontal,
                this.bloomMaterial,
                1
            );

            RenderTexture.ReleaseTemporary(bright);

            // -------------------------
            // Vertical blur
            // -------------------------

            bright = RenderTexture.GetTemporary(
                width,
                height,
                0,
                source.format
            );

            this.bloomMaterial.SetVector(
                "_BlurDir",
                new Vector4(0.0f, 1.0f, 0.0f, 0.0f)
            );

            Graphics.Blit(
                horizontal,
                bright,
                this.bloomMaterial,
                1
            );

            RenderTexture.ReleaseTemporary(horizontal);
        }

        // ------------------------------------------------------------
        // Pass 2: Composite.
        // ------------------------------------------------------------
        //
        // Add the blurred bloom texture back onto the original sharp
        // camera image.

        this.bloomMaterial.SetTexture(
            "_BloomTex",
            bright
        );

        Graphics.Blit(
            source,
            destination,
            this.bloomMaterial,
            2
        );

        // The bloom texture is no longer needed after compositing.
        RenderTexture.ReleaseTemporary(bright);
    }
}
