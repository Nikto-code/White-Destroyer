using UnityEngine;
using UnityEngine.SceneManagement;

public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance { get; private set; }

    public int currentLocationIndex = 0;
    public int defeatedMinibossesMask = 0;
    public Vector3 lastEntrancePosition;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[Location] Scene loaded: '{scene.name}' (mode: {mode})");

        if (!IsLocationScene(scene.name))
        {
            Debug.Log($"[Location] '{scene.name}' is not a location scene, skipping setup");
            return;
        }

        int idx = GetLocationIndex(scene.name);
        if (idx >= 0)
        {
            currentLocationIndex = idx;
            Debug.Log($"[Location] Current location set to {idx} ({scene.name})");
        }

        SetupLocationScene();
    }

    public bool IsMinibossDefeated(int locationIndex)
    {
        return (defeatedMinibossesMask & (1 << locationIndex)) != 0;
    }

    public void MarkMinibossDefeated(int locationIndex)
    {
        defeatedMinibossesMask |= (1 << locationIndex);
        Debug.Log($"[Location] Miniboss at location {locationIndex} defeated. Mask: {defeatedMinibossesMask}");
    }

    public bool IsLocationScene(string sceneName)
    {
        for (int i = 0; i < LocationData.TotalLocations; i++)
            if (LocationData.SceneNames[i] == sceneName)
                return true;
        return false;
    }

    public int GetLocationIndex(string sceneName)
    {
        for (int i = 0; i < LocationData.TotalLocations; i++)
            if (LocationData.SceneNames[i] == sceneName)
                return i;
        return -1;
    }

    public void GoToLocation(int index)
    {
        if (index < 0 || index >= LocationData.TotalLocations)
        {
            Debug.LogError($"[Location] Invalid index {index}. Total: {LocationData.TotalLocations}");
            return;
        }
        string sceneName = LocationData.SceneNames[index];
        Debug.Log($"[Location] Loading scene '{sceneName}' (index {index})");
        currentLocationIndex = index;
        SceneManager.LoadScene(sceneName);
    }

    public void GoToNextLocation()
    {
        int next = currentLocationIndex + 1;
        if (next < LocationData.TotalLocations)
            GoToLocation(next);
        else
            Debug.Log("[Location] All locations cleared! Final area reached.");
    }

    public void RespawnAtCurrentLocation()
    {
        SceneManager.LoadScene(LocationData.SceneNames[currentLocationIndex]);
    }

    public string GetCurrentSceneName()
    {
        return LocationData.SceneNames[currentLocationIndex];
    }

    private void SetupLocationScene()
    {
        GameData loadData = SaveSystem.LoadGame();
        if (loadData != null)
            LootTracker.LoadFromGameData(loadData);
        else
            LootTracker.CollectedLootIDs.Clear();

        GameObject spawn = GameObject.Find("PlayerSpawn");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.ReassignAnimator();

            if (spawn != null)
            {
                player.transform.position = spawn.transform.position;
                HealthSystem hs = player.GetComponent<HealthSystem>();
                if (hs != null)
                {
                    if (GameEndingManager.Instance != null && GameEndingManager.Instance.currentEnding == EndingType.BlackArmor)
                    {
                        hs.SetHealthDirect(hs.MaxHealth);
                        hs.SetStaminaDirect(hs.MaxStamina);
                    }
                    else
                    {
                        if (loadData != null && loadData.sceneName == SceneManager.GetActiveScene().name)
                        {
                            hs.SetHealthDirect(loadData.playerHP);
                            hs.SetStaminaDirect(loadData.playerStamina);
                        }
                        else
                        {
                            hs.SetHealthDirect(hs.MaxHealth);
                            hs.SetStaminaDirect(hs.MaxStamina);
                        }
                    }
                }
            }
            else
            {
                player.transform.position = Vector3.zero;
            }
        }

        AudioManager am = FindAnyObjectByType<AudioManager>();
        if (am != null)
            am.ChangeMusicForLocation(currentLocationIndex);

        AutoSaveOnLocationEnter();
    }

    public void AutoSaveOnLocationEnter()
    {
        GameData data = new GameData();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            data.playerX = player.transform.position.x;
            data.playerY = player.transform.position.y;
            data.playerZ = player.transform.position.z;
            HealthSystem hs = player.GetComponent<HealthSystem>();
            if (hs != null)
            {
                data.playerHP = hs.Health;
                data.playerStamina = hs.Stamina;
            }
        }
        data.sceneName = SceneManager.GetActiveScene().name;
        data.locationProgress = currentLocationIndex;
        data.defeatedMinibosses = defeatedMinibossesMask;

        if (AffinitySystem.Instance != null)
        {
            data.affinityStrength = AffinitySystem.Instance.StrengthPoints;
            data.affinityMagic = AffinitySystem.Instance.MagicPoints;
            data.affinityAgility = AffinitySystem.Instance.AgilityPoints;
            data.affinityTactics = AffinitySystem.Instance.TacticsPoints;
        }
        if (GameEndingManager.Instance != null)
        {
            data.endingType = GameEndingManager.Instance.currentEnding.ToString();
            data.angelDefeated = GameEndingManager.Instance.angelDefeated;
        }

        LootTracker.SaveToGameData(data);
        SaveSystem.SaveGame(data);
        Debug.Log($"[Location] Auto-saved at {data.sceneName}");
    }
}
