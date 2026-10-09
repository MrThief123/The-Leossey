// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52

using UnityEngine;

// Puts a passenger's arms out when it notices Leo.
//
// Reuses the Push state already in Leo.controller -- the animation of Leo
// forcing a carriage door open, which is arms-forward and reads exactly as
// reaching for someone. Nothing new had to be authored or imported for it.
//
// Driven from ContactHazard.Extension rather than Telegraphing, because
// Telegraphing goes false the moment the reach window opens. Using it would
// drop the passenger back to idle on the exact frame it grabs Leo.
public class PassengerReach : MonoBehaviour
{
    private static readonly int Pushing = Animator.StringToHash("Pushing");

    // Low, so the arms start coming up early in the telegraph rather than
    // snapping out at the last moment. The whole point of a telegraph is that
    // the player sees it coming.
    [SerializeField] private float threshold = 0.15f;

    private ContactHazard hazard;
    private Animator animator;

    private void Start()
    {
        this.hazard = GetComponent<ContactHazard>();
        this.animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (this.hazard == null || this.animator == null) return;

        this.animator.SetBool(Pushing, this.hazard.Extension > this.threshold);
    }
}
