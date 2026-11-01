// COMP30019 - Graphics and Interaction

using UnityEngine;

// Safety net under the level: if Leo ever ends up below the floor, put him
// back on the last bit of ground he was standing on. The edge walls should
// stop him getting out in the first place (playtesters T1 and T4 walked off
// the transit area and fell forever), this is just in case one is missed.
public class FallReset : MonoBehaviour
{
    [SerializeField] private float killHeight = -5.0f;

    private CharacterController player;
    private Vector3 lastSafePosition;

    private void Update()
    {
        if (this.player == null)
        {
            var found = GameObject.FindGameObjectWithTag("Player");
            if (found == null) return;
            this.player = found.GetComponent<CharacterController>();
            this.lastSafePosition = found.transform.position;
            return;
        }

        var position = this.player.transform.position;

        if (this.player.isGrounded && position.y > this.killHeight + 1.0f)
        {
            this.lastSafePosition = position;
        }

        if (position.y < this.killHeight)
        {
            // CharacterController overrides transform moves while enabled.
            this.player.enabled = false;
            this.player.transform.position = this.lastSafePosition + Vector3.up * 0.5f;
            this.player.enabled = true;
        }
    }
}
