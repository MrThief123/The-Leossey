// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train)

using UnityEngine;
using UnityEngine.InputSystem;

// The door between two carriages. Held open, not tapped open.
//
// The point is not the door, it is the second and a half Leo has to stand
// still in a doorway to get through it. Passengers keep reaching the whole
// time, and being grabbed resets the progress, so a door beside a crowd costs
// far more than a door in a quiet stretch. That turns the four carriage joins
// into the episode's pacing beats rather than into scenery.
//
// Implements IInteractable only to borrow the HUD's interact prompt -- the
// shared contract is a single press, and the hold is polled here instead of
// widening an interface three other episodes depend on.
public class CarriageDoor : MonoBehaviour, IInteractable
{
    [Header("Opening")]
    [SerializeField] private float holdToOpen = 1.3f;
    [SerializeField] private float reach = 2.2f;

    // How far the panel slides aside, and how long the slide takes.
    [SerializeField] private float slideBy = 1.35f;
    [SerializeField] private float slideTime = 0.35f;

    [Header("Audio (clips assigned once GRA-66 lands)")]
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip openingClip;
    [SerializeField] private AudioClip openedClip;

    private Transform player;
    private PlayerController leo;

    private float progress;
    private bool open;
    private bool pushing;
    private bool wasNear;
    private Vector3 shut;

    public string Prompt => this.open
        ? string.Empty
        : this.progress > 0.02f
            // "keep holding" rather than "forcing the door": the moment the
            // bar starts moving is the moment the player decides whether to
            // let go, so the prompt should be an instruction there, not a
            // status. HUD.cs prefixes every prompt with "[Space] ", and that
            // format is shared by all four episodes, so the wording has to do
            // this work from inside the door's own prompt.
            ? $"keep holding  {Mathf.RoundToInt(this.progress / this.holdToOpen * 100.0f)}%"
            : "hold to force the door";

    // Nothing: the door opens by being held, not by a press. The press still
    // reaches here through PlayerController, and swallowing it is correct.
    public void Interact() { }

    private void Start()
    {
        this.shut = transform.position;

        var found = GameObject.FindGameObjectWithTag("Player");
        if (found == null) return;

        this.player = found.transform;
        this.leo = found.GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (this.open || this.player == null || Time.timeScale <= 0.0f) return;

        var offset = this.player.position - transform.position;
        offset.y = 0.0f;

        var near = offset.sqrMagnitude <= this.reach * this.reach;
        var keyboard = Keyboard.current;

        var clicking = Mouse.current != null && Mouse.current.leftButton.isPressed;

        var holding = near
            && (clicking || (keyboard != null && (keyboard.spaceKey.isPressed || keyboard.eKey.isPressed)))
            // Being dragged away by a passenger is not opening a door. This is
            // also what stops the struggle mash from opening doors for free.
            && (this.leo == null || !this.leo.Held);

        SetPushing(holding);

        if (!holding)
        {
            // Bleeds back rather than snapping to zero, so stepping aside to
            // dodge does not throw away all the progress.
            this.progress = Mathf.Max(0.0f, this.progress - Time.deltaTime * 0.6f);
            ShowHold(near);
            return;
        }

        if (this.progress <= 0.0f) Play(this.openingClip);

        this.progress += Time.deltaTime;

        // The percentage in the interact pill was not enough on its own: T3
        // tapped the door anyway. The bar moves on the first frame of the
        // press, which is what says "keep holding".
        ShowHold(true);
        if (this.progress >= this.holdToOpen) StartCoroutine(Slide());
    }

    // There is one bar and four doors, all running Update every frame. Only
    // the door Leo is standing at may drive it, or the other three overwrite
    // it with zero -- the same trap SetPushing below already guards against.
    // The one frame he steps away still has to send a zero, or the bar freezes
    // on screen at whatever it had reached.
    private void ShowHold(bool near)
    {
        if (near)
        {
            TrainHud.SetHold(this.progress / this.holdToOpen);
        }
        else if (this.wasNear)
        {
            TrainHud.SetHold(0.0f);
        }

        this.wasNear = near;
    }

    private System.Collections.IEnumerator Slide()
    {
        this.open = true;
        SetPushing(false);
        TrainHud.SetHold(0.0f);
        this.wasNear = false;
        Play(this.openedClip);

        var to = this.shut + transform.right * this.slideBy;

        for (var t = 0.0f; t < this.slideTime; t += Time.deltaTime)
        {
            transform.position = Vector3.Lerp(this.shut, to, t / this.slideTime);
            yield return null;
        }

        transform.position = to;
    }

    // Only passed on when it changes. Every door runs this each frame, so
    // sending it unconditionally would have the doors Leo isn't at switching
    // his arm back down under the one he is.
    private void SetPushing(bool value)
    {
        if (value == this.pushing) return;
        this.pushing = value;
        if (this.leo != null) this.leo.SetPushing(value, transform.position);
    }

    private void Play(AudioClip clip)
    {
        if (this.sfx != null && clip != null) this.sfx.PlayOneShot(clip);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, this.reach);
    }
}
