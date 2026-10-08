using UnityEngine;
using System.Collections;

public class EmergencyLightFlicker : MonoBehaviour
{
    [SerializeField] private Light emergencyLight;

    [Header("Appearance")]
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashIntensity = 3f;

    [Header("Flash Timing")]
    [SerializeField] private float onDuration = 0.15f;
    [SerializeField] private float offDuration = 0.35f;

    [Header("Startup Delay")]
    [SerializeField] private float startDelay = 0f;

    private void Start()
    {
        if (emergencyLight == null)
            emergencyLight = GetComponentInChildren<Light>();

        emergencyLight.color = flashColor;
        emergencyLight.intensity = flashIntensity;
        emergencyLight.renderMode = LightRenderMode.ForcePixel;
        emergencyLight.enabled = false;

        StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        while (true)
        {
            emergencyLight.enabled = true;
            yield return new WaitForSeconds(onDuration);

            emergencyLight.enabled = false;
            yield return new WaitForSeconds(offDuration);
        }
    }
}
