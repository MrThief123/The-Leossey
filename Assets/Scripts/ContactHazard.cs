// COMP30019 - Graphics and Interaction

using System;
using UnityEngine;

// Something that periodically reaches out and catches the player if they are
// too close. Written for Episode 2's phone-fixated passengers, but nothing in
// here is train-specific: the drone fight in Episode 4 (GRA-54) needs the same
// telegraph-then-strike shape, so it lives beside IInteractable as a shared
// contract rather than in the train folder.
//
// The cycle is idle -> telegraph -> reach. The reach window catches anyone in
// range, and the telegraph exists so a caught player always had a moment to
// move: a hazard that grabs with no warning reads as unfair rather than
// difficult. Standing in range for `linger` seconds also gets you caught.
public class ContactHazard : MonoBehaviour
{
    // Static, so an episode subscribes once instead of wiring up every hazard
    // in the scene. The episode decides what being caught means -- this
    // component deliberately knows nothing about GameFlow, restarting or
    // holding. It passes itself so the handler can react to where the grab
    // came from; Episode 2 drags the player toward it.
    public static event Action<ContactHazard> Caught;

    [Header("Timing")]
    [SerializeField] private float interval = 2.4f;
    [SerializeField] private float telegraph = 0.55f;
    [SerializeField] private float reach = 0.7f;

    // Short enough that walking straight past gets caught.
    [SerializeField] private float linger = 0.3f;

    // Offset into the cycle. Set per hazard by whoever places them, or the
    // whole crowd lunges on the same frame and the level becomes a rhythm
    // game with one beat.
    [SerializeField] private float phase;

    [Header("Range")]
    [SerializeField] private float radius = 1.0f;
    [SerializeField] private float lean = 55.0f;

    // How far round the passenger turns to face the player as the grab
    // builds, 0 to 1. T4 asked for this in the think-aloud: a grab from
    // someone facing down the carriage reads as an accident, while the same
    // grab from someone who has turned to look at Leo reads as avoidable.
    // Added after Ep2_Train was last saved, so the 25 passengers already in
    // the scene pick up this default instead of a serialized zero.
    [SerializeField] [Range(0.0f, 1.0f)] private float turn = 0.6f;

    private Transform target;
    private Quaternion rest;

    // True across the telegraph, before the reach lands. Additive and read-only
    // from outside: Ep2 hangs a phone notification on the rising edge so a
    // passenger is audible just before it lunges. Nothing else in the game
    // reads it, and nothing here depends on anyone doing so.
    public bool Telegraphing { get; private set; }

    // 0 while idle, ramping to 1 across the telegraph, held at 1 through the
    // reach. The same value that drives the lean, exposed so Ep2's passengers
    // can drive an arms-out animation from it: Telegraphing alone drops back
    // to false the instant the reach starts, which would snap them to idle at
    // the exact moment they are grabbing someone.
    public float Extension { get; private set; }

    // One catch per reach window, otherwise a player standing still is caught
    // on every frame of it and the episode restarts several times over.
    private bool spent;

    private float lingered;

    private void Start()
    {
        this.rest = transform.rotation;

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) this.target = player.transform;
    }

    private void Update()
    {
        // Paused: hold the pose rather than carrying on reaching behind the
        // pause menu.
        if (this.target == null || Time.timeScale <= 0.0f) return;

        var cycle = Mathf.Repeat(Time.time + this.phase, this.interval);
        var reachStart = this.interval - this.reach;
        var telegraphStart = reachStart - this.telegraph;

        // Flat distance: Leo and the passengers share a floor, and counting
        // the height difference would make a grab miss for no visible reason.
        var offset = this.target.position - transform.position;
        offset.y = 0.0f;

        var inside = offset.sqrMagnitude <= this.radius * this.radius;
        this.lingered = inside ? this.lingered + Time.deltaTime : 0.0f;

        // 0 while idle, ramping to 1 across the telegraph, held at 1 through
        // the reach. Drives the pose.
        var extension = cycle < telegraphStart
            ? 0.0f
            : cycle < reachStart
                ? Mathf.InverseLerp(telegraphStart, reachStart, cycle)
                : 1.0f;

        this.Extension = Mathf.Clamp01(Mathf.Max(extension, this.lingered / this.linger));
        Pose(this.Extension);

        var reaching = cycle >= reachStart;
        this.Telegraphing = !reaching && cycle >= telegraphStart;

        if (!reaching) this.spent = false;

        if (!inside || this.spent) return;
        if (!reaching && this.lingered < this.linger) return;

        this.spent = true;
        this.lingered = 0.0f;
        Caught?.Invoke(this);
    }

    // Lean toward the player as the grab builds, so the threat is legible from
    // the fixed camera without an animation or a particle effect.
    private void Pose(float extension)
    {
        if (extension <= 0.0f)
        {
            transform.rotation = this.rest;
            return;
        }

        var toTarget = this.target.position - transform.position;
        toTarget.y = 0.0f;
        if (toTarget.sqrMagnitude < 0.0001f) return;

        // Swing round toward the player first, so the turn and the reach
        // happen together rather than the turn snapping on the first frame.
        var facing = this.turn > 0.0f
            ? Quaternion.Slerp(this.rest,
                Quaternion.LookRotation(toTarget.normalized, Vector3.up),
                this.turn * extension)
            : this.rest;

        // Tip about the axis perpendicular to the player direction, which is
        // what "leaning toward them" means for an upright capsule.
        var axis = Vector3.Cross(Vector3.up, toTarget.normalized);
        transform.rotation = Quaternion.AngleAxis(this.lean * extension, axis) * facing;
    }

    // Draws the grab range so passenger spacing can be tuned in the editor
    // without reading this file.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, this.radius);
    }
}
