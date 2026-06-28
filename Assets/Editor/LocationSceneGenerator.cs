using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public static class LocationSceneGenerator
{
    [MenuItem("Tools/Locations/Create All Location Scenes")]
    public static void CreateAllLocations()
    {
        for (int i = 0; i < LocationData.TotalLocations; i++)
            CreateLocationScene(i);

        AddScenesToBuildSettings();
        Debug.Log("[LocationGen] All location scenes created and added to Build Settings.");
    }

    private static void CreateLocationScene(int index)
    {
        string sceneName = LocationData.SceneNames[index];
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = sceneName;

        Color sky = LocationData.SkyColors[index];
        Color ambient = LocationData.AmbientColors[index];
        Color lightCol = LocationData.LightColors[index];

        RenderSettings.ambientLight = ambient;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;

        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = lightCol;
        light.intensity = 0.8f;
        lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = sky;
        }

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(30, 1, 30);
        Renderer groundRend = ground.GetComponent<Renderer>();
        Material groundMat = new Material(Shader.Find("Standard"));
        groundMat.color = new Color(sky.r * 0.3f, sky.g * 0.3f, sky.b * 0.3f);
        groundRend.material = groundMat;

        GameObject spawn = new GameObject("PlayerSpawn");
        spawn.transform.position = new Vector3(0, 1, -20);

        if (index < LocationData.TotalLocations)
        {
            MinibossDef mbDef = MinibossDatabase.GetForLocation(index);

            GameObject boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.name = "Miniboss_" + mbDef.id;
            boss.transform.position = new Vector3(0, 1, 5);
            boss.transform.localScale = new Vector3(1.5f, 2f, 1.5f);

            var controller = boss.AddComponent<MinibossController>();
            controller.bossId = mbDef.id;
            controller.locationIndex = index;
            controller.bossMaxHP = mbDef.maxHP;
            controller.bossAttackDamage = mbDef.attackDamage;

            var bossAI = boss.AddComponent<EnemyAI>();
            bossAI.attackDamage = mbDef.attackDamage;
            bossAI.gridX = 5;
            bossAI.gridZ = 5;

            var bossHS = boss.AddComponent<HealthSystem>();
            bossHS.SetHealthDirect(mbDef.maxHP);

            Renderer bossRend = boss.GetComponent<Renderer>();
            Material bossMat = new Material(Shader.Find("Standard"));
            bossMat.color = mbDef.color;
            bossRend.material = bossMat;

            var labelGO = new GameObject("BossLabel");
            labelGO.transform.position = boss.transform.position + Vector3.up * 2.5f;
            var textMesh = labelGO.AddComponent<TextMesh>();
            textMesh.text = mbDef.name;
            textMesh.fontSize = 80;
            textMesh.color = Color.white;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            labelGO.transform.SetParent(boss.transform);
        }

        if (index < LocationData.TotalLocations - 1)
        {
            GameObject portal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            portal.name = "Portal";
            portal.transform.position = new Vector3(0, 0.5f, 20);
            portal.transform.localScale = new Vector3(3, 0.5f, 3);

            var portalController = portal.AddComponent<PortalController>();
            portalController.requiresLocation = index;
            portalController.targetLocation = index + 1;

            Renderer portalRend = portal.GetComponent<Renderer>();
            Material portalMat = new Material(Shader.Find("Standard"));
            portalMat.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            portalMat.SetFloat("_Mode", 3);
            portalMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            portalMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            portalMat.EnableKeyword("_ALPHABLEND_ON");
            portalRend.material = portalMat;

            var portalLight = portal.AddComponent<Light>();
            portalLight.type = LightType.Point;
            portalLight.color = Color.green;
            portalLight.range = 8;
            portalLight.intensity = 0;
            portalLight.enabled = false;
        }

        CreateLocationManagers(cam != null ? cam.gameObject : null);

        string folderPath = "Assets/_Scenes/Locations";
        if (!AssetDatabase.IsValidFolder(folderPath))
            System.IO.Directory.CreateDirectory(folderPath.Replace("Assets/", "Assets\\"));

        EditorSceneManager.SaveScene(scene, $"{folderPath}/{sceneName}.unity");
        Debug.Log($"[LocationGen] Created scene: {sceneName}");
    }

    private static void CreateLocationManagers(GameObject cameraObj)
    {
        Camera cam = cameraObj != null ? cameraObj.GetComponent<Camera>() : null;
        if (cam == null)
        {
            GameObject camGO = new GameObject("MainCamera");
            camGO.tag = "MainCamera";
            cam = camGO.AddComponent<Camera>();
            camGO.AddComponent<AudioListener>();
        }
        cam.clearFlags = CameraClearFlags.SolidColor;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0, 1, -20);
            player.AddComponent<PlayerController>();

            var camCtrl = cam.gameObject.GetComponent<CameraController>();
            if (camCtrl == null) camCtrl = cam.gameObject.AddComponent<CameraController>();
            camCtrl.target = player.transform;
        }

        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject eventSystemGO = GameObject.Find("EventSystem");
        if (eventSystemGO == null)
        {
            eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        var uiManager = canvasGO.AddComponent<UIManager>();
        var pauseMenu = canvasGO.AddComponent<PauseMenuManager>();

        var cm = new GameObject("CombatManager");
        cm.AddComponent<CombatManager>();

        var lm = new GameObject("LocationManager");
        lm.AddComponent<LocationManager>();
    }

    private static void AddLocationManagerToScene(string scenePath)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        var existing = Object.FindAnyObjectByType<LocationManager>();
        if (existing == null)
        {
            var go = new GameObject("LocationManager");
            go.AddComponent<LocationManager>();
            Debug.Log($"[LocationGen] Added LocationManager to {scenePath}");
        }
        else
        {
            Debug.Log($"[LocationGen] LocationManager already exists in {scenePath}");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("Tools/Locations/Add LocationManager To Existing Scenes")]
    public static void AddLocationManagerToAllExistingScenes()
    {
        for (int i = 0; i < LocationData.TotalLocations; i++)
        {
            string sceneName = LocationData.SceneNames[i];
            string path = $"Assets/_Scenes/Locations/{sceneName}.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
                AddLocationManagerToScene(path);
            else
                Debug.LogWarning($"[LocationGen] Scene not found: {path}");
        }
        Debug.Log("[LocationGen] LocationManager added to all existing location scenes.");
    }

    [MenuItem("Tools/Locations/Add Canvas+UI To Existing Scenes")]
    public static void AddCanvasUIToAllExistingScenes()
    {
        for (int i = 0; i < LocationData.TotalLocations; i++)
        {
            string sceneName = LocationData.SceneNames[i];
            string path = $"Assets/_Scenes/Locations/{sceneName}.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
                AddCanvasUIToScene(path);
            else
                Debug.LogWarning($"[LocationGen] Scene not found: {path}");
        }
        Debug.Log("[LocationGen] Canvas+UI added to all existing location scenes.");
    }

    private static void AddCanvasUIToScene(string scenePath)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        var existingUI = Object.FindAnyObjectByType<UIManager>();
        if (existingUI != null)
        {
            Debug.Log($"[LocationGen] UIManager already exists in {scenePath}");
            EditorSceneManager.CloseScene(scene, true);
            return;
        }

        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        canvasGO.AddComponent<UIManager>();
        canvasGO.AddComponent<PauseMenuManager>();

        GameObject eventSystemGO = GameObject.Find("EventSystem");
        if (eventSystemGO == null)
        {
            eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[LocationGen] Added Canvas+UI to {scenePath}");
    }

    private static void AddScenesToBuildSettings()
    {
        var existingScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        string mainMenuPath = "Assets/Scenes/MainMenu.unity";
        if (!existingScenes.Exists(s => s.path == mainMenuPath))
            existingScenes.Add(new EditorBuildSettingsScene(mainMenuPath, true));

        for (int i = 0; i < LocationData.TotalLocations; i++)
        {
            string path = $"Assets/_Scenes/Locations/{LocationData.SceneNames[i]}.unity";
            if (!existingScenes.Exists(s => s.path == path))
                existingScenes.Add(new EditorBuildSettingsScene(path, true));
        }

        string battleScenePath = "Assets/Scenes/BattleScene.unity";
        if (!existingScenes.Exists(s => s.path == battleScenePath))
            existingScenes.Add(new EditorBuildSettingsScene(battleScenePath, true));

        EditorBuildSettings.scenes = existingScenes.ToArray();
        Debug.Log("[LocationGen] Updated Build Settings with all scenes.");
    }
}
