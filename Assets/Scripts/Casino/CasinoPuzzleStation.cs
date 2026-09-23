// COMP30019 - Graphics and Interaction
//
// One of the three match stations Leo can solve in the casino.
// Implements IInteractable so PlayerController finds and prompts it
// automatically — no changes to player code required.
//
// Stations must be played in order (1, 2, 3). Playing one out of turn
// doesn't solve it and thickens the fog.
//
// Setup in Ep3_Casino:
//   • Add this component to each station cube/object.
//   • Set stationIndex to 0, 1, or 2 (must be unique per station).
//   • Assign the scene's CasinoFogController.
//   • The GameObject must also have a Collider so PlayerController's
//     overlap scan can detect it.

using UnityEngine;

public class CasinoPuzzleStation : MonoBehaviour, IInteractable
{
    [SerializeField] private CasinoFogController fogController;

    [Tooltip("0, 1, or 2 — must match the station index in CasinoFogController.")]
    [SerializeField] private int stationIndex;

    private bool solved;

    public string Prompt => solved ? string.Empty : $"Play game {stationIndex + 1}";

    public void Interact()
    {
        if (solved) return;
        if (!fogController.CompletePuzzle(stationIndex)) return;

        solved = true;

        // Visual feedback: turn the station bright so it stands out from the
        // unsolved purple ones.
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
            renderer.material.color = new Color(0.95f, 0.95f, 1f);
    }
}
