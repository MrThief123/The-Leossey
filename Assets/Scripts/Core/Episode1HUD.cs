// COMP30019 - Graphics and Interaction

using UnityEngine;

// Episode 1 objective tracking: find 3 spear pieces, then move on to the
// next objective. Talks to the shared HUD purely through HUD.SetObjective,
// so it stays decoupled from how the HUD widgets are wired up - consistent
// with how other episodes are expected to drive the HUD.
public class Episode1HUD : MonoBehaviour
{
    [Header("Spear Pieces")]
    [SerializeField] private string objective = "Find spear pieces";
    [SerializeField] private int totalSpearPieces = 3;
    [SerializeField] private string nextObjective = "Spear assembled - throw it at the camera [Space]";

    private static Episode1HUD current;

    private int spearPiecesFound = 0;

    // True once the last piece is picked up and the spear is assembled.
    public static bool HasSpear =>
        current != null && current.spearPiecesFound >= current.totalSpearPieces;

    private void Awake()
    {
        current = this;
    }

    private void Start()
    {
        // Start, not Awake: guarantees HUD.Awake() has already run and set
        // HUD.current, since Unity runs every Awake before any Start.
        WriteObjective();
    }

    private void OnDestroy()
    {
        if (current == this)
            current = null;
    }

    // Allows the spear pieces to update the objective without needing
    // a direct reference to this component.
    public static void CollectSpearPiece()
    {
        if (current != null)
            current.AddSpearPiece();
    }

    private void AddSpearPiece()
    {
        if (this.spearPiecesFound >= this.totalSpearPieces)
            return;

        this.spearPiecesFound++;

        WriteObjective();
    }

    private void WriteObjective()
    {
        var text = this.spearPiecesFound >= this.totalSpearPieces
            ? this.nextObjective
            : $"{this.objective} {this.spearPiecesFound}/{this.totalSpearPieces}";

        HUD.SetObjective(text);
    }
}
