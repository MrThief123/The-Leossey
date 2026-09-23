// FlashlightLens
//
// Replaces the flashlight lens's stock Standard-shader glass material with a
// small hand-written glow shader, so the lens itself reads as "lit" (the
// visible source of the beam) rather than just a semi-transparent piece of
// glass sitting in front of a real-time Spot Light.
//
// Written for the Built-in Render Pipeline (this project has no URP/HDRP
// package installed), using a single forward-rendered, unlit CGPROGRAM pass.
// It is deliberately unlit: the glow it draws represents the bulb shining
// *through* the lens, which should stay constant regardless of the scene's
// ambient lighting -- letting real scene lights dim it would look wrong for a
// light source.
Shader "Custom/FlashlightLens"
{
    Properties
    {
        // The bulb's own colour, before any glow shaping is applied.
        _GlowColor ("Glow Color", Color) = (1, 0.95, 0.8, 1)

        // Flat brightness added across the whole lens, so it never reads as
        // fully dark even head-on.
        _GlowIntensity ("Glow Intensity", Range(0, 5)) = 1.5

        // How tightly the rim brightening hugs the edge of the lens.
        // Higher values = a thinner, sharper ring; lower values = a broader
        // glow that fades in gradually across the whole face.
        _RimPower ("Rim Falloff", Range(0.1, 8)) = 2.5

        // How much brighter the rim gets relative to the flat glow -- this
        // is what sells the "light scattering through curved glass" look,
        // since real lenses appear brightest at a grazing viewing angle.
        _RimIntensity ("Rim Intensity", Range(0, 5)) = 2.0

        // Subtle brightness wobble over time so the bulb doesn't look like a
        // static, perfectly even light -- real filament/LED torches flicker
        // slightly. Set to 0 to disable.
        _FlickerSpeed ("Flicker Speed", Range(0, 20)) = 8
        _FlickerAmount ("Flicker Amount", Range(0, 1)) = 0.08

        // Overall transparency of the lens, independent of the glow shaping
        // above -- keeps it readable as glass rather than a solid disc.
        _Alpha ("Base Alpha", Range(0, 1)) = 0.6
    }

    SubShader
    {
        // Transparent + its own queue so it draws after opaque geometry and
        // blends with whatever is visible through the glass.
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        LOD 100

        // Standard alpha blending; no depth writes, or the lens would
        // occlude things behind it despite being see-through.
        //
        // Cull Off rather than the usual Cull Back: this is a thin curved
        // lens shell, and depending on which way its normals face relative
        // to the camera, culling back faces can discard every triangle and
        // render nothing at all -- which looks identical to "no property
        // change had any effect" (there's nothing on screen to change).
        // Rendering both sides costs a bit more but guarantees it's visible.
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
            };

            fixed4 _GlowColor;
            float _GlowIntensity;
            float _RimPower;
            float _RimIntensity;
            float _FlickerSpeed;
            float _FlickerAmount;
            float _Alpha;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);

                // World-space normal and view direction are computed once
                // here in the vertex stage and interpolated, rather than
                // recomputed per-pixel, since the lens is a simple low-poly
                // dome and the extra precision from a per-pixel normal
                // wouldn't be visible.
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.viewDir = normalize(_WorldSpaceCameraPos - worldPos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 normal = normalize(i.worldNormal);
                float3 viewDir = normalize(i.viewDir);

                // Fresnel term: ~0 when looking straight at the lens
                // (normal parallel to view direction), rising to ~1 at
                // grazing angles. This is the classic "rim light" trick,
                // reused here to fake light scattering through curved glass
                // instead of lighting a surface from an external source.
                float fresnel = pow(
                    saturate(1.0 - dot(normal, viewDir)),
                    _RimPower
                );

                // A simple sine wave in world time. _Time.y is seconds
                // since level load, so this needs no extra script or state
                // to animate -- it just runs for as long as the material
                // is visible.
                float flicker = 1.0 +
                    sin(_Time.y * _FlickerSpeed) * _FlickerAmount;

                // Flat glow plus a rim boost, both scaled by the flicker so
                // the whole lens brightens and dims together.
                fixed3 glow = _GlowColor.rgb *
                    (_GlowIntensity + fresnel * _RimIntensity) *
                    flicker;

                return fixed4(glow, _Alpha);
            }
            ENDCG
        }
    }
}