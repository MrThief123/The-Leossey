// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-45
//
// Editor-only tool: generates Test_BillboardShader.unity, a bench for
// COMP30019/HolographicBillboard away from the episode scene. Six panels sit
// side by side, each on its own material, so one screenshot shows what every
// parameter group actually does -- which is what the shader report needs.
//
//     Tools > Leossey > Build Billboard Shader Test Scene
//
// Nothing here ships in the WebGL build: Unity strips Assets/Editor.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BillboardTestSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Test_BillboardShader.unity";
    private const string MaterialFolder = "Assets/Materials/BillboardTest";
    private const string ShaderName = "COMP30019/HolographicBillboard";

    // Each entry is one panel: a name, and the parameters that differ from the
    // shader's defaults. Deliberately exaggerated -- a slider that moves the
    // look by two percent proves nothing in a screenshot.
    private static readonly (string Name, (string Key, float Value)[] Overrides)[] Variants =
    {
        ("01_Default", new (string, float)[] { }),

        ("02_ScanlinesDense", new[]
        {
            ("_ScanDensity", 320.0f), ("_ScanStrength", 0.9f), ("_ScanSharpness", 3.0f)
        }),

        ("03_ScanlinesSparse", new[]
        {
            ("_ScanDensity", 18.0f), ("_ScanStrength", 0.85f), ("_ScanSharpness", 0.8f)
        }),

        ("04_ContentDense", new[]
        {
            ("_ContentRows", 30.0f), ("_ContentDensity", 0.95f),
            ("_ContentScroll", 1.8f), ("_ContentStrength", 1.0f)
        }),

        ("05_RimHeavy", new[]
        {
            ("_FresnelPower", 0.8f), ("_FresnelStrength", 2.6f),
            ("_BorderWidth", 0.12f), ("_BorderStrength", 2.6f)
        }),

        ("06_GlitchHeavy", new[]
        {
            ("_GlitchRate", 12.0f), ("_GlitchTear", 0.42f),
            ("_GlitchPush", 0.30f), ("_FlickerAmount", 0.55f), ("_FlickerSpeed", 40.0f)
        }),
    };

    [MenuItem("Tools/Leossey/Build Billboard Shader Test Scene")]
    public static void Build()
    {
        var shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            Debug.LogError($"Shader '{ShaderName}' not found -- check it compiled.");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        BuildCamera();
        BuildLight();
        BuildPanels(shader);

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log($"Built {ScenePath} with {Variants.Length} panels.");
    }

    private static void BuildCamera()
    {
        var holder = new GameObject("Main Camera");
        holder.tag = "MainCamera";

        // Square-on to the row so the panels are directly comparable, and far
        // enough back to frame all six.
        holder.transform.SetPositionAndRotation(new Vector3(0.0f, 0.0f, -13.0f), Quaternion.identity);

        var camera = holder.AddComponent<Camera>();

        // Solid dark rather than the skybox: these panels are additive light,
        // and a bright background hides exactly what the test is measuring.
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.035f, 0.047f, 0.063f, 1.0f);
    }

    private static void BuildLight()
    {
        // The shader is unlit -- it never reads _WorldSpaceLightPos0 -- so this
        // is only here so the scene isn't odd to open. It changes nothing about
        // what the panels render.
        var holder = new GameObject("Directional Light");
        holder.transform.rotation = Quaternion.Euler(50.0f, -25.0f, 0.0f);

        var light = holder.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 0.4f;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.05f, 0.07f, 0.09f, 1.0f);
    }

    private static void BuildPanels(Shader shader)
    {
        EnsureFolder();

        var row = new GameObject("Panels");
        var spacing = 3.6f;
        var startX = -(Variants.Length - 1) * spacing * 0.5f;

        for (var i = 0; i < Variants.Length; i++)
        {
            var (name, overrides) = Variants[i];

            var material = new Material(shader) { name = name };
            foreach (var (key, value) in overrides)
            {
                material.SetFloat(key, value);
            }

            AssetDatabase.CreateAsset(material, $"{MaterialFolder}/{name}.mat");

            var panel = GameObject.CreatePrimitive(PrimitiveType.Quad);
            panel.name = name;
            panel.transform.SetParent(row.transform, false);
            panel.transform.position = new Vector3(startX + i * spacing, 0.0f, 0.0f);

            // A slight yaw on every panel: dead-on to the camera the fresnel
            // term is near zero, so a flat row would make _FresnelPower look
            // like it does nothing.
            panel.transform.rotation = Quaternion.Euler(0.0f, 18.0f, 0.0f);
            panel.transform.localScale = new Vector3(3.0f, 5.0f, 1.0f);

            Object.DestroyImmediate(panel.GetComponent<Collider>());
            panel.GetComponent<MeshRenderer>().sharedMaterial = material;

            // No Billboard component here: _Phase stays 0 so the panels are
            // compared under identical conditions. In the episode scene the
            // component randomises it per panel.
        }

        AssetDatabase.SaveAssets();
    }

    private static void EnsureFolder()
    {
        if (AssetDatabase.IsValidFolder(MaterialFolder)) return;
        AssetDatabase.CreateFolder("Assets/Materials", "BillboardTest");
    }
}
