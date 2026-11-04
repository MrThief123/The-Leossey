// Original Cg/HLSL code stub copyright (c) 2010-2012 SharpDX - Alexandre Mutel
// 
// Adapted for COMP30019 by Jeremy Nicholson, 10 Sep 2012
// Adapted further by Chris Ewin, 23 Sep 2013
// Adapted further (again) by Alex Zable (port to Unity), 19 Aug 2016
// Adapted further (again (again)) by Skanda, 7th Sep 2026

// COMP30019 - Graphics and Interaction
// Illumination implemented based on the workshop 5 Phong solution:
// https://github.com/feit-comp30019/workshop-5-solution
// Sine vertex displacement based on the workshop 4 DeformationShader:
// https://github.com/feit-comp30019/workshop-4
// Layered sums-of-sines approach from workshop 6:
// https://github.com/feit-comp30019/workshop-6

//Linear ticket:
// GRA-47: vertex displacement + Blinn-Phong shading
// P2 extension: threat glow (_Threat/_TargetDir from Drone.cs).

//UNITY_SHADER_NO_UPGRADE

Shader "COMP30019/DroneShader"
{
	Properties
	{
		_BaseColour ("Base Colour", Color) = (0.42, 0.44, 0.48, 1.0)
		_CrestColour ("Crest Colour", Color) = (0.62, 0.44, 0.34, 1.0)
		// UNITY_LIGHTMODEL_AMBIENT comes out black with Skybox ambient, so expose it here
		_AmbientColour ("Ambient Colour", Color) = (0.1, 0.11, 0.14, 1.0)

		_Ka ("Ka (ambient)", Range(0.0, 2.0)) = 1.0
		_Kd ("Kd (diffuse)", Range(0.0, 2.0)) = 1.0
		_Ks ("Ks (specular)", Range(0.0, 2.0)) = 1.0
		_SpecN ("Specular exponent", Range(1.0, 200.0)) = 40.0

		_Amplitude ("Wave amplitude", Range(0.0, 0.25)) = 0.12
		_Frequency ("Wave frequency", Range(0.5, 20.0)) = 6.0
		_Speed ("Wave speed", Range(0.0, 10.0)) = 2.0
		_NormalFix ("Normal correction", Range(0.0, 1.0)) = 1.0
		// high freq makes the gradient bigger than the normal and flips crests
		_MaxTilt ("Max normal tilt", Range(0.0, 2.0)) = 1.0

		// per-drone offset from DronePhase, as object-to-world phase tied speed to position.
		_Phase ("Phase offset", Range(0.0, 6.2831853)) = 0.0

		// the side facings Leo heats up as the drone closes in
		// HDR so it can go past 1 and read as hot against the copper crests
		[HDR] _HeatColour ("Heat colour", Color) = (2.0, 0.15, 0.05, 1.0)
		_HeatPower ("Heat facing power", Range(0.5, 8.0)) = 1.5
		_PulseRate ("Heat pulse rate", Range(0.0, 20.0)) = 8.0
		_ThreatSwell ("Amplitude gain at full threat", Range(0.0, 3.0)) = 1.0

		// set every frame by Drone.cs
		[HideInInspector] _Threat ("Threat", Range(0.0, 1.0)) = 0.0
		[HideInInspector] _TargetDir ("Direction to Leo (world)", Vector) = (0.0, 0.0, 1.0, 0.0)
	}
	SubShader
	{
		Pass
		{
			Tags { "LightMode" = "ForwardBase" }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"
			#include "UnityLightingCommon.cginc"

			uniform float4 _BaseColour;
			uniform float4 _CrestColour;
			uniform float4 _AmbientColour;
			uniform float _Ka;
			uniform float _Kd;
			uniform float _Ks;
			uniform float _SpecN;
			uniform float _Amplitude;
			uniform float _Frequency;
			uniform float _Speed;
			uniform float _NormalFix;
			uniform float _MaxTilt;
			uniform float _Phase;
			uniform float4 _HeatColour;
			uniform float _HeatPower;
			uniform float _PulseRate;
			uniform float _ThreatSwell;
			uniform float _Threat;
			uniform float4 _TargetDir;

			// picked so they're not parallel / axis-aligned
			static const float3 WAVE_DIR_0 = normalize(float3(1.0, 0.35, 0.15));
			static const float3 WAVE_DIR_1 = normalize(float3(-0.25, 1.0, 0.4));
			static const float3 WAVE_DIR_2 = normalize(float3(0.3, -0.2, 1.0));

			static const float WAVE_TOTAL = 1.75;

			struct vertIn
			{
				float4 vertex : POSITION;
				float4 normal : NORMAL;
			};

			struct vertOut
			{
				float4 vertex : SV_POSITION;
				float4 worldVertex : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				float4 waveGradient : TEXCOORD2; // xyz = gradient, w = displacement
			};

			float4 Wave(float3 position, float3 direction, float frequency, float amplitude, float speed, float phase)
			{
				float theta = frequency * dot(direction, position) + speed * _Time.y + phase;

				return float4(amplitude * frequency * cos(theta) * direction,
				              amplitude * sin(theta));
			}

			vertOut vert(vertIn v)
			{
				vertOut o;

				float3 position = v.vertex.xyz;

				// the hull swells as Leo gets close. Amplitude, not speed:
				float amplitude = _Amplitude * (1.0 + _Threat * _ThreatSwell);

				// three octaves + _Phase from DronePhase (MaterialPropertyBlock)
				float4 wave = Wave(position, WAVE_DIR_0, _Frequency, amplitude, _Speed, _Phase)
				            + Wave(position, WAVE_DIR_1, _Frequency * 2.0, amplitude * 0.5, _Speed * 1.6, _Phase)
				            + Wave(position, WAVE_DIR_2, _Frequency * 4.0, amplitude * 0.25, _Speed * 2.3, _Phase);

				// displace along normal so the hull doesn't open up
				float4 displaced = float4(position + v.normal.xyz * wave.w, 1.0);

				float3x3 normalMatrix = transpose((float3x3)unity_WorldToObject);
				float scale = length(unity_ObjectToWorld._m00_m10_m20);

				o.worldVertex = mul(unity_ObjectToWorld, displaced);
				o.worldNormal = normalize(mul(normalMatrix, v.normal.xyz));
				o.waveGradient = float4(mul(normalMatrix, wave.xyz) * scale, wave.w);
				o.vertex = mul(UNITY_MATRIX_MVP, displaced);

				return o;
			}

			fixed4 frag(vertOut v) : SV_Target
			{
				float3 rawNormal = normalize(v.worldNormal);

				// displace normals with the wave gradient (_NormalFix = 0 to A/B)
				float3 gradient = v.waveGradient.xyz;
				float3 tangentialGradient = gradient - dot(gradient, rawNormal) * rawNormal;

				// lock mag only, don't squash each component
				float tilt = length(tangentialGradient);
				if (tilt > _MaxTilt)
				{
					tangentialGradient *= _MaxTilt / tilt;
				}

				float3 N = normalize(rawNormal - _NormalFix * tangentialGradient);

				// crest height -> albedo tint
				float crest = saturate(v.waveGradient.w / max(_Amplitude * WAVE_TOTAL, 0.0001));
				float3 albedo = lerp(_BaseColour.rgb, _CrestColour.rgb, crest);

				// Blinn-Phong (workshop 5), no fAtt, directional light
				float3 amb = albedo * _AmbientColour.rgb * _Ka;

				float3 L = normalize(_WorldSpaceLightPos0.xyz);
				float3 dif = _LightColor0.rgb * _Kd * albedo * saturate(dot(L, N));

				float3 V = normalize(_WorldSpaceCameraPos - v.worldVertex.xyz);
				float3 H = normalize(V + L);
				float3 spe = _LightColor0.rgb * _Ks * pow(saturate(dot(N, H)), _SpecN);

				// threat glow: the rippled normal facing Leo heats up. added lighting
				float facing = pow(saturate(dot(N, normalize(_TargetDir.xyz))), _HeatPower);
				float pulse = 0.65 + 0.35 * sin(_Time.y * _PulseRate + _Phase);
				float heat = facing * lerp(0.35, 1.0, crest) * _Threat * pulse;
				float3 glow = _HeatColour.rgb * heat;

				return float4(amb + dif + spe + glow, _BaseColour.a);
			}
			ENDCG
		}
	}

	Fallback "Diffuse"
}
