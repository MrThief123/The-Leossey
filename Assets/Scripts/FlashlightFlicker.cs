using UnityEngine;
using System.Collections;

public class FlashlightFlicker : MonoBehaviour
{
    [SerializeField] private Light flashlight;

    [Header("Time Between Flicker Events")]
    [SerializeField] private float minInterval = 10f;
    [SerializeField] private float maxInterval = 30f;

    [Header("Flicker Speed")]
    [SerializeField] private float flickerDelay = 0.12f;

    [Header("Number of Flickers")]
    [SerializeField] private int flickerCount = 4;

    private float timer;
    private bool flickering = false;

    private void Start()
    {
        if (flashlight == null)
            flashlight = GetComponentInChildren<Light>();

        flashlight.enabled = true;

        // Wait 10–30 seconds before the first flicker.
        timer = Random.Range(minInterval, maxInterval);
    }

    private void Update()
    {
        if (flickering)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            StartCoroutine(Flicker());

            // Wait another random 10–30 seconds
            // before the next flicker event.
            timer = Random.Range(minInterval, maxInterval);
        }
    }

    private IEnumerator Flicker()
    {
        flickering = true;

        for (int i = 0; i < flickerCount; i++)
        {
            // OFF
            flashlight.enabled = false;
            yield return new WaitForSeconds(flickerDelay);

            // ON
            flashlight.enabled = true;
            yield return new WaitForSeconds(flickerDelay);
        }

        // Make absolutely sure the flashlight ends ON.
        flashlight.enabled = true;

        flickering = false;
    }
}

