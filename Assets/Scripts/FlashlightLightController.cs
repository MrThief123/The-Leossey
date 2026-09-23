using UnityEngine;

// Sends information about the actual flashlight
// to the custom ambient lighting shader.
[RequireComponent(typeof(Light))]
public class FlashlightLightController : MonoBehaviour
{
    private Light flashlight;

    void Awake()
    {
        flashlight = GetComponent<Light>();
    }

    void Update()
    {
        // Position of the flashlight.
        Shader.SetGlobalVector(
            "_FlashlightPosition",
            transform.position
        );

        // Direction the flashlight is pointing.
        Shader.SetGlobalVector(
            "_FlashlightDirection",
            transform.forward
        );

        // Range of the real Spot Light.
        Shader.SetGlobalFloat(
            "_FlashlightRange",
            flashlight.range
        );

        // Angle of the real Spot Light.
        Shader.SetGlobalFloat(
            "_FlashlightSpotAngle",
            flashlight.spotAngle
        );

        // Colour of the real Spot Light.
        Shader.SetGlobalColor(
            "_FlashlightColour",
            flashlight.color
        );
    }
}