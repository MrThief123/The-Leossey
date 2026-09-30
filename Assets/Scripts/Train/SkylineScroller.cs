// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52

using UnityEngine;

// Moves one piece of the world past the train and wraps it round again.
//
// Same trick as Billboard, but slower and reusable: the skyline runs several
// rows at different speeds, and the difference between them is the parallax
// that makes the city read as being a long way below rather than painted on.
// Billboards run at 14, so everything here is deliberately under that.
public class SkylineScroller : MonoBehaviour
{
    [SerializeField] private float speed = 6.0f;

    // Where the row restarts, and how long it is. Wrapping by adding the span
    // rather than snapping to a fixed z keeps the spacing inside a row intact.
    [SerializeField] private float fromZ = -140.0f;
    [SerializeField] private float span = 280.0f;

    private void Update()
    {
        var position = transform.position;
        position.z -= this.speed * Time.deltaTime;

        if (position.z < this.fromZ) position.z += this.span;

        transform.position = position;
    }
}
