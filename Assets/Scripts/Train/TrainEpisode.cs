// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52

using UnityEngine;

// Runs the train episode: a countdown, a goal at the front of the train, and
// the two ways the run can end. Per the GDD, passengers and the 90-second
// timer are the only things that fail Leo -- the billboards never do.
public class TrainEpisode : MonoBehaviour
{
    [Header("Rules")]
    [SerializeField] private float timeLimit = 75.0f;

    // Leo walks up +Z, so reaching the front is a single comparison. A trigger
    // volume and a fourth script would be more machinery for the same answer.
    [SerializeField] private float goalZ = 26.0f;

    [SerializeField] private string objective = "Reach the front carriage";

    // Shown on the died screen. Named rather than generic, so a tester works
    // out what caught them without being told.
    [SerializeField] private string failReason = "The train reached the next station without you.";

    [Header("Grabs")]
    // Long enough to cost real time against the 90s clock, short enough that
    // it reads as a setback rather than a death. Only the timer fails the
    // episode -- the Sirens delay you, they don't kill you.
    [SerializeField] private float holdSeconds = 3.2f;

    // Leo is dragged against the passenger, so on release he is still inside
    // their reach. Without this grace period the next cycle re-grabs him
    // instantly and it reads as a broken loop.
    [SerializeField] private float grabGrace = 0.9f;

    // A const, not a [SerializeField]: this is HUD copy, and GRA-62 requires
    // prompt wording to be identical across all four episodes. A serialized
    // string is per-scene, so it silently keeps whatever was saved and drifts
    // out of step with the others -- which is exactly what happened to the
    // first version of this line.
    private const string GrabbedPrompt = "Grabbed  -  mash [Space] to break free";

    [Header("Audio (clips assigned once GRA-66 lands)")]
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip grabbedClip;
    [SerializeField] private AudioClip escapedClip;
    [SerializeField] private AudioClip completeClip;

    private PlayerController leo;
    private float grabbableFrom;
    private bool wasHeld;

    private GameFlow flow;
    private Transform player;
    private float remaining;

    // Both endings load a scene, which takes until the end of the frame, so
    // without this the timer can also expire on the way out and fire a second
    // load over the top of the first.
    private bool over;

    private int shownSeconds = -1;

    private void OnEnable()
    {
        ContactHazard.Caught += Grabbed;
    }

    private void OnDisable()
    {
        ContactHazard.Caught -= Grabbed;
    }

    private void Start()
    {
        this.remaining = this.timeLimit;
        this.flow = Object.FindFirstObjectByType<GameFlow>();

        var found = GameObject.FindGameObjectWithTag("Player");
        if (found != null)
        {
            this.player = found.transform;
            this.leo = found.GetComponent<PlayerController>();
        }

        if (this.flow == null)
        {
            Debug.LogWarning("No GameFlow in the scene -- the episode cannot end.");
        }
    }

    private void Update()
    {
        if (this.over || Time.timeScale <= 0.0f) return;

        this.remaining -= Time.deltaTime;

        // Only when the displayed number actually changes, rather than
        // rebuilding the string and touching the label every frame.
        var held = this.leo != null && this.leo.Held;

        if (held)
        {
            // Say it plainly while it is happening. The acceptance criterion
            // is that a tester works out why they are stuck without being
            // told, and a held character with no explanation reads as a bug.
            if (!this.wasHeld) HUD.SetObjective(GrabbedPrompt);
            this.wasHeld = true;
        }
        else
        {
            if (this.wasHeld)
            {
                Play(this.escapedClip);

                // Force the clock line to redraw on the next frame rather than
                // waiting for the second to tick over.
                this.shownSeconds = -1;
                this.wasHeld = false;
            }

            var seconds = Mathf.Max(0, Mathf.CeilToInt(this.remaining));
            if (seconds != this.shownSeconds)
            {
                this.shownSeconds = seconds;
                HUD.SetObjective($"{this.objective} - {seconds}s");
            }
        }

        if (this.remaining <= 0.0f)
        {
            Fail();
            return;
        }

        if (this.player != null && this.player.position.z >= this.goalZ)
        {
            Complete();
        }
    }

    // A passenger has hold of Leo: stop him, drag him in, and let the clock
    // keep running. Costing seconds is the whole point -- the Sirens are a
    // delay, and the only thing that actually ends the run is the timer.
    private void Grabbed(ContactHazard source)
    {
        if (this.over || this.leo == null) return;
        if (Time.time < this.grabbableFrom) return;

        this.leo.Hold(this.holdSeconds, source.transform.position);
        this.grabbableFrom = Time.time + this.holdSeconds + this.grabGrace;

        Play(this.grabbedClip);
    }

    private void Play(AudioClip clip)
    {
        if (this.sfx != null && clip != null) this.sfx.PlayOneShot(clip);
    }

    private void Fail()
    {
        if (this.over) return;
        this.over = true;

        // Same failure shape as every other episode: reset to the start of
        // this chapter, no game-over screen, no branch (GDD, Failure).
        if (this.flow != null) this.flow.RestartEpisode(this.failReason);
    }

    private void Complete()
    {
        if (this.over) return;
        this.over = true;

        HUD.SetObjective("");
        Play(this.completeClip);
        if (this.flow != null) this.flow.CompleteEpisode();
    }
}
