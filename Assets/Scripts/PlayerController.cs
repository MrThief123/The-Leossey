// COMP30019 - Graphics and Interaction

using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Leo's movement and interaction. Four-directional movement on the walkable
// XZ plane, plus one context-sensitive interact, per the GDD's controls table.
//
// Input is read by polling the Input System's Keyboard/Mouse devices, the same
// approach used in workshop 3, rather than the legacy Input.GetAxis API.
// https://github.com/feit-comp30019/workshop-3
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float turnSpeed = 720.0f;

    [Header("Being held")]
    // How fast a grab drags Leo toward whoever has hold of him. Being pulled
    // is what tells the player a person has them: a character that simply
    // stops dead reads as the controls breaking, which is exactly what the
    // episode must not do.
    [SerializeField] private float pullSpeed = 1.5f;

    // Seconds knocked off the hold per Space press. Deliberately small: a
    // player mashing at ~8 presses a second removes about half a second of
    // hold per second on top of the clock, which makes struggling clearly
    // worth doing without letting it cancel the grab outright.
    [SerializeField] private float struggleRelief = 0.09f;

    // Metres Leo is shoved away from the passenger per press. This is the part
    // the player actually feels: shortening the hold is real but invisible in
    // the moment, and a key that produces no visible answer reads as doing
    // nothing. The shove turns the grab into a tug of war -- they pull, you
    // push back -- which is also what makes it legible without a tutorial.
    [SerializeField] private float strugglePush = 0.11f;

    // However hard the player mashes, a grab lasts at least this long. It is
    // both an anti-glitch floor -- without it the hold can end on the same
    // frame as a press, which reads as a bug -- and the guaranteed price of
    // being caught, so a grab always costs real seconds off the clock.
    [SerializeField] private float minimumHold = 1.2f;

    [Header("Interaction")]
    [SerializeField] private float interactRadius = 2.0f;
    [SerializeField] private LayerMask interactableLayers = ~0;

    // Raised when Esc is pressed. The pause menu subscribes to this; this
    // script deliberately knows nothing about menus, HUDs or scene loading, so
    // the two can be built independently.
    public static event Action Paused;

    // The nearest interactable in range, or null if there isn't one. The HUD
    // reads this every frame to decide whether to show an interact prompt.
    public IInteractable Current { get; private set; }

    // True while a hazard has hold of Leo. Episodes read this to swap the HUD
    // line and to stop re-triggering the grab that is already running.
    public bool Held => Time.time < this.heldUntil;

    private float heldFrom;
    private float heldUntil;
    private Vector3 heldBy;

    // Move Leo somewhere without the CharacterController dragging him back.
    // Assigning transform.position while the controller is enabled leaves its
    // internal capsule where it was, so the next Move() snaps him straight
    // back to where he was standing.
    public void Teleport(Vector3 position)
    {
        this.heldUntil = 0.0f;

        if (this.controller == null)
        {
            transform.position = position;
            return;
        }

        this.controller.enabled = false;
        transform.position = position;
        this.controller.enabled = true;
    }

    // Extends rather than replaces, so two passengers grabbing at once don't
    // shorten the hold by overwriting each other.
    public void Hold(float seconds, Vector3 source)
    {
        if (!this.Held) this.heldFrom = Time.time;

        this.heldUntil = Mathf.Max(this.heldUntil, Time.time + seconds);
        this.heldBy = source;
    }
    // Set by overlays (e.g. the casino minigames) that take the keyboard for
    // themselves. Esc still works so the pause menu stays reachable.
    public static bool InputSuspended { get; set; }

    private CharacterController controller;
    private Animator animator;
    private Transform view;
    private float verticalVelocity;

    // Reused across frames so the interaction scan doesn't allocate a new
    // array every time Update() runs.
    private readonly Collider[] candidates = new Collider[16];

    private void Start()
    {
        this.controller = GetComponent<CharacterController>();
        this.animator = GetComponentInChildren<Animator>();

        // A static outlives scene loads, so a reload mid-overlay would
        // otherwise leave the new Leo frozen.
        InputSuspended = false;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Read before the pause guard below, or Esc could not close the menu.
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Paused?.Invoke();
        }

        // Movement stops on its own at timeScale zero, but key presses do not,
        // so interaction would still fire through an open pause menu.
        if (Time.timeScale <= 0.0f) return;

        if (InputSuspended)
        {
            this.Current = null;
            return;
        }

        if (this.Held)
        {
            Struggle(keyboard);
            return;
        }

        Move(ReadDirection(keyboard));

        this.Current = FindNearestInteractable();

        // E is the conventional interact key, so it is accepted alongside the
        // Space and left-click bindings named in the GDD's controls table.
        //
        // wasPressedThisFrame rather than isPressed: the latter would re-fire
        // the interaction on every frame the key is held down.
        var interacted = keyboard.eKey.wasPressedThisFrame
            || keyboard.spaceKey.wasPressedThisFrame
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        if (interacted && this.Current != null)
        {
            this.Current.Interact();
        }
    }

    // Called by the Cyclops as the spear leaves his hands. He turns to face
    // the lens first, or the swing goes off at whatever he was walking past.
    public void Throw(Vector3 target)
    {
        Face(target);
        if (this.animator != null) this.animator.SetTrigger("Throw");
    }

    // Called by a drone as it is punched. Same turn as the throw, so the fist
    // lands on the drone rather than on the air beside it. The drone breaks
    // straight away, so in Leo.controller the Punch state skips the wind-up
    // (transition offset 0.42) and plays at 2x speed: the fist lands ~0.1 s
    // after the press instead of ~0.57 s, in time with the shatter.
    public void Punch(Vector3 target)
    {
        Face(target);
        if (this.animator != null) this.animator.SetTrigger("Punch");
    }

    // Called by a carriage door while it is being forced: he turns to the
    // panel and keeps his arm out on it for as long as the key is held.
    public void SetPushing(bool pushing, Vector3 door)
    {
        if (pushing) Face(door);
        if (this.animator != null) this.animator.SetBool("Pushing", pushing);
    }

    // Drives Leo through the same CharacterController the input path uses,
    // so a scripted sequence (e.g. boarding the train) gets the existing
    // speed-driven walk animation for free instead of having to fake it.
    public void MoveStep(Vector3 delta)
    {
        this.controller.Move(delta);
    }

    public void Face(Vector3 target)
    {
        var toward = Vector3.ProjectOnPlane(target - transform.position, Vector3.up);
        if (toward.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(toward);
    }

    // Called by GameFlow on every fail. Input stays off until the reload,
    // where Start() clears it again.
    public void Die()
    {
        InputSuspended = true;
        if (this.animator != null) this.animator.SetTrigger("Die");
    }

    // Drives the idle/walk/run blend from how fast Leo actually moved this
    // frame, not from the keys. That way being dragged by a grab still walks
    // him, and a minigame or pause that eats the input drops him to idle.
    private void LateUpdate()
    {
        if (this.animator == null) return;

        var velocity = this.controller.velocity;
        velocity.y = 0.0f;
        this.animator.SetFloat("Speed", velocity.magnitude / this.speed);
    }

    // Held: no steering, no interacting. Leo is dragged toward whoever has
    // him, and mashing Space shortens it.
    private void Struggle(Keyboard keyboard)
    {
        var toward = this.heldBy - transform.position;
        toward.y = 0.0f;

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            // Floored, so mashing loosens the grip but can never end it on the
            // very frame of a press.
            var floor = Mathf.Min(this.heldUntil, this.heldFrom + this.minimumHold);
            this.heldUntil = Mathf.Max(this.heldUntil - this.struggleRelief, floor);

            if (toward.sqrMagnitude > 0.01f)
            {
                this.controller.Move(-toward.normalized * this.strugglePush);
            }
        }

        // Grip strength falls as the hold runs down: full for most of it, then
        // easing to nothing. Two things come out of that. Struggling visibly
        // works, because each press both shortens the hold and weakens the
        // pull. And the release is a taper rather than a cliff -- cutting a
        // 1.5 m/s drag to full player control in one frame is what made it
        // feel like a glitch.
        var elapsed = Mathf.InverseLerp(this.heldFrom, this.heldUntil, Time.time);
        var grip = 1.0f - elapsed * elapsed;

        var drag = toward.sqrMagnitude > 0.01f
            ? toward.normalized * this.pullSpeed * grip
            : Vector3.zero;

        // Gravity stays on, or a grab on a slope leaves him hanging.
        this.controller.Move((drag + Vector3.down * 2.0f) * Time.deltaTime);
    }

    // Reads WASD and the arrow keys as a single direction on the XZ plane.
    private Vector3 ReadDirection(Keyboard keyboard)
    {
        var x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1.0f : 0.0f)
              - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1.0f : 0.0f);

        var z = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1.0f : 0.0f)
              - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1.0f : 0.0f);

        // Normalised so that moving diagonally isn't sqrt(2) times faster than
        // moving along a single axis.
        return new Vector3(x, 0.0f, z).normalized;
    }

    private void Move(Vector3 direction)
    {
        // Re-express the input in the camera's frame of reference: flatten the
        // camera's own forward and right onto the XZ plane, then build the
        // move vector out of those. Without this step, pressing "up" moves
        // along world +Z, which only lines up with what the player sees if the
        // camera happens to sit at zero yaw. Doing it this way means the
        // camera angle can be retuned later without breaking the controls.
        if (this.view == null && Camera.main != null)
        {
            this.view = Camera.main.transform;
        }

        if (this.view != null)
        {
            var forward = Vector3.ProjectOnPlane(this.view.forward, Vector3.up).normalized;
            var right = Vector3.ProjectOnPlane(this.view.right, Vector3.up).normalized;
            direction = forward * direction.z + right * direction.x;
        }

        // Leo never jumps, but he still needs weight: without gravity the
        // controller floats off ramps and never reports itself as grounded.
        // The small negative value when grounded keeps him pinned to the floor
        // instead of stepping off the ground for a frame at a time.
        if (this.controller.isGrounded)
        {
            this.verticalVelocity = -2.0f;
        }
        else
        {
            this.verticalVelocity += Physics.gravity.y * Time.deltaTime;
        }

        var velocity = this.speed * direction + this.verticalVelocity * Vector3.up;

        // CharacterController.Move rather than assigning transform.position
        // directly (as in workshop 3): it resolves collisions and slides along
        // walls, which the corridors and cubicle rows in every episode rely
        // on. Scaled by deltaTime so the speed is the same at 30 and 144 FPS.
        this.controller.Move(velocity * Time.deltaTime);

        if (direction.sqrMagnitude > 0.0f)
        {
            // Turn to face the direction of travel. Rotating at a fixed rate rather
            // than snapping avoids a visible pop when the player reverses.
            var target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, target, this.turnSpeed * Time.deltaTime);
        }
    }

    private IInteractable FindNearestInteractable()
    {
        // Scanned every frame rather than only on the interact press, because
        // the HUD needs to know what is in range in order to show a prompt
        // before the player commits to pressing anything.
        //
        // An overlap scan is used in preference to trigger colliders because
        // there is no enter/exit bookkeeping to keep in sync -- a list of
        // "things I am currently touching" goes stale whenever an episode
        // resets Leo to the start, which happens constantly in this game.
        var count = Physics.OverlapSphereNonAlloc(
            transform.position, this.interactRadius, this.candidates, this.interactableLayers);

        IInteractable nearest = null;
        var nearestDistance = float.MaxValue;

        for (var i = 0; i < count; i++)
        {
            var interactable = this.candidates[i].GetComponent<IInteractable>();
            if (interactable == null) continue;

            // Squared distance: comparing squares gives the same ordering as
            // comparing distances, without the square roots.
            var distance = (this.candidates[i].transform.position - transform.position).sqrMagnitude;
            if (distance >= nearestDistance) continue;

            nearest = interactable;
            nearestDistance = distance;
        }

        return nearest;
    }

    // Draws the interact range in the editor so episode owners can see how
    // close Leo has to be, and tune it, without reading this file.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, this.interactRadius);
    }
}
