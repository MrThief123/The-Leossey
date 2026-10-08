// COMP30019 - Graphics and Interaction

using UnityEngine;

// Episode 1 objective tracking: find 3 spear pieces, then move on to the
// next objective. Talks to the shared HUD purely through HUD.SetObjective,
// so it stays decoupled from how the HUD widgets are wired up - consistent
// with how other episodes are expected to drive the HUD.
//
// It also owns the corner spear slot (GRA-62). The badge is built from here
// rather than placed in the scene so Ep1_Office needs no changes.
public class Episode1HUD : MonoBehaviour
{
    [Header("Spear Pieces")]
    [SerializeField] private string objective = "Find spear pieces";
    [SerializeField] private int totalSpearPieces = 4;
    [SerializeField] private string nextObjective = "Spear assembled - throw it at the camera [Space]";

    [Header("Sounds")]
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip pickupClip;

    private static Episode1HUD current;

    private int spearPiecesFound = 0;

    // Set when the spear is thrown. Separate from the piece count so the
    // count still reads 3/3 -- Leo assembled it, he just no longer has it.
    private bool spearThrown = false;

    private SpearBadge badge;

    // True once the last piece is picked up and the spear is assembled, and
    // false again once it has been thrown. Guards the throw in OfficeCyclops.
    public static bool HasSpear =>
        current != null && !current.spearThrown && current.spearPiecesFound >= current.totalSpearPieces;

    private void Awake()
    {
        current = this;
    }

    private void Start()
    {
        // Start, not Awake: guarantees HUD.Awake() has already run and set
        // HUD.current, since Unity runs every Awake before any Start. The
        // badge reads HUD.Accent when it builds, so it has to be after that.
        this.badge = SpearBadge.Build();

        WriteObjective();
    }

    private void OnDestroy()
    {
        if (current == this)
            current = null;

        // The badge lives on its own canvas outside this object's hierarchy,
        // so it will not be torn down with us unless we say so.
        if (this.badge != null)
            Destroy(this.badge.gameObject);
    }

    // Allows the spear pieces to update the objective without needing
    // a direct reference to this component.
    public static void CollectSpearPiece()
    {
        if (current != null)
            current.AddSpearPiece();
    }

    // Called by OfficeCyclops the moment the spear leaves Leo's hands.
    public static void ConsumeSpear()
    {
        if (current != null)
            current.DropSpear();
    }

    private void AddSpearPiece()
    {
        if (this.spearPiecesFound >= this.totalSpearPieces)
            return;

        this.spearPiecesFound++;

        if (this.sfx != null && this.pickupClip != null)
            this.sfx.PlayOneShot(this.pickupClip);

        // Only on the piece that completes it -- the badge shows an assembled
        // spear, so there is nothing to show while it is still in parts.
        if (this.spearPiecesFound >= this.totalSpearPieces && this.badge != null)
            this.badge.Show();

        WriteObjective();
    }

    private void DropSpear()
    {
        if (this.spearThrown)
            return;

        this.spearThrown = true;

        if (this.badge != null)
            this.badge.Hide();
    }

    private void WriteObjective()
    {
        var text = this.spearPiecesFound >= this.totalSpearPieces
            ? this.nextObjective
            : $"{this.objective} {this.spearPiecesFound}/{this.totalSpearPieces}";

        HUD.SetObjective(text);
    }
}
