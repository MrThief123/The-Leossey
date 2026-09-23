// SimpleBloom
//
// A minimal, hand-rolled bloom effect for the Built-in Render Pipeline. This
// project has no Post-Processing package installed, so this skips that
// dependency entirely and uses Unity's older (but still supported)
// OnRenderImage full-screen effect path instead: SimpleBloom.cs blits the
// camera's rendered frame through the three passes below in turn.
//
// The idea behind bloom itself: real bright light sources (like Leo's
// flashlight beam hitting a wall close up) don't just light the surface --
// some of that brightness "bleeds" into the surrounding image once it
// exceeds what the eye/sensor can resolve. We fake that by finding the
// brightest pixels, blurring just those, and adding the blurred result back
// on top of the sharp original.
//
//   Pass 0 (Extract): keep only pixels brighter than _Threshold.
//   Pass 1 (Blur):     blur that bright-only image (run twice by the script,
//                       once horizontally and once vertically, which is
//                       cheaper than a full 2D blur kernel).
//   Pass 2 (Composite): add the blurred glow back onto the original frame.

Shader "Custom/SimpleBloom"
{
    Properties
    {
        // These textures are supplied automatically by Unity/C# at runtime.
        // They are not intended to be manually changed in the Inspector.
        _MainTex ("Source", 2D) = "white" {}
        _BloomTex ("Bloom", 2D) = "black" {}

        // These values are controlled by SimpleBloom.cs.
        _Threshold ("Brightness Threshold", Range(0, 2)) = 0.8
        _Intensity ("Bloom Intensity", Range(0, 3)) = 0.6
        _BlurSize ("Blur Sample Spacing", Range(0, 5)) = 1.5
        _BlurDir ("Blur Direction", Vector) = (1, 0, 0, 0)
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        // ---- Pass 0: Extract ----
        // Anything below the threshold is discarded (black), so only the
        // hottest highlights survive to be blurred and re-added later.
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Threshold;

            fixed4 frag (v2f_img i) : SV_Target
            {
                // Read the original camera image.
                //
                // This was previously x_MainTex, which was a typo.
                // It must match the sampler declared above: _MainTex.
                fixed4 col = tex2D(_MainTex, i.uv);

                // Perceived brightness, weighted toward how sensitive human
                // vision is to each channel, rather than a flat average.
                float brightness = dot(
                    col.rgb,
                    float3(0.299, 0.587, 0.114)
                );

                // smoothstep rather than a hard cutoff so the glow fades in
                // instead of popping on/off at the threshold edge.
                float contribution = smoothstep(
                    _Threshold,
                    _Threshold + 0.2,
                    brightness
                );

                return fixed4(col.rgb * contribution, 1);
            }
            ENDCG
        }

        // ---- Pass 1: Blur ----
        // A small fixed-radius weighted blur along a single axis, run twice
        // from the C# side (horizontal then vertical) to approximate a full
        // gaussian blur for roughly a third of the sample cost.
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BlurSize;
            float4 _BlurDir;

            fixed4 frag (v2f_img i) : SV_Target
            {
                // Texel size converts the "1 pixel" step below into UV
                // space, so the blur radius stays consistent regardless of
                // the render texture's resolution.
                float2 step = _MainTex_TexelSize.xy
                            * _BlurSize
                            * _BlurDir.xy;

                // 5-tap weighted average, heaviest in the centre. Cheap, and
                // plenty smooth once run in both directions.
                fixed4 sum = tex2D(_MainTex, i.uv) * 0.4;

                sum += tex2D(
                    _MainTex,
                    i.uv + step * 1.0
                ) * 0.24;

                sum += tex2D(
                    _MainTex,
                    i.uv - step * 1.0
                ) * 0.24;

                sum += tex2D(
                    _MainTex,
                    i.uv + step * 2.0
                ) * 0.06;

                sum += tex2D(
                    _MainTex,
                    i.uv - step * 2.0
                ) * 0.06;

                return sum;
            }
            ENDCG
        }

        // ---- Pass 2: Composite ----
        // Simple additive blend of the sharp original and the blurred glow.
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _BloomTex;
            float _Intensity;

            fixed4 frag (v2f_img i) : SV_Target
            {
                // The original sharp camera image.
                fixed4 original = tex2D(_MainTex, i.uv);

                // The blurred bright areas generated by Pass 1.
                fixed4 bloom = tex2D(_BloomTex, i.uv);

                // Add the blurred glow back onto the original image.
                return original + bloom * _Intensity;
            }
            ENDCG
        }
    }
}