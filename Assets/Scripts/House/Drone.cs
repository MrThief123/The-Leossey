// COMP30019 - Graphics and Interaction

using System;
using UnityEngine;
using UnityEngine.AI;

// An enemy drone. Chases Leo across the baked NavMesh, so it paths around
// cover, and the agent's avoidance keeps drones from stacking on each other
// (GDD README Physics, "House — movement"). Destroyed when the player
// interacts with it. Touching Leo restarts the episode.
[RequireComponent(typeof(SphereCollider), typeof(NavMeshAgent))]
public class Drone : MonoBehaviour, IInteractable
{
    [Header("Movement")]
    // Keep below Leo's speed (5.0), otherwise he can never get away.
    [SerializeField] private float speed = 2.5f;

    // Chest height on Leo, applied as the agent's base offset above the
    // NavMesh. Much higher and the punch can't reach: the interact scan is
    // centred on his feet, so 2.6 is already unpunchable.
    [SerializeField] private float hoverHeight = 1.1f;

    // Drones spawn this high up and fly down to hoverHeight.
    [SerializeField] private float dropHeight = 8.0f;
    [SerializeField] private float dropSpeed = 10.0f;

    [Header("Contact")]
    // Must be more than the drone's collider radius plus Leo's (0.6 + 0.3 at
    // the prefab's 1.2 scale), or the drone just pushes him around instead
    // of killing him. Was 1.3, which left
    // playtesters (T2, T5) under 0.4 s to punch before being caught (GRA-99).
    [SerializeField] private float killRadius = 1.0f;

    // Extra trigger radius so Leo's interact scan finds the drone from further
    // away. Only drones get this, so the shared interact range in the other
    // episodes stays the same. Keep the punch ring in Ep4_House in sync.
    // Cut from 0.8 after the retest to make the fight a little harder.
    [SerializeField] private float punchReach = 0.55f;

    [Header("Prompt")]
    [SerializeField] private string prompt = "Punch drone";

    // Particle burst left behind when the drone is punched.
    [SerializeField] private GameObject shatterPrefab;

    [Header("Model")]
    // The four rotor blades, spun every frame.
    [SerializeField] private Transform[] rotors;
    [SerializeField] private float rotorSpeed = 1080.0f;

    // Fired when punched, so DroneWaves knows when a wave is clear.
    public event Action<Drone> Punched;

    // Hash the property name once instead of on every call.
    private static readonly int LeoPosId = Shader.PropertyToID("_LeoPos");

    private Transform leo;
    private GameFlow flow;
    private NavMeshAgent agent;

    // The hull renderer (the one with DronePhase) and its property block.
    private MeshRenderer body;
    private MaterialPropertyBlock block;

    public string Prompt => this.prompt;

    private void Start()
    {
        // Pushed into the agent here so the inspector fields above stay the
        // one place these are tuned.
        this.agent = GetComponent<NavMeshAgent>();
        this.agent.speed = this.speed;
        this.agent.baseOffset = this.dropHeight;

        // A trigger, so it widens the punch range without blocking Leo.
        var reach = gameObject.AddComponent<SphereCollider>();
        reach.isTrigger = true;
        reach.radius = this.punchReach;

        // Found by tag, so the prefab needs no inspector wiring.
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            this.leo = player.transform;
        }

        this.flow = FindFirstObjectByType<GameFlow>();

        var phase = GetComponentInChildren<DronePhase>();
        if (phase != null) this.body = phase.GetComponent<MeshRenderer>();
        this.block = new MaterialPropertyBlock();
    }

    private void Update()
    {
        // Spin the blades (degrees per second). Stops on its own when paused.
        foreach (var rotor in this.rotors)
        {
            rotor.Rotate(0.0f, this.rotorSpeed * Time.deltaTime, 0.0f);
        }

        if (this.leo == null) return;

        // Movement stops on its own when paused, but the contact check below
        // would still fire.
        if (Time.timeScale <= 0.0f) return;

        // Re-targeted every frame since Leo keeps moving; the agent handles
        // routing round cover and other drones.
        this.agent.SetDestination(this.leo.position);

        // Leo's transform sits at his feet, so compare against his centre.
        var centre = this.leo.position + Vector3.up;
        SendLeoToShader(centre);

        // Still flying down, so it can't catch Leo yet.
        if (this.agent.baseOffset > this.hoverHeight)
        {
            this.agent.baseOffset = Mathf.Max(this.hoverHeight, this.agent.baseOffset - this.dropSpeed * Time.deltaTime);
            return;
        }

        if ((transform.position - centre).sqrMagnitude > this.killRadius * this.killRadius) return;

        // This is a fail, not a kill, so don't let DroneWaves count it.
        this.Punched = null;
        if (this.flow != null) this.flow.RestartEpisode("A drone caught you.");
    }

    // DroneShader treats Leo like a point light, so the side of the hull facing
    // him glows as the drone closes in 
    private void SendLeoToShader(Vector3 centre)
    {
        if (this.body == null) return;

        // Read first, so DronePhase's _Phase isn't wiped.
        this.body.GetPropertyBlock(this.block);
        this.block.SetVector(LeoPosId, centre);
        this.body.SetPropertyBlock(this.block);
    }

    // Called by PlayerController on the interact press.
    public void Interact()
    {
        this.Punched?.Invoke(this);

        if (this.leo != null) this.leo.GetComponent<PlayerController>().Punch(transform.position);

        if (this.shatterPrefab != null)
        {
            Instantiate(this.shatterPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, this.killRadius);
    }
}
