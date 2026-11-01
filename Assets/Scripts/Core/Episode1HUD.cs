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

    [Header("Hint Arrow")]
    // How long Leo can wander without finding a piece before the arrow
    // steps in and points at the nearest one.
    [SerializeField] private float hintDelay = 60.0f;

    // Red, so it reads as a different kind of pointer from the green one
    // OfficeCyclops uses once the spear is actually assembled.
    private static readonly Color HintColor = new Color(0.95f, 0.2f, 0.2f, 1.0f);

    private static Episode1HUD current;

    private Transform player;
    private float idleTimer;

    // Sticky once it fires: the arrow shouldn't wait out another 60s of
    // silence every time a piece is picked up, it should just keep pointing
    // at whatever's left.
    private bool hintActive;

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

        var leo = GameObject.FindGameObjectWithTag("Player");
        if (leo != null) this.player = leo.transform;

        WriteObjective();
    }

    private void Update()
    {
        // Once the spear is assembled, OfficeCyclops owns the arrow (camera,
        // then the train platform) -- this script has nothing left to point at.
        if (this.spearPiecesFound >= this.totalSpearPieces || this.player == null) return;

        if (!this.hintActive)
        {
            this.idleTimer += Time.deltaTime;
            if (this.idleTimer < this.hintDelay) return;
            this.hintActive = true;
        }

        // Re-aimed every frame once active, so picking up the piece it was
        // pointing at swings it straight onto the next nearest one instead
        // of freezing on the one that's gone.
        FollowArrow.PointTo(NearestPiece(), HintColor);
    }

    // Closest still-uncollected piece to Leo right now, not the next one in
    // some fixed order -- whichever he's nearest to is the one worth walking
    // to first.
    private Transform NearestPiece()
    {
        Transform best = null;
        var bestDistance = float.MaxValue;

        foreach (var piece in SpearPiece.Active)
        {
            if (piece == null) continue;

            var distance = (piece.transform.position - this.player.position).sqrMagnitude;
            if (distance >= bestDistance) continue;

            best = piece.transform;
            bestDistance = distance;
        }

        return best;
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
        this.idleTimer = 0.0f;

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
