// COMP30019 - Graphics and Interaction
//
// One of the three match stations Leo can solve in the casino.
// Implements IInteractable so PlayerController finds and prompts it
// automatically — no changes to player code required.
//
// Stations must be played in order (1, 2, 3). Interacting opens that
// station's 2D minigame (see Minigames/); the puzzle is only marked complete
// when the minigame is won. Trying one out of turn never opens the minigame
// and thickens the fog.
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

    private static readonly string[] GameNames =
    {
        "Play the shell game",
        "Sit at the dealer's table",
        "Play EVA's slot machine"
    };

    private bool solved;

    public string Prompt
    {
        get
        {
            if (solved || CasinoMinigameHost.IsOpen) return string.Empty;

            if (fogController != null && !fogController.IsNextStation(stationIndex))
                return $"Locked - finish game {fogController.CompletedCount + 1} first";

            return GameNames[Mathf.Clamp(stationIndex, 0, GameNames.Length - 1)];
        }
    }

    public void Interact()
    {
        if (solved || CasinoMinigameHost.IsOpen) return;

        // Checked before opening, not after: a player should never spend 90
        // seconds on station 3 only to be told it was out of turn.
        if (!fogController.IsNextStation(stationIndex))
        {
            fogController.RejectOutOfOrder();
            fogController.GuideToNextStation(); // pulse a beacon on the correct station
            return;
        }

        CasinoMinigameHost.Open(stationIndex, fogController, OnMinigameSolved);
    }

    private void OnMinigameSolved()
    {
        if (!fogController.CompletePuzzle(stationIndex)) return;

        solved = true;

        // Visual feedback: turn the station bright so it stands out from the
        // unsolved purple ones.
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
            renderer.material.color = new Color(0.95f, 0.95f, 1f);
    }
}
