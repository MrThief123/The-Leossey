// COMP30019 - Graphics and Interaction
// Casino Mind-Fog Shader — Sean
//
// Theme 2: Surface Appearance and Procedural Effects
//
// Full-screen overlay shader applied to a UI Image in the Ep3_Casino scene.
// The fragment stage generates an animated procedural purple fog from layered
// sine waves over UV coordinates. A radial vignette closes in from screen
// edges. Around each completed match station a circular region is cleared
// using a distance-field mask.
//
// _Clarity (set by CasinoFogController from puzzle state) drives the fog
// pattern. The vignette uses a quadratic decay so it persists visibly through
// the first two station clears and only fully disappears at full clarity.
//
// Station clearing radius is perspective-corrected: CasinoFogController
// projects a world-space offset each frame and stores the resulting UV-space
// radius in _StationN.z, so the clearing circle maintains a constant
// world-space footprint regardless of camera distance.
//
// Linear ticket: GRA-46 (puzzle completion drives clarity)

//UNITY_SHADER_NO_UPGRADE

Shader "COMP30019/CasinoMindFog"
{
    Properties
    {
        // Required by UI Image; unused by the fog itself.
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}

        // Fog appearance
        _FogColour      ("Fog Colour",          Color)         = (0.54, 0.31, 0.82, 1)
        _FogDensity     ("Max Fog Density",     Range(0, 1))   = 1.0
        _FogScale       ("Fog Scale",           Float)         = 8.0
        _FogSpeed       ("Fog Speed",           Float)         = 1.0

        // Vignette
        _VignetteStrength ("Vignette Strength", Range(0, 1))   = 0.9
        _VignetteStart    ("Vignette Start",    Range(0, 1))   = 0.15

        // Gameplay-driven semantic parameter.
        // Set by CasinoFogController: 0 = fully fogged, 1 = clear.
        _Clarity        ("Mind Clarity",        Range(0, 1))   = 0.0

        // Station clearing zones.
        // _StationN = float4(uvX, uvY, perspectiveRadius, solved).
        // perspectiveRadius is computed each frame in CasinoFogController
        // from a world-space offset, so the clearing circle stays constant
        // in world space regardless of camera movement.
        // solved = 1 activates the mask, 0 suppresses it.
        _ClearFeather   ("Clear Feather",       Range(0, 0.1)) = 0.04
        _Station1       ("Station 1",           Vector)        = (0, 0, 0, 0)
        _Station2       ("Station 2",           Vector)        = (0, 0, 0, 0)
        _Station3       ("Station 3",           Vector)        = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            uniform float4 _FogColour;
            uniform float  _FogDensity;
            uniform float  _FogScale;
            uniform float  _FogSpeed;

            uniform float  _VignetteStrength;
            uniform float  _VignetteStart;

            uniform float  _Clarity;

            uniform float  _ClearFeather;
            uniform float4 _Station1;
            uniform float4 _Station2;
            uniform float4 _Station3;

            struct vertIn
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct vertOut
            {
                float4 vertex : SV_POSITION;
                float2 uv     : TEXCOORD0;
            };

            vertOut vert(vertIn v)
            {
                vertOut o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv     = v.uv;
                return o;
            }

            // Returns [0,1] circular clear mask for one station.
            // station.xy = screen UV position of station centre.
            // station.z  = UV-space radius, perspective-corrected by C# each frame.
            // station.w  = solved flag (1 = active, 0 = inactive).
            float StationClearMask(float2 uv, float4 station)
            {
                float d    = distance(uv, station.xy);
                float r    = station.z;
                float mask = 1.0 - smoothstep(r, r + _ClearFeather, d);
                return mask * station.w;
            }

            fixed4 frag(vertOut i) : SV_Target
            {
                float2 uv = i.uv;

                // Both fog and vignette use a quadratic decay so effects remain
                // dramatically visible at medium clarity (e.g. startClarity 0.5)
                // and only fade noticeably when approaching full clarity.
                // Linear decay halved density AND speed at clarity 0.5, making
                // the fog look like a flat static tint with no visible vignette.
                float fogStrength = 1.0 - _Clarity * _Clarity;

                // Fog animation speed scales down as the mind clears, but never
                // stops entirely — a residual drift reads as barely-contained chaos.
                float speed = _FogSpeed * (0.15 + 0.85 * fogStrength);

                // Three sine waves at irrational frequency and speed ratios so
                // they never form a repeating grid across the visible UV range.
                float wave1 = sin(uv.x *  _FogScale              + _Time.y * speed);
                float wave2 = sin(uv.y * (_FogScale * 1.3)       - _Time.y * speed * 0.8);
                float wave3 = sin((uv.x + uv.y) * (_FogScale * 0.7) + _Time.y * speed * 1.2);

                // Remap into [0.4, 1.0] so the centre of the screen is never
                // fully transparent — the fog always reads as thick.
                float fogPattern = (wave1 + wave2 + wave3) / 3.0 * 0.3 + 0.7;

                // Fog alpha controlled purely by fogStrength (cleared by puzzles).
                float fogAlpha = fogPattern * _FogDensity * fogStrength;

                // Vignette uses the same quadratic scale as fogStrength, so it
                // persists alongside the fog throughout the puzzle and only fades
                // when clarity is nearly full.
                float vignetteScale = 1.0 - _Clarity * _Clarity;
                float dist          = distance(uv, float2(0.5, 0.5));
                float vignette      = smoothstep(_VignetteStart, 1.0, dist);
                fogAlpha += vignette * _VignetteStrength * vignetteScale;

                // Station clearing: each solved station punches a soft hole in the fog.
                float clear = StationClearMask(uv, _Station1)
                            + StationClearMask(uv, _Station2)
                            + StationClearMask(uv, _Station3);

                // Clamp before applying so overlapping cleared zones don't compound.
                clear    = saturate(clear);
                fogAlpha *= (1.0 - clear);

                return fixed4(_FogColour.rgb, saturate(fogAlpha));
            }
            ENDCG
        }
    }

    Fallback Off
}
