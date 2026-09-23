// COMP30019 - Graphics and Interaction
// GRA-48: report screenshots
//
// Renders the active scene's main camera straight to a PNG under Images/, so
// the shader report's figures are reproducible rather than cropped by hand.
// Run it from play mode: the billboards animate on _Time, and EpisodeCamera
// only positions the rig at runtime.
//
//     Tools > Leossey > Capture Shader Shot

using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ShaderShotCapture
{
    private const int Width = 1600;
    private const int Height = 900;
    private const string Folder = "Images";

    [MenuItem("Tools/Leossey/Capture Shader Shot")]
    public static void Capture()
    {
        var camera = Camera.main;
        if (camera == null)
        {
            Debug.LogError("No camera tagged MainCamera in this scene.");
            return;
        }

        // 24-bit depth buffer: the billboards are depth-tested against the
        // carriage, and a colour-only target would flatten them on top of it.
        var target = new RenderTexture(Width, Height, 24);
        var previousTarget = camera.targetTexture;
        var previousActive = RenderTexture.active;

        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;

        var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        image.Apply();

        camera.targetTexture = previousTarget;
        RenderTexture.active = previousActive;

        var directory = Path.Combine(Directory.GetCurrentDirectory(), Folder);
        Directory.CreateDirectory(directory);

        // Named after the scene and stamped, so repeated captures while tuning
        // don't silently overwrite the one already referenced by the report.
        var name = $"shader-train-{SceneManager.GetActiveScene().name}-{System.DateTime.Now:HHmmss}.png";
        var path = Path.Combine(directory, name);

        File.WriteAllBytes(path, image.EncodeToPNG());

        Object.DestroyImmediate(image);
        target.Release();
        Object.DestroyImmediate(target);

        Debug.Log($"Wrote {Folder}/{name}");
    }
}
