// COMP30019 - Graphics and Interaction

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

// Runs Episode 4: Leo walks up the street and through the gate, then three
// waves of drones, then the reunion with Pen.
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

    // Rest between waves, while the objective says what's coming next.
    [SerializeField] private float waveGap = 6.0f;

    // Seconds between each drone in a wave, one entry per wave. The last wave
    // is quicker so it still arrives as a swarm.
    [SerializeField] private float[] spawnGaps = { 2.0f, 2.0f, 1.0f };

    // Drones never spawn closer than this to Leo.
    [SerializeField] private float minSpawnDistance = 5.0f;

    [Header("Gate")]
    // How long after Leo walks through the gate before the first wave.
    [SerializeField] private float arrivalDelay = 3.0f;

    // Where Leo starts again if a drone catches him: just inside the gate.
    // Before this, a catch sent him back to the far end of the street, a
    // long walk back to the fight every time.
    [SerializeField] private Vector3 retryPoint = new Vector3(0.0f, 0.1f, -16.5f);

    // Static so it survives the scene reload after a catch.
    private static bool reachedGate;

    // Turned on once Leo is through, so he can't go back out to the street.
    [SerializeField] private GameObject gateBlocker;

    [Header("Ending")]
    // Disabled until the last drone is down.
    [SerializeField] private GameObject pen;

    // The door's hinge. Swung open once the last drone is down.
    [SerializeField] private Transform frontDoor;
    [SerializeField] private float doorOpenAngle = 100.0f;

    [Header("Camera")]
    // Null checked below, so the episode still plays if this is unassigned.
    [SerializeField] private EpisodeCamera rig;

    [SerializeField] private float wideDistance = 15.0f;
    [SerializeField] private float endingDistance = 8.0f;
    [SerializeField] private float cameraEase = 1.5f;

    [Header("Punch ring")]
    // A flat ring around Leo's feet showing how far the punch reaches, shown
    // only during the fight. Playtesters couldn't tell (GRA-99). Drawn at
    // 2.1 m, just inside the ~2.3 m punch range at hover height, so a drone
    // inside the ring can always be punched. Was 2.4 m / 2.65 m, but the
    // fight was too easy in the retest.
    [SerializeField] private Transform punchRing;

    [Header("Sounds")]
    // One 2D source on this object plays all the episode's one-off sounds.
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip gateClip;
    [SerializeField] private AudioClip arriveClip;
    [SerializeField] private AudioClip waveClearedClip;
    [SerializeField] private AudioClip doorClip;

    [Header("Music")]
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioClip fightMusic;
    [SerializeField] private AudioClip endingMusic;
    [SerializeField] private float musicVolume = 0.6f;

    private readonly List<Drone> alive = new List<Drone>();
    private int waveIndex = -1;
    private bool started;
    private bool spawning;
    private Transform leo;

    private void Start()
    {
        if (this.pen != null) this.pen.SetActive(false);

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) this.leo = player.transform;

        HUD.SetObjective("Get home");
        if (this.punchRing != null) this.punchRing.gameObject.SetActive(false);

        // A fresh visit to the episode starts at the end of the street.
        if (!GameFlow.Retrying) reachedGate = false;

        // Caught after the gate: skip the walk and start the fight again.
        if (reachedGate && player != null)
        {
            player.GetComponent<PlayerController>().Teleport(this.retryPoint);
            if (this.rig != null) this.rig.SnapToTarget();
            StartFight();
        }
    }

    // LateUpdate, so the ring follows Leo after he has moved this frame.
    private void LateUpdate()
    {
        if (this.punchRing != null && this.leo != null) this.punchRing.position = this.leo.position;
    }

    // The trigger collider on this object sits just inside the gate.
    private void OnTriggerEnter(Collider other)
    {
        // Only start once, even if Leo steps back and forth over the line.
        if (this.started || !other.CompareTag("Player")) return;
        StartFight();
    }

    private void StartFight()
    {
        this.started = true;
        reachedGate = true;

        if (this.gateBlocker != null) this.gateBlocker.SetActive(true);
        PlaySound(this.gateClip);
        if (this.punchRing != null) this.punchRing.gameObject.SetActive(true);
        MusicPlayer.Play(this.fightMusic, this.musicGroup, this.musicVolume);

        ShowIncoming(0);
        StartCoroutine(StartWavesAfterDelay());
    }

    private IEnumerator StartWavesAfterDelay()
    {
        yield return new WaitForSeconds(this.arrivalDelay);
        NextWave();
    }

    private void ShowWave(int index)
    {
        HUD.SetObjective("Wave " + (index + 1) + "/" + this.waveSizes.Length + ": punch the drones [Space]");
    }

    // Shown during the break before a wave. After wave 1, it says the wave
    // is cleared and more are coming, since a playtester (T3) took the quiet
    // break after wave 1 for the end of the game (GRA-100).
    // TODO: swap for a big splash once the shared HUD has one (Shwethan, GRA-62).
    private void ShowIncoming(int index)
    {
        // Kept short so it fits the HUD's objective pill on one line.
        var text = "Wave " + (index + 1) + "/" + this.waveSizes.Length + " incoming";
        if (index > 0) text = "Wave " + index + " cleared! " + text;
        HUD.SetObjective(text);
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
        PlaySound(this.arriveClip);
        StartCoroutine(SpawnWave(this.waveSizes[this.waveIndex], this.spawnGaps[this.waveIndex]));
    }

    // Drones come in one at a time, gap seconds apart, so they attack staggered.
    private IEnumerator SpawnWave(int count, float gap)
    {
        this.spawning = true;

        for (var i = 0; i < count; i++)
        {
            if (i > 0) yield return new WaitForSeconds(gap);

            // Spread evenly around the ring, then jitter, so the wave reads as
            // a swarm rather than a row.
            var angle = 360.0f / count * i + Random.Range(-15.0f, 15.0f);
            var offset = Quaternion.Euler(0.0f, angle, 0.0f) * Vector3.forward * this.spawnRadius;

            var position = transform.position + offset;

            // Too close to Leo, so use the opposite side of the ring instead.
            if (this.leo != null && Vector3.Distance(position, this.leo.position) < this.minSpawnDistance)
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

        this.spawning = false;
    }

    private void OnPunched(Drone drone)
    {
        this.alive.Remove(drone);

        // Not clear yet if drones are still alive or still on their way in.
        if (this.alive.Count > 0 || this.spawning) return;

        PlaySound(this.waveClearedClip);

        // After the last wave, go straight to the ending; no need to wait.
        if (this.waveIndex == this.waveSizes.Length - 1)
        {
            NextWave();
            return;
        }

        ShowIncoming(this.waveIndex + 1);
        StartCoroutine(NextWaveAfterGap());
    }

    // A coroutine rather than a timer variable, as in workshop 7:
    // https://github.com/feit-comp30019/workshop-7
    private IEnumerator NextWaveAfterGap()
    {
        yield return new WaitForSeconds(this.waveGap);
        NextWave();
    }

    private IEnumerator Ending()
    {
        HUD.SetObjective("Get inside");
        if (this.punchRing != null) this.punchRing.gameObject.SetActive(false);

        if (this.frontDoor != null) StartCoroutine(OpenDoor());
        PlaySound(this.doorClip);
        MusicPlayer.Play(this.endingMusic, this.musicGroup, this.musicVolume);

        if (this.rig != null)
        {
            yield return EaseCamera(this.endingDistance);
        }

        if (this.pen != null) this.pen.SetActive(true);
    }

    // Clips can be left empty, so check before playing.
    private void PlaySound(AudioClip clip)
    {
        if (this.sfx != null && clip != null) this.sfx.PlayOneShot(clip);
    }

    // Swings the door into the house over one second, then leaves it open.
    private IEnumerator OpenDoor()
    {
        for (var t = 0.0f; t < 1.0f; t += Time.deltaTime)
        {
            this.frontDoor.localRotation = Quaternion.Euler(0.0f, this.doorOpenAngle * t, 0.0f);
            yield return null;
        }

        this.frontDoor.localRotation = Quaternion.Euler(0.0f, this.doorOpenAngle, 0.0f);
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
