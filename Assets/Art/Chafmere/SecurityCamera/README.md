# Cyclops CCTV visual

Source: [Low Poly Rigged Security Camera by Chafmere](https://chafmere.itch.io/low-poly-security-camera), CC0. The author's original licence is in `LICENSE.txt`.

Only the static OBJ (57,313 bytes) and albedo PNG (30,381 bytes) were imported from the 2.8 MB download. Their combined source size is 87,694 bytes, about 0.088 MB. Unity imports the texture at a maximum of 256 pixels with compression and mipmaps. No Blender files, FBX, rigs, animation clips, normal/metallic/roughness maps or demonstration videos are included.

`SecurityCameraVisual.prefab` contains the CCTV mesh (908 triangles) and a small red emissive optic. Its origin is aligned to the front lens. The prefab uses explicit Standard materials and has no colliders or gameplay scripts.

In `Assets/Scenes/Ep1_Office.unity`, this prefab is parented under `CameraCyclops/Head`; the original `Lens` sphere is disabled. The existing head transform, sweep, vision light, spear target, detection raycasts and win/exit code are retained. Deactivating `Head` hides the complete CCTV visual. To reuse it with the same controller, parent it to the controller's head at local position/rotation zero and scale one.

Adaptation and placement were configured through Codex / Unity MCP; the downloaded mesh and texture are not AI-generated. All changes are local and uncommitted.
