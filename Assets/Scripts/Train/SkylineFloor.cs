// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52

using UnityEngine;

// The sprawl far below the viaduct.
//
// One quad with a tiling texture, scrolled by its UVs rather than moved. The
// camera looks down at 40 degrees, so this plane fills a large part of what is
// visible out of the windows -- doing it with real geometry would be hundreds
// of boxes for something the player only ever sees at a glance, and this is a
// single draw call instead.
//
// Slowest layer in the scene on purpose: distance reads as things barely
// moving, so this crawls while the billboards tear past at 14.
public class SkylineFloor : MonoBehaviour
{
    [SerializeField] private float speed = 0.12f;

    private Material instance;
    private Vector2 offset;

    private void Start()
    {
        // .material, not .sharedMaterial: this makes a per-renderer instance at
        // runtime instead of editing the material asset on disk, which would
        // otherwise show up as a permanent change in git every time the scene
        // is played.
        var renderer = GetComponent<Renderer>();
        if (renderer != null) this.instance = renderer.material;
    }

    private void Update()
    {
        if (this.instance == null) return;

        this.offset.y -= this.speed * Time.deltaTime;
        this.instance.mainTextureOffset = this.offset;
    }
}
