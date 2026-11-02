// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52

using UnityEngine;

// Runs the train episode: a countdown, a goal at the front of the train, and
// the two ways the run can end. Per the GDD, being grabbed by a passenger and
// the clock running out both reset the episode -- the billboards never do.
//
// A grab ends the run rather than costing seconds. That keeps failure binary
// across all four chapters, the way the GDD's Failure section describes it
// (hit / grabbed / fogged / overrun), instead of making the train the one
// episode you cannot actually lose.
public class TrainEpisode : MonoBehaviour
{
    [Header("Rules")]
    [SerializeField] private float timeLimit = 120.0f;

    // Leo walks up +Z, so reaching the front is a single comparison. A trigger
    // volume and a fourth script would be more machinery for the same answer.
    [SerializeField] private float goalZ = 26.0f;

    [SerializeField] private string objective = "Reach the front carriage";

    // Shown on the died screen. Named rather than generic, so a tester works
    // out what caught them without being told.
    [SerializeField] private string failReason = "The train reached the next station without you.";
    [SerializeField] private string grabReason = "A passenger got hold of you.";

    [Header("Grabs")]
    // A beat between the grab landing and the screen taking over. Leo is
    // dragged toward whoever caught him, so the fail names itself -- cutting
    // straight to the died screen tells the player they lost but not what to
    // avoid next time. Short enough that it never feels like lost control.
    [SerializeField] private float caughtBeat = 0.35f;

    // Z of each carriage door. Passing one banks a checkpoint, so a grab in
    // carriage four sends Leo back to the start of carriage four rather than
    // to the front of the train. T2 restarted ten times and then skipped the
    // episode; the walk back was the cost, not the grab itself.
    [SerializeField] private float[] checkpointZ = { -8.0f, 14.0f, 36.0f, 58.0f };

    // Metres past the door to put him, so he does not respawn inside it.
    [SerializeField] private float respawnAhead = 2.5f;

    // Seconds after a respawn during which no passenger can take him. Without
    // it he can land inside someone's radius and be grabbed on the next frame.
    [SerializeField] private float respawnGrace = 1.2f;

    [Header("Audio (clips assigned once GRA-66 lands)")]
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip grabbedClip;
    [SerializeField] private AudioClip completeClip;

    private PlayerController leo;

    private GameFlow flow;
    private Transform player;
    private float remaining;

    // Every ending loads a scene, which takes until the end of the frame, so
    // without this the timer can also expire on the way out and fire a second
    // load over the top of the first.
    private bool over;
    private Vector3 startPoint;
    private float checkpoint = float.NegativeInfinity;
    private float graceUntil;
    private float messageUntil;
    private bool showingMessage;
    private int grabs;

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
            this.startPoint = this.player.position;
        }

        // The clock used to ride along on the objective line in the top-left
        // corner, where T3 never noticed it. It now has its own large label
        // top-centre, so the objective line goes back to being static.
        TrainHud.Build();
        HUD.SetObjective(this.objective);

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
        var seconds = Mathf.Max(0, Mathf.CeilToInt(this.remaining));
        if (seconds != this.shownSeconds)
        {
            this.shownSeconds = seconds;
            TrainHud.SetSeconds(seconds);
        }

        // Put the objective back once a grab message has had its moment.
        if (this.showingMessage && Time.time >= this.messageUntil)
        {
            this.showingMessage = false;
            HUD.SetObjective(this.objective);
        }

        if (this.remaining <= 0.0f)
        {
            Fail(this.failReason);
            return;
        }

        if (this.player == null) return;

        // Bank the furthest door he has walked through.
        foreach (var z in this.checkpointZ)
        {
            if (this.player.position.z >= z && z > this.checkpoint) this.checkpoint = z;
        }

        if (this.player.position.z >= this.goalZ)
        {
            Complete();
        }
    }

    // A passenger has hold of Leo. He loses the walk back to the last door he
    // came through, but not the whole run. The clock keeps running through
    // the beat and the respawn, so repeated grabs still cost the episode --
    // the lost seconds are the punishment, not a reload.
    private void Grabbed(ContactHazard source)
    {
        if (this.over || Time.time < this.graceUntil) return;

        this.grabs++;
        Play(this.grabbedClip);
        TrainHud.Flash();

        if (this.leo != null)
        {
            this.leo.Hold(this.caughtBeat, source.transform.position);
        }

        // Block further grabs across the beat as well, or the passenger that
        // took him queues a second one while he is being held.
        this.graceUntil = Time.time + this.caughtBeat + this.respawnGrace;
        Invoke(nameof(Respawn), this.caughtBeat);
    }

    private void Respawn()
    {
        if (this.over || this.leo == null) return;

        var point = float.IsNegativeInfinity(this.checkpoint)
            ? this.startPoint
            : new Vector3(0.0f, this.startPoint.y, this.checkpoint + this.respawnAhead);

        this.leo.Teleport(point);

        // Say why he moved. Without this the screen just jumps backwards and
        // the player has to infer what happened -- the evaluation's G2 is
        // whether a failure explains itself.
        HUD.SetObjective(this.grabReason);
        this.messageUntil = Time.time + this.respawnGrace;
        this.showingMessage = true;
    }

    private void Play(AudioClip clip)
    {
        if (this.sfx != null && clip != null) this.sfx.PlayOneShot(clip);
    }

    private void Fail(string reason)
    {
        if (this.over) return;
        this.over = true;

        TrainHud.ClearClock();

        // Same failure shape as every other episode: reset to the start of
        // this chapter, no game-over screen, no branch (GDD, Failure).
        if (this.flow != null) this.flow.RestartEpisode(reason);
    }

    private void Complete()
    {
        if (this.over) return;
        this.over = true;

        HUD.SetObjective("");
        TrainHud.ClearClock();
        Play(this.completeClip);
        if (this.flow != null) this.flow.CompleteEpisode();
    }
}
