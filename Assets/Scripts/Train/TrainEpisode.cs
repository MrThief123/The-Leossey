// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52

using UnityEngine;

// Runs the train episode: a countdown, a goal at the front of the train, and
// the two ways the run can end. Per the GDD, passengers and the 90-second
// timer are the only things that fail Leo -- the billboards never do.
public class TrainEpisode : MonoBehaviour
{
    [Header("Rules")]
    [SerializeField] private float timeLimit = 90.0f;

    // Leo walks up +Z, so reaching the front is a single comparison. A trigger
    // volume and a fourth script would be more machinery for the same answer.
    [SerializeField] private float goalZ = 26.0f;

    [SerializeField] private string objective = "Reach the front carriage";

    // Shown on the died screen. Named rather than generic, so a tester works
    // out what caught them without being told.
    [SerializeField] private string failReason = "A passenger grabbed you.";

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
        ContactHazard.Caught += Fail;
    }

    private void OnDisable()
    {
        ContactHazard.Caught -= Fail;
    }

    private void Start()
    {
        this.remaining = this.timeLimit;
        this.flow = Object.FindFirstObjectByType<GameFlow>();

        var leo = GameObject.FindGameObjectWithTag("Player");
        if (leo != null) this.player = leo.transform;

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
            Fail();
            return;
        }

        if (this.player != null && this.player.position.z >= this.goalZ)
        {
            Complete();
        }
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
        if (this.flow != null) this.flow.CompleteEpisode();
    }
}
