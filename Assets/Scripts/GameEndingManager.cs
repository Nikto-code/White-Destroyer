using UnityEngine;
using UnityEngine.SceneManagement;

public enum EndingType
{
    None,
    BlackArmor,
    BecomeVessel
}

public class GameEndingManager : MonoBehaviour
{
    private static GameEndingManager _instance;
    public static GameEndingManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("GameEndingManager");
                _instance = go.AddComponent<GameEndingManager>();
            }
            return _instance;
        }
    }

    public EndingType currentEnding = EndingType.None;
    public bool angelDefeated = false;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TriggerEnding(EndingType ending)
    {
        currentEnding = ending;
        Debug.Log($"[Ending] Triggered: {ending}");

        switch (ending)
        {
            case EndingType.BlackArmor:
                ApplyBlackArmor();
                break;
            case EndingType.BecomeVessel:
                BecomeVessel();
                break;
        }
    }

    private void ApplyBlackArmor()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            HealthSystem hs = player.GetComponent<HealthSystem>();
            if (hs != null)
            {
                hs.SetHealthDirect(hs.MaxHealth);
                hs.SetStaminaDirect(hs.MaxStamina);
            }
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.baseSpeed += 2f;
            }
        }
        Debug.Log("[Ending] Player received Black Armor — power + body destruction unlocked!");
    }

    private void BecomeVessel()
    {
        Debug.Log("[Ending] Player became a vessel. The world perishes.");
    }

    public void ResetEnding()
    {
        currentEnding = EndingType.None;
        angelDefeated = false;
    }
}
