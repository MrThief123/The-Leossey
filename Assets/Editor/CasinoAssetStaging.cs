// COMP30019 - Graphics and Interaction
//
// COMP30019 -> Stage Casino Asset Packs
// Instances every model under "Assets/Casino Assets" into Ep3_Casino, parked
// far from the gameplay area under a single "CasinoAssets_Staging" root so they
// can be rescaled and placed by hand. Safe to re-run: existing staged packs
// are left untouched and only missing ones are added.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CasinoAssetStaging
{
    private const string ScenePath = "Assets/Scenes/Ep3_Casino.unity";
    private const string RootName  = "CasinoAssets_Staging";
    private const string PackDir   = "Assets/Casino Assets/";

    private static readonly Vector3 RootPosition = new Vector3(2000f, 0f, 0f);
    private const float Spacing = 2000f;

    private static readonly (string name, string path)[] Packs =
    {
        ("gameready_casino_scene", PackDir + "gameready_casino_scene/scene.gltf"),
        ("cyberpunk_assets",       PackDir + "cyberpunk_assets/scene.gltf"),
        ("objetos_cyberpunk",      PackDir + "objetos_cyberpunk/scene.gltf"),
        ("experimental_neon_room", PackDir + "experimental_neon_room/scene.gltf"),
        ("ntgl_just_vegas_pod",    PackDir + "ntgl_just_vegas_pod/scene.gltf"),
        ("japan_casino_sign",      PackDir + "japan_casino_sign/scene.gltf"),
        ("procedural_cityscape",   PackDir + "procedural-cityscape/source/p_100_city_sf.fbx"),
        ("rooftop_prop",           PackDir + "rooftop_1_hd_jfg_roblox_showcase_prop.glb"),
        ("treasure_chest",         PackDir + "treasure_chest_challenge_knowledge.glb"),
    };

    [MenuItem("COMP30019/Stage Casino Asset Packs")]
    public static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        var rootGo = GameObject.Find(RootName);
        if (rootGo == null)
        {
            rootGo = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(rootGo, "Stage Casino Asset Packs");
            rootGo.transform.position = RootPosition;
        }
        var root = rootGo.transform;

        int placed = 0, skipped = 0, failed = 0;
        for (int i = 0; i < Packs.Length; i++)
        {
            var (packName, path) = Packs[i];

            if (root.Find(packName) != null) { skipped++; continue; }

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null)
            {
                Debug.LogWarning(
                    $"CasinoAssetStaging: '{path}' did not load as a model. " +
                    "If it is a .gltf/.glb, make sure glTFast is installed and reimport the asset.");
                failed++;
                continue;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, scene);
            Undo.RegisterCreatedObjectUndo(instance, "Stage Casino Asset Packs");
            instance.name = packName;
            instance.transform.SetParent(root, false);
            instance.transform.localPosition = new Vector3(i * Spacing, 0f, 0f);
            placed++;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = rootGo;

        Debug.Log(
            $"CasinoAssetStaging: placed {placed}, already present {skipped}, failed {failed}. " +
            $"Packs are under '{RootName}' at {RootPosition}.");
    }
}
