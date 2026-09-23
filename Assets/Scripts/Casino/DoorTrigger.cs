// COMP30019 - Graphics and Interaction
//
// Invisible trigger zone placed in the casino doorway.
// Disabled at scene start; CasinoFogController enables it once all three
// stations are cleared and the door blocker has been hidden.
// The first time the player walks through, CompleteEpisode fires and the
// trigger disables itself to prevent double-firing.

using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        gameObject.SetActive(false);

        var gf = Object.FindFirstObjectByType<GameFlow>();
        if (gf != null) gf.CompleteEpisode();
    }
}
