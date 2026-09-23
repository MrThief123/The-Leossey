// COMP30019 - Graphics and Interaction

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// Runs Episode 4: three waves of drones, then the reunion with Pen.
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
    // wave one first.
    [SerializeField] private bool debugKeys = true;

    private readonly List<Drone> alive = new List<Drone>();
    private int waveIndex = -1;

    private void Start()
    {
        if (this.pen != null) this.pen.SetActive(false);

        HUD.SetObjective("Clear the drones");
        NextWave();
    }

    private void Update()
    {
        if (!this.debugKeys) return;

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
