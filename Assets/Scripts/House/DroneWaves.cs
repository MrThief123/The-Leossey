// COMP30019 - Graphics and Interaction

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// Runs Episode 4: waits for Leo to come through the gate from the street, then
// three waves of drones, then the reunion with Pen.
public class DroneWaves : MonoBehaviour
{
    [Header("Waves")]
    [SerializeField] private Drone dronePrefab;

    // Three drones, then five, then ten (GDD README Progression table).
    [SerializeField] private int[] waveSizes = { 3, 5, 10 };

    // Drones spawn on a ring around this object. The arena's side fences are
    // 15 from the centre, and the cover sits just outside the ring, so keep
    // this below ~11 or drones spawn inside a fence or a crate stack.
    [SerializeField] private float spawnRadius = 10.0f;

    [SerializeField] private float waveGap = 2.0f;

    // A ring point this close to Leo is mirrored to the far side of the ring,
    // so a drone never spawns on top of him.
    [SerializeField] private float minSpawnDistance = 5.0f;

    [Header("Arrival")]
    // Waves hold until Leo walks through the gate (the trigger collider on
    // this object), then wait this long so he can read the objective first.
    [SerializeField] private float arrivalDelay = 1.5f;

    // Fills the gap in the back fence once Leo is through, so he can't back
    // out onto the street mid-fight. Inactive until then.
    [SerializeField] private GameObject gateBlocker;

    [Header("Ending")]
    // Disabled until the last drone is down.
    [SerializeField] private GameObject pen;

    [Header("Camera")]
    // Null checked below, so the episode still plays if this is unassigned.
    [SerializeField] private EpisodeCamera rig;

    [SerializeField] private float wideDistance = 15.0f;
    [SerializeField] private float endingDistance = 8.0f;
    [SerializeField] private float cameraEase = 1.5f;

    [Header("Debug")]
    // F4 skips to the largest wave, to measure the frame rate without playing
    // wave one first. Editor and Development builds only, so playtesters on
    // the release WebGL build can't trigger it.
    [SerializeField] private bool debugKeys = true;

    private readonly List<Drone> alive = new List<Drone>();
    private int waveIndex = -1;
    private bool begun;
    private Transform leo;

    private void Start()
    {
        if (this.pen != null) this.pen.SetActive(false);

        // Found by tag, same as Drone, so the scene needs no extra wiring.
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) this.leo = player.transform;

        HUD.SetObjective("Get home");
    }

    private void OnTriggerEnter(Collider other)
    {
        // Leo can step back over the line before the gate shuts; only the
        // first crossing starts the waves.
        if (this.begun || !other.CompareTag("Player")) return;
        this.begun = true;

        if (this.gateBlocker != null) this.gateBlocker.SetActive(true);

        ShowWave(0);
        StartCoroutine(Arrive());
    }

    // Scaled time, so pausing during the delay holds the drones back too.
    private IEnumerator Arrive()
    {
        yield return new WaitForSeconds(this.arrivalDelay);
        NextWave();
    }

    private void ShowWave(int index)
    {
        HUD.SetObjective($"Clear the drones ({index + 1}/{this.waveSizes.Length})");
    }

    private void Update()
    {
        if (!this.debugKeys || !Debug.isDebugBuild) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.f4Key.wasPressedThisFrame)
        {
            SpawnWave(this.waveSizes[this.waveSizes.Length - 1]);
        }
    }

    private void NextWave()
    {
        this.waveIndex++;

        if (this.waveIndex >= this.waveSizes.Length)
        {
            StartCoroutine(Ending());
            return;
        }

        // Widen the framing from the second wave on.
        if (this.waveIndex > 0 && this.rig != null)
        {
            StartCoroutine(EaseCamera(this.wideDistance));
        }

        ShowWave(this.waveIndex);
        SpawnWave(this.waveSizes[this.waveIndex]);
    }

    private void SpawnWave(int count)
    {
        for (var i = 0; i < count; i++)
        {
            // Spread evenly around the ring, then jitter, so the wave reads as
            // a swarm rather than a row.
            var angle = 360.0f / count * i + Random.Range(-15.0f, 15.0f);
            var offset = Quaternion.Euler(0.0f, angle, 0.0f) * Vector3.forward * this.spawnRadius;

            var position = transform.position + offset;

            // Mirrored through the centre, the point lands a full diameter
            // away, so it is always clear of Leo as long as spawnRadius is at
            // least minSpawnDistance.
            if (this.leo != null
                && (position - this.leo.position).sqrMagnitude < this.minSpawnDistance * this.minSpawnDistance)
            {
                position = transform.position - offset;
            }

            // Snap onto the NavMesh so the agent starts on it; the drone lifts
            // itself to its hover height through the agent's base offset.
            if (NavMesh.SamplePosition(position, out var hit, 2.0f, NavMesh.AllAreas))
            {
                position = hit.position;
            }

            var drone = Instantiate(this.dronePrefab, position, Quaternion.identity);
            drone.Punched += OnPunched;
            this.alive.Add(drone);
        }
    }

    private void OnPunched(Drone drone)
    {
        this.alive.Remove(drone);
        if (this.alive.Count > 0) return;

        StartCoroutine(NextWaveAfterGap());
    }

    // A coroutine rather than a timer variable, as in workshop 7.
    private IEnumerator NextWaveAfterGap()
    {
        yield return new WaitForSeconds(this.waveGap);
        NextWave();
    }

    private IEnumerator Ending()
    {
        HUD.SetObjective("Get inside");

        if (this.rig != null)
        {
            yield return EaseCamera(this.endingDistance);
        }

        if (this.pen != null) this.pen.SetActive(true);
    }

    private IEnumerator EaseCamera(float distance)
    {
        var from = this.rig.Distance;

        for (var elapsed = 0.0f; elapsed < this.cameraEase; elapsed += Time.deltaTime)
        {
            this.rig.Distance = Mathf.Lerp(from, distance, elapsed / this.cameraEase);
            yield return null;
        }

        this.rig.Distance = distance;
    }
}
