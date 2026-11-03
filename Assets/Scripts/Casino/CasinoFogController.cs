// COMP30019 - Graphics and Interaction
// Linear ticket: GRA-46 — puzzle completion drives _Clarity on the fog shader.
//
// Owns the CasinoMindFog material and is the single point of contact between
// casino gameplay state and the shader. C# only tells the shader "clarity is
// now X"; the shader decides what that looks like on screen.
//
// The fog thickens over time. Solving the stations in order pushes it back,
// a wrong station thickens it.
//
// Setup in Ep3_Casino (run COMP30019 → Setup Casino Scene):
//   • fogMaterial  — CasinoMindFog material on the full-screen UI Image.
//   • gameFlow     — drag the PauseMenu/GameFlow object in here.
//   • station1/2/3Transform — set automatically by the setup script.
//   • doorBlocker  — the wall blocking the exit; hidden when all done.
//   • evaLight     — EVA's spotlight; pulses as her lure.

using System.Collections;
using UnityEngine;

public class CasinoFogController : MonoBehaviour
{
    [Header("Shader")]
    [SerializeField] private Material fogMaterial;

    [Header("Scene References")]
    [SerializeField] private GameFlow gameFlow;
    [SerializeField] private GameObject doorBlocker;
    [SerializeField] private DoorTrigger doorTrigger;
    [SerializeField] private Light evaLight;

    [Header("Stations")]
    [SerializeField] private Transform station1Transform;
    [SerializeField] private Transform station2Transform;
    [SerializeField] private Transform station3Transform;

    [Header("Tuning")]
    [Tooltip("World-space radius of the fog-clearing circle around each solved station.")]
    [SerializeField] private float clearWorldRadius = 3.5f;

    [Tooltip("How quickly clarity climbs to 1 once every station is solved (units per second).")]
    [SerializeField] private float claritySpeed = 0.4f;

    [Tooltip("Clarity at the start of the episode. 0 = fully fogged.")]
    [SerializeField] private float startClarity = 0.7f;

    [Tooltip("How much clarity is lost per second while stations are unsolved.")]
    [SerializeField] private float thickenRate = 0.015f;

    [Tooltip("Clarity gained for solving the right station.")]
    [SerializeField] private float solveBoost = 0.2f;

    [Tooltip("Clarity lost for trying a station out of order.")]
    [SerializeField] private float wrongPenalty = 0.1f;

    [Header("Minigames")]
    [Tooltip("Extra clarity shown while a minigame is open, so the board stays readable " +
             "through the fog. Eased in and out; the stored clarity is never changed.")]
    [SerializeField] private float minigameClarityBoost = 0.5f;

    [Tooltip("How fast a minigame's clarity pulse decays back to zero (clarity per second).")]
    [SerializeField] private float pulseDecay = 0.6f;

    private Camera mainCamera;

    private float currentClarity;

    // Transient offset a minigame can kick around without touching the
    // persistent clarity. Decays to zero on its own.
    private float clarityPulse;
    private bool minigameActive;
    private float minigameEase;

    private bool[] stationSolved = new bool[3];
    private int completedCount;

    // One small guide light per station — pulsed briefly to direct the player
    // toward the correct next station when they interact out of order.
    private Light[] guideLights;
    private Coroutine guidePulseRoutine;

    private bool episodeComplete;
    private bool failed;

    private static readonly int PropClarity  = Shader.PropertyToID("_Clarity");
    private static readonly int PropStation1 = Shader.PropertyToID("_Station1");
    private static readonly int PropStation2 = Shader.PropertyToID("_Station2");
    private static readonly int PropStation3 = Shader.PropertyToID("_Station3");

    private void Awake()
    {
        mainCamera = Camera.main;

        currentClarity = startClarity;
        if (fogMaterial != null)
            fogMaterial.SetFloat(PropClarity, currentClarity);
    }

    private void Start()
    {
        WriteObjective();
        CreateGuideLights();
    }

    // -------------------------------------------------------------------------
    // Guide lights — one small glowing Point Light created above each station.
    // Completely procedural; no extra scene wiring is required.
    // -------------------------------------------------------------------------

    private void CreateGuideLights()
    {
        Transform[] stations = { station1Transform, station2Transform, station3Transform };
        guideLights = new Light[3];

        for (int i = 0; i < 3; i++)
        {
            if (stations[i] == null) continue;

            var go = new GameObject($"StationGuideLight_{i}");
            go.transform.SetParent(stations[i]);
            go.transform.localPosition = Vector3.up * 1.6f; // float just above station

            var lt = go.AddComponent<Light>();
            lt.type      = LightType.Point;
            lt.color     = new Color(1f, 0.82f, 0.1f);   // warm gold — visible against purple fog
            lt.range     = 4f;
            lt.intensity = 0f;
            lt.shadows   = LightShadows.None;
            lt.enabled   = false;

            guideLights[i] = lt;
        }
    }

    /// <summary>
    /// Briefly pulses the guide light on the next unsolved station so the
    /// player knows where to go after interacting out of order.
    /// </summary>
    public void GuideToNextStation()
    {
        if (guideLights == null || episodeComplete || completedCount >= guideLights.Length) return;

        // Restart the pulse even if one is already running (player may have
        // interacted with a second wrong station while the light was fading).
        if (guidePulseRoutine != null) StopCoroutine(guidePulseRoutine);
        guidePulseRoutine = StartCoroutine(PulseGuideLight(completedCount));
    }

    private IEnumerator PulseGuideLight(int index)
    {
        var lt = guideLights[index];
        if (lt == null) { guidePulseRoutine = null; yield break; }

        lt.enabled = true;

        const float duration   = 5f;   // total beacon time (seconds)
        const float maxIntens  = 3.5f; // peak light intensity
        const float pulseHz    = 2.5f; // pulses per second

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            // Smooth fade-in over first 15 %, fade-out over last 25 %.
            float fadeIn  = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f,   0.15f, t));
            float fadeOut = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f,   0.75f, t));
            float envelope = fadeIn * fadeOut;

            // Sinusoidal pulse within the envelope.
            float pulse = 0.4f + 0.6f * (0.5f + 0.5f * Mathf.Sin(Time.time * pulseHz * Mathf.PI * 2f));

            lt.intensity = maxIntens * envelope * pulse;

            elapsed += Time.deltaTime;
            yield return null;
        }

        lt.intensity = 0f;
        lt.enabled   = false;
        guidePulseRoutine = null;
    }

    private void Update()
    {
        if (fogMaterial == null || failed) return;

        if (episodeComplete)
        {
            currentClarity = Mathf.MoveTowards(currentClarity, 1f, claritySpeed * Time.deltaTime);
        }
        else if (!minigameActive)
        {
            // Paused during a minigame: with no fail state, taking your time
            // must not be punished.
            // Held at 0, or it sinks out of sight and a solve can't lift it back.
            currentClarity = Mathf.Max(0f, currentClarity - thickenRate * Time.deltaTime);

            /* uncomment this to enable the fog to thicken until the player fails
            if (currentClarity <= 0f)
            {
                failed = true;
                if (gameFlow != null) gameFlow.RestartEpisode();
                return;
            }
            */
        }

        clarityPulse = Mathf.MoveTowards(clarityPulse, 0f, pulseDecay * Time.deltaTime);
        minigameEase = Mathf.MoveTowards(minigameEase, minigameActive ? 1f : 0f, 2f * Time.deltaTime);

        float shown = currentClarity + clarityPulse + minigameClarityBoost * minigameEase;
        fogMaterial.SetFloat(PropClarity, Mathf.Clamp01(shown));

        // EVA's lure: her light pulses until the room is cleared.
        if (evaLight != null)
            evaLight.intensity = episodeComplete ? 0f : 3f + 2f * Mathf.Sin(Time.time * 2f);

        // Push perspective-corrected viewport data every frame so clearing
        // circles follow station objects correctly if the camera moves.
        // No holes while a minigame covers the screen.
        UpdateStationVector(PropStation1, station1Transform, stationSolved[0] && !minigameActive);
        UpdateStationVector(PropStation2, station2Transform, stationSolved[1] && !minigameActive);
        UpdateStationVector(PropStation3, station3Transform, stationSolved[2] && !minigameActive);

        // Once all stations are solved and fog has finished clearing, reveal
        // the exit and activate the door trigger so the player drives the
        // scene transition by walking through the doorway.
        if (episodeComplete && currentClarity >= 1f)
        {
            if (doorBlocker != null)
            {
                doorBlocker.SetActive(false);
                doorBlocker = null;
            }

            if (doorTrigger != null)
            {
                doorTrigger.gameObject.SetActive(true);
                doorTrigger = null;
            }
        }
    }

    // Called by CasinoPuzzleStation (index 0–2). Stations must be solved in
    // order; returns false and thickens the fog if this one is out of turn.
    public bool CompletePuzzle(int stationIndex)
    {
        if (stationIndex < 0 || stationIndex >= 3 || episodeComplete) return false;
        if (stationSolved[stationIndex]) return false;

        if (stationIndex != completedCount)
        {
            RejectOutOfOrder();
            return false;
        }

        stationSolved[stationIndex] = true;
        completedCount++;
        currentClarity = Mathf.Min(1f, currentClarity + solveBoost);

        // Cancel any active guide pulse for the station that was just solved.
        if (guideLights != null && stationIndex < guideLights.Length)
        {
            if (guidePulseRoutine != null) { StopCoroutine(guidePulseRoutine); guidePulseRoutine = null; }
            var lt = guideLights[stationIndex];
            if (lt != null) { lt.intensity = 0f; lt.enabled = false; }
        }

        if (completedCount >= 3)
        {
            episodeComplete = true;
            CasinoSfxBank.Play(CasinoSfxBank.Sfx.WinLevel);
        }

        WriteObjective();
        return true;
    }

    public int CompletedCount => completedCount;

    // Stations gate on this before opening a minigame, so nobody spends
    // ninety seconds at station 3 only to be told it was out of turn.
    public bool IsNextStation(int stationIndex)
    {
        return !episodeComplete && stationIndex == completedCount;
    }

    public void RejectOutOfOrder()
    {
        currentClarity = Mathf.Max(0f, currentClarity - wrongPenalty);
    }

    public void SetMinigameActive(bool active)
    {
        minigameActive = active;
    }

    // Kicks the displayed clarity up or down for a moment; it decays back on
    // its own, so the persistent value is never corrupted.
    public void PulseClarity(float delta)
    {
        clarityPulse = Mathf.Clamp(clarityPulse + delta, -0.6f, 0.6f);
    }

    private void WriteObjective()
    {
        HUD.SetObjective(episodeComplete
            ? "The fog lifts - leave through the door"
            : $"Solve the games in order {completedCount}/3");
    }

    private void UpdateStationVector(int propertyID, Transform t, bool solved)
    {
        if (t == null || fogMaterial == null || mainCamera == null) return;

        Vector3 centerVP = mainCamera.WorldToViewportPoint(t.position);

        // Project a point offset by clearWorldRadius along the camera's right
        // axis. The UV distance between the two projected points gives a
        // perspective-correct screen-space radius — the clearing circle
        // maintains its world-space footprint regardless of how far Leo is.
        Vector3 edgeVP = mainCamera.WorldToViewportPoint(
            t.position + mainCamera.transform.right * clearWorldRadius);

        float uvRadius = Vector2.Distance(
            new Vector2(centerVP.x, centerVP.y),
            new Vector2(edgeVP.x, edgeVP.y));

        // xy = screen UV position, z = perspective-corrected radius, w = solved.
        fogMaterial.SetVector(propertyID,
            new Vector4(centerVP.x, centerVP.y, uvRadius, solved ? 1f : 0f));
    }

    private void OnDestroy()
    {
        // Reset the shared material fully so no runtime values bleed into the
        // Editor after Play stops. Clarity and all three station vectors must
        // be cleared — only resetting Clarity left stale solved/position data
        // in the station vectors from previous play runs.
        if (fogMaterial == null) return;
        fogMaterial.SetFloat(PropClarity, 0f);
        fogMaterial.SetVector(PropStation1, Vector4.zero);
        fogMaterial.SetVector(PropStation2, Vector4.zero);
        fogMaterial.SetVector(PropStation3, Vector4.zero);
    }
}
