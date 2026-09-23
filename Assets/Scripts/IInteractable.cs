// COMP30019 - Graphics and Interaction

// Implemented by anything Leo can interact with: spear pieces in the office,
// puzzle stations in the casino, drones on the doorstep. PlayerController
// finds the nearest one in range and calls Interact() on it, which means
// episode owners never have to touch (or even reference) the controller.
//
// Put the component on the same game object as the collider, so the overlap
// scan in PlayerController can find it.
public interface IInteractable
{
    // Shown by the HUD while this is the nearest interactable in range,
    // e.g. "Pick up spear piece".
    string Prompt { get; }

    // Called once per interact press. Not called while the key is held.
    void Interact();
}
