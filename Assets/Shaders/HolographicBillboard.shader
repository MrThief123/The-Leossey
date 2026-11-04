// COMP30019 - Graphics and Interaction
// Hash one-liner from https://thebookofshaders.com/10/
// Transparency and blending adapted from workshop 6:
// https://github.com/feit-comp30019/workshop-6
// GRA-45: procedural hologram surface (theme 2)
// P2 extension: panels watch Leo (_LeoPos from TrainEpisode).

//UNITY_SHADER_NO_UPGRADE

Shader "COMP30019/HolographicBillboard"
{
	Properties
	{
		[Header(Colour)]
		_TintColour ("Hologram tint", Color) = (0.247, 0.878, 0.910, 1.0)
		_GlowColour ("Edge glow colour", Color) = (0.75, 1.0, 1.0, 1.0)
		_Brightness ("Brightness", Range(0.0, 4.0)) = 1.4
		_Opacity ("Overall opacity", Range(0.0, 1.0)) = 0.85

		[Header(Scanlines)]
		_ScanDensity ("Scanline density", Range(1.0, 400.0)) = 140.0
		_ScanSpeed ("Scanline scroll speed", Range(-8.0, 8.0)) = -1.5
		_ScanStrength ("Scanline strength", Range(0.0, 1.0)) = 0.55
		_ScanSharpness ("Scanline sharpness", Range(0.5, 8.0)) = 1.6

		[Header(Refresh sweep)]
		_SweepSpeed ("Sweep speed", Range(0.0, 3.0)) = 0.45
		_SweepWidth ("Sweep width", Range(0.01, 0.6)) = 0.12
		_SweepStrength ("Sweep strength", Range(0.0, 3.0)) = 1.1

		[Header(Procedural ad content)]
		_ContentRows ("Content rows", Range(2.0, 40.0)) = 14.0
		_ContentDensity ("Content density", Range(0.0, 1.0)) = 0.62
		_ContentScroll ("Content scroll speed", Range(-4.0, 4.0)) = 0.35
		_ContentStrength ("Content strength", Range(0.0, 1.0)) = 0.8

		[Header(Rim and border)]
		_FresnelPower ("Fresnel power", Range(0.2, 8.0)) = 2.2
		_FresnelStrength ("Fresnel strength", Range(0.0, 3.0)) = 1.0
		_BorderWidth ("Border width", Range(0.0, 0.25)) = 0.035
		_BorderStrength ("Border strength", Range(0.0, 3.0)) = 1.2

		[Header(Instability)]
		_FlickerAmount ("Flicker amount", Range(0.0, 1.0)) = 0.18
		_FlickerSpeed ("Flicker speed", Range(0.0, 60.0)) = 22.0
		_GlitchRate ("Glitch rate", Range(0.0, 20.0)) = 4.0
		_GlitchBands ("Glitch band count", Range(1.0, 60.0)) = 18.0
		_GlitchTear ("Glitch tear (fragment)", Range(0.0, 0.5)) = 0.09
		_GlitchPush ("Glitch push (vertex)", Range(0.0, 0.5)) = 0.06

		[Header(Watching Leo (P2))]
		// 0 by default, so EVA and the test materials ignore _LeoPos
		_WatchAmount ("Watch amount", Range(0.0, 1.0)) = 0.0
		_WatchRange ("Watch range along track (m)", Range(1.0, 40.0)) = 12.0
		_AlertColour ("Alert colour", Color) = (1.0, 0.2, 0.25, 1.0)
		_EyeSize ("Eye size", Range(0.05, 0.5)) = 0.3

		// per-billboard offset, set by Billboard. Panels share one material,
		// so without it they all show the same ad and glitch on the same frame
		[HideInInspector] _Phase ("Phase offset", Range(0.0, 6.2831853)) = 0.0

		// panel width / height, set by Billboard so the eye stays round
		[HideInInspector] _Aspect ("Aspect", Float) = 1.0
	}

	SubShader
	{
		Tags
		{
			"Queue" = "Transparent"
			"RenderType" = "Transparent"
			"IgnoreProjector" = "True"
		}

		Pass
		{
			// scanline gaps end up low alpha, so the city shows through
			Blend SrcAlpha OneMinusSrcAlpha

			// no depth write, or the near panels occlude the far ones
			ZWrite Off

			// two-sided - the skip menu can drop the camera behind a panel
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			uniform float4 _TintColour;
			uniform float4 _GlowColour;
			uniform float _Brightness;
			uniform float _Opacity;

			uniform float _ScanDensity;
			uniform float _ScanSpeed;
			uniform float _ScanStrength;
			uniform float _ScanSharpness;

			uniform float _SweepSpeed;
			uniform float _SweepWidth;
			uniform float _SweepStrength;

			uniform float _ContentRows;
			uniform float _ContentDensity;
			uniform float _ContentScroll;
			uniform float _ContentStrength;

			uniform float _FresnelPower;
			uniform float _FresnelStrength;
			uniform float _BorderWidth;
			uniform float _BorderStrength;

			uniform float _FlickerAmount;
			uniform float _FlickerSpeed;
			uniform float _GlitchRate;
			uniform float _GlitchBands;
			uniform float _GlitchTear;
			uniform float _GlitchPush;
			uniform float _Phase;

			uniform float _WatchAmount;
			uniform float _WatchRange;
			uniform float4 _AlertColour;
			uniform float _EyeSize;
			uniform float _Aspect;

			// global, set by TrainEpisode every frame
			uniform float4 _LeoPos;

			static const float PI = 3.14159265;

			struct vertIn
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
			};

			struct vertOut
			{
				float4 vertex : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				float3 worldVertex : TEXCOORD2;
				float glitch : TEXCOORD3; // this frame's glitch strength
				float watch : TEXCOORD4; // 0 = showing the ad, 1 = watching Leo
				float2 look : TEXCOORD5; // which way Leo is, in the panel's x/y
			};

			// random between [0, 1), so every pixel hashing the same band agrees
			float Hash(float n)
			{
				return frac(sin(n * 12.9898) * 43758.5453);
			}

			// most ticks don't fire - a clean sine reads as a pulse, this
			// reads as a projector losing sync
			float GlitchEvent(float tick)
			{
				float fired = step(0.80, Hash(tick));
				return fired * (0.45 + 0.55 * Hash(tick + 17.0));
			}

			vertOut vert(vertIn v)
			{
				vertOut o;

				float tick = floor(_Time.y * _GlitchRate);
				float glitch = GlitchEvent(tick + _Phase);

				// shove the panel sideways during a glitch. Object space, so
				// before the MVP - after it, x would mean sideways on screen
				float direction = Hash(tick + 3.0 + _Phase) * 2.0 - 1.0;
				float3 displaced = v.vertex.xyz;
				displaced.x += _GlitchPush * glitch * direction;

				o.vertex = mul(UNITY_MATRIX_MVP, float4(displaced, 1.0));
				o.uv = v.uv;

				// inverse transpose, or non-uniform scale tilts the normals
				float3x3 normalMatrix = transpose((float3x3)unity_WorldToObject);
				o.worldNormal = normalize(mul(normalMatrix, v.normal));
				o.worldVertex = mul(unity_ObjectToWorld, float4(displaced, 1.0)).xyz;
				o.glitch = glitch;

				// panel centre: the model matrix times the origin, which is just
				// its translation column
				float3 centre = mul(unity_ObjectToWorld, float4(0.0, 0.0, 0.0, 1.0)).xyz;

				// watch Leo: full when the panel is level with him along the
				// track (z), fading out over _WatchRange either side. 
				o.watch = (1.0 - saturate(abs(centre.z - _LeoPos.z) / _WatchRange)) * _WatchAmount;

				// direction to Leo in the panel's own axes
				float3 toLeo = mul((float3x3)unity_WorldToObject, _LeoPos.xyz - centre);
				o.look = normalize(toLeo).xy;

				return o;
			}

			fixed4 frag(vertOut i) : SV_Target
			{
				float time = _Time.y;
				float tick = floor(time * _GlitchRate);

				// slide whole horizontal bands sideways while a glitch fires
				float2 uv = i.uv;
				float band = floor(uv.y * _GlitchBands);
				float tear = Hash(band + tick * 7.0 + _Phase) * 2.0 - 1.0;
				uv.x = frac(uv.x + tear * _GlitchTear * i.glitch);

				// the "ad": rows of bars of random length, scrolling. No
				// texture, so it costs nothing against the 250MB budget
				float rowCoord = uv.y * _ContentRows + time * _ContentScroll;
				float row = floor(rowCoord);
				float rowFrac = frac(rowCoord);

				float present = step(1.0 - _ContentDensity, Hash(row + _Phase));
				float start = 0.06 + 0.22 * Hash(row + 9.0 + _Phase);
				float barLength = 0.12 + 0.74 * Hash(row + 5.0 + _Phase);

				// gutter each side of the bar so rows read as separate lines
				float gutter = step(0.18, rowFrac) * step(rowFrac, 0.78);
				float bar = step(start, uv.x) * step(uv.x, start + barLength);
				float content = present * gutter * bar;

				// the ad gives way to an eye while the panel watches Leo. Scale
				// x by the panel's aspect, or the eye stretches on wide panels
				float2 p = (uv - 0.5) * float2(_Aspect, 1.0);
				float d = length(p);

				float iris = step(abs(d - _EyeSize), 0.015);

				float2 pupilCentre = i.look * _EyeSize * 0.45;
				float pupil = step(length(p - pupilCentre), _EyeSize * 0.38);

				float eye = max(iris, pupil);
				content = lerp(content, eye, i.watch);

				// frac gives a repeating sawtooth, sin(PI * saw) rounds each
				// tooth into a band, the exponent tightens it
				float saw = frac(uv.y * _ScanDensity + time * _ScanSpeed);
				float stripe = pow(abs(sin(saw * PI)), _ScanSharpness);
				float scan = lerp(1.0, stripe, _ScanStrength);

				// one bright bar travelling up the panel on its own cycle
				float sweepPos = frac(time * _SweepSpeed + _Phase);
				float sweep = smoothstep(_SweepWidth, 0.0, abs(uv.y - sweepPos)) * _SweepStrength;

				// rim = 1 - |N.V|, so faces turning away flare. abs because
				// Cull Off means back faces arrive with flipped normals
				float3 N = normalize(i.worldNormal);
				float3 V = normalize(_WorldSpaceCameraPos - i.worldVertex);
				float rim = pow(1.0 - saturate(abs(dot(N, V))), _FresnelPower) * _FresnelStrength;

				// head-on the fresnel is ~0, so draw the frame from UV instead
				float2 edge = min(uv, 1.0 - uv);
				float border = (1.0 - smoothstep(0.0, _BorderWidth, min(edge.x, edge.y))) * _BorderStrength;

				float flicker = 1.0 - _FlickerAmount * Hash(floor(time * _FlickerSpeed) + _Phase);

				// faint pane + content + sweep, cut by the scanlines. Rim and
				// border go on after, so the frame survives the scan gaps
				float body = 0.18 + _ContentStrength * content;
				float luminance = (body + sweep) * scan * flicker;

				// cyan advert -> red alert while watching
				float3 tint = lerp(_TintColour.rgb, _AlertColour.rgb, i.watch);
				float3 glowColour = lerp(_GlowColour.rgb, _AlertColour.rgb, i.watch);

				float3 colour = tint * luminance * _Brightness;
				colour += glowColour * (rim + border) * flicker;

				float alpha = saturate(luminance * 0.9 + rim + border) * _Opacity;

				return fixed4(colour, alpha);
			}
			ENDCG
		}
	}

	Fallback Off
}
