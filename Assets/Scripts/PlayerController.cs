// COMP30019 - Graphics and Interaction

using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Leo's movement and interaction. Four-directional movement on the walkable
// XZ plane, plus one context-sensitive interact, per the GDD's controls table.
//
// Input is read by polling the Input System's Keyboard/Mouse devices, the same
// approach used in workshop 3, rather than the legacy Input.GetAxis API.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float turnSpeed = 720.0f;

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

    // Set by overlays (e.g. the casino minigames) that take the keyboard for
    // themselves. Esc still works so the pause menu stays reachable.
    public static bool InputSuspended { get; set; }

    private CharacterController controller;
    private Transform view;
    private float verticalVelocity;

    // Reused across frames so the interaction scan doesn't allocate a new
    // array every time Update() runs.
    private readonly Collider[] candidates = new Collider[16];

    private void Start()
    {
        this.controller = GetComponent<CharacterController>();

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
            // Turn to face the direction of travel, so a featureless capsule
            // still reads as having a front. Rotating at a fixed rate rather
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
