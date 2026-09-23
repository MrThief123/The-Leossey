// COMP30019 - Graphics and Interaction

using UnityEngine;

// Pen at the door. Enabled by DroneWaves once the last drone is down, and
// ends the game when the player interacts with her.
[RequireComponent(typeof(CapsuleCollider))]
public class Pen : MonoBehaviour, IInteractable
{
    [SerializeField] private string prompt = "Come home";

    private GameFlow flow;

    public string Prompt => this.prompt;

    private void Start()
    {
        // Start, not Awake: this object is disabled until the last drone is down.
        this.flow = FindFirstObjectByType<GameFlow>();
    }

    public void Interact()
    {
        // Ep4 is the last episode, so this ends up back at the main menu.
        if (this.flow != null) this.flow.CompleteEpisode();
    }
}
