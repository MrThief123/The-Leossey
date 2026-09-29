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
        var seconds = Mathf.Max(0, Mathf.CeilToInt(this.remaining));
        if (seconds != this.shownSeconds)
        {
            this.shownSeconds = seconds;
            HUD.SetObjective($"{this.objective} - {seconds}s");
        }

        if (this.remaining <= 0.0f)
        {
            Fail(this.failReason);
            return;
        }

        if (this.player != null && this.player.position.z >= this.goalZ)
        {
            Complete();
        }
    }

    // A passenger has hold of Leo. The run is over from this moment -- the
    // flag goes up first so the clock cannot also expire during the beat and
    // queue a second restart behind this one.
    private void Grabbed(ContactHazard source)
    {
        if (this.over) return;
        this.over = true;

        Play(this.grabbedClip);
        HUD.SetObjective("");

        if (this.leo != null)
        {
            this.leo.Hold(this.caughtBeat, source.transform.position);
        }

        Invoke(nameof(FailCaught), this.caughtBeat);
    }

    private void FailCaught()
    {
        if (this.flow != null) this.flow.RestartEpisode(this.grabReason);
    }

    private void Play(AudioClip clip)
    {
        if (this.sfx != null && clip != null) this.sfx.PlayOneShot(clip);
    }

    private void Fail(string reason)
    {
        if (this.over) return;
        this.over = true;

        // Same failure shape as every other episode: reset to the start of
        // this chapter, no game-over screen, no branch (GDD, Failure).
        if (this.flow != null) this.flow.RestartEpisode(reason);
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
