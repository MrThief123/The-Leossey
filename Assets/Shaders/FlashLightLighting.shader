Shader "Custom/FlashlightLighting"
{
    Properties
    {
        _AmbientStrength
            ("Ambient Glow Strength", Range(0, 1)) = 0.12

        _AmbientRange
            ("Ambient Glow Range", Range(0.5, 10)) = 4.0

        _AmbientFalloff
            ("Ambient Falloff", Range(0.5, 5)) = 2.0

        _AmbientSpread
            ("Ambient Spread", Range(0, 1)) = 0.5

        _AmbientColour
            ("Ambient Glow Colour", Color) = (1, 0.85, 0.7, 1)
    }

    SubShader
    {
        Pass
        {
            Blend One One
            ZTest LEqual
            ZWrite Off

            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float _AmbientStrength;
            float _AmbientRange;
            float _AmbientFalloff;
            float _AmbientSpread;
            float4 _AmbientColour;

            float3 _FlashlightPosition;
            float3 _FlashlightDirection;
            float _FlashlightRange;
            float _FlashlightSpotAngle;
            float4 _FlashlightColour;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 worldPosition : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex =
                    UnityObjectToClipPos(v.vertex);

                o.worldPosition =
                    mul(
                        unity_ObjectToWorld,
                        v.vertex
                    ).xyz;

                o.worldNormal =
                    UnityObjectToWorldNormal(
                        v.normal
                    );

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 flashlightDirection =
                    normalize(
                        _FlashlightDirection
                    );

                float3 fromFlashlight =
                    i.worldPosition -
                    _FlashlightPosition;

                float distanceAlongBeam =
                    dot(
                        fromFlashlight,
                        flashlightDirection
                    );

                float clampedBeamDistance =
                    clamp(
                        distanceAlongBeam,
                        0.0,
                        _FlashlightRange
                    );

                float3 closestPointOnBeam =
                    _FlashlightPosition +
                    flashlightDirection *
                    clampedBeamDistance;

                float distanceToBeam =
                    distance(
                        i.worldPosition,
                        closestPointOnBeam
                    );

                float beamDistanceFactor =
                    1.0 -
                    saturate(
                        distanceToBeam /
                        _AmbientRange
                    );

                beamDistanceFactor =
                    pow(
                        beamDistanceFactor,
                        _AmbientFalloff
                    );

                float beamPositionFactor =
                    step(
                        0.0,
                        distanceAlongBeam
                    ) *
                    step(
                        distanceAlongBeam,
                        _FlashlightRange
                    );

                float3 directionFromFlashlight =
                    normalize(
                        fromFlashlight
                    );

                float directionAmount =
                    dot(
                        flashlightDirection,
                        directionFromFlashlight
                    );

                float halfAngle =
                    radians(
                        _FlashlightSpotAngle * 0.5
                    );

                float normalConeLimit =
                    cos(
                        halfAngle
                    );

                float ambientConeLimit =
                    lerp(
                        normalConeLimit,
                        0.0,
                        _AmbientSpread
                    );

                float ambientCone =
                    smoothstep(
                        ambientConeLimit - 0.15,
                        ambientConeLimit + 0.15,
                        directionAmount
                    );

                float3 normal =
                    normalize(
                        i.worldNormal
                    );

                float3 directionToFlashlight =
                    normalize(
                        _FlashlightPosition -
                        i.worldPosition
                    );

                float surfaceFacing =
                    dot(
                        normal,
                        directionToFlashlight
                    );

                surfaceFacing =
                    surfaceFacing * 0.5 +
                    0.5;

                float surfaceResponse =
                    lerp(
                        1.0,
                        surfaceFacing,
                        _AmbientSpread
                    );

                float ambientAmount =
                    beamDistanceFactor *
                    beamPositionFactor *
                    ambientCone *
                    surfaceResponse *
                    0.35;

                ambientAmount *=
                    _AmbientStrength;

                float3 finalColour =
                    _AmbientColour.rgb *
                    _FlashlightColour.rgb *
                    ambientAmount;

                return fixed4(
                    finalColour,
                    1.0
                );
            }

            ENDCG
        }
    }
}