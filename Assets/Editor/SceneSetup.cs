using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SceneSetup
{
    [MenuItem("Tools/BattleGrid/Setup BattleScene")]
    public static void CreateBattleScene()
    {
        // 1. Create a new empty scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "BattleScene";
        // 2. Generate the grid (uses BattleGridGenerator script)
        BattleGridGenerator.Create7x7Grid();

        // 3. Add Directional Light
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(0.6f, 0.4f, 0.8f); // dark violet tint
        light.intensity = 0.7f;
        lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);

        // 4. Create Player prefab and instantiate
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = GridManager.GetWorldPosition(0, 0) + Vector3.up * 0.5f;
        player.AddComponent<PlayerController>();
        // Save as prefab
        var prefabPath = "Assets/_Prefabs/Player.prefab";
        PrefabUtility.SaveAsPrefabAsset(player, prefabPath);
        GameObject.DestroyImmediate(player);
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        var playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        playerInstance.transform.position = GridManager.GetWorldPosition(0, 0) + Vector3.up * 0.5f;

        // 5. UI placeholders (simple sliders)
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        // HP Slider
        var hpSlider = CreateSlider("HP Slider", new Vector2(160, -30));
        // Stamina Slider
        var staminaSlider = CreateSlider("Stamina Slider", new Vector2(160, -70));
        hpSlider.transform.SetParent(canvasGO.transform, false);
        staminaSlider.transform.SetParent(canvasGO.transform, false);

        // 6. Save the scene
        EditorSceneManager.SaveScene(scene, "Assets/_Scenes/BattleScene.unity");
    }

    private static GameObject CreateSlider(string name, Vector2 anchoredPos)
    {
        var go = new GameObject(name);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(300, 20);
        rect.anchoredPosition = anchoredPos;
        var slider = go.AddComponent<UnityEngine.UI.Slider>();
        // Background
        var bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        var bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0);
        bgRect.anchorMax = new Vector2(1, 1);
        bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;
        var bgImg = bg.AddComponent<UnityEngine.UI.Image>();
        bgImg.color = Color.gray;
        slider.targetGraphic = bgImg;
        // Fill
        var fill = new GameObject("Fill");
        fill.transform.SetParent(go.transform, false);
        var fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
        var fillImg = fill.AddComponent<UnityEngine.UI.Image>();
        fillImg.color = Color.green;
        slider.fillRect = fillRect;
        return go;
    }
}
