using System.Collections.Generic;
using UnityEngine;

public static class KeyBindings
{
    private static readonly Dictionary<string, KeyCode> defaults = new Dictionary<string, KeyCode>
    {
        { "MoveForward",  KeyCode.W },
        { "MoveBack",     KeyCode.S },
        { "MoveLeft",     KeyCode.A },
        { "MoveRight",    KeyCode.D },
        { "Attack",       KeyCode.Space },
        { "Interact",     KeyCode.E },
        { "Pause",        KeyCode.Escape },
        { "Spell1",       KeyCode.Alpha1 },
        { "Spell2",       KeyCode.Alpha2 },
        { "Spell3",       KeyCode.Alpha3 },
        { "Spell4",       KeyCode.Alpha4 },
        { "Spell5",       KeyCode.Alpha5 },
    };

    private static Dictionary<string, KeyCode> bindings = null;

    private static void Init()
    {
        if (bindings != null) return;
        bindings = new Dictionary<string, KeyCode>();
        foreach (var kvp in defaults)
        {
            string saved = PlayerPrefs.GetString("KB_" + kvp.Key, "");
            if (!string.IsNullOrEmpty(saved) && System.Enum.TryParse(saved, out KeyCode parsed))
                bindings[kvp.Key] = parsed;
            else
                bindings[kvp.Key] = kvp.Value;
        }
    }

    public static KeyCode GetKey(string action)
    {
        Init();
        if (bindings.TryGetValue(action, out KeyCode key))
            return key;
        Debug.LogWarning("[KeyBindings] Unknown action: " + action);
        return KeyCode.None;
    }

    public static void SetKey(string action, KeyCode key)
    {
        Init();
        bindings[action] = key;
        PlayerPrefs.SetString("KB_" + action, key.ToString());
        PlayerPrefs.Save();
    }

    public static void ResetToDefaults()
    {
        bindings = null;
        foreach (var kvp in defaults)
            PlayerPrefs.DeleteKey("KB_" + kvp.Key);
        PlayerPrefs.Save();
        Init();
    }

    public static string[] GetAllActionNames()
    {
        Init();
        string[] names = new string[bindings.Keys.Count];
        bindings.Keys.CopyTo(names, 0);
        return names;
    }

    public static KeyCode GetDefaultKey(string action)
    {
        if (defaults.TryGetValue(action, out KeyCode key))
            return key;
        return KeyCode.None;
    }

    public static string GetDisplayName(string action)
    {
        switch (action)
        {
            case "MoveForward":  return "Вперёд";
            case "MoveBack":     return "Назад";
            case "MoveLeft":     return "Влево";
            case "MoveRight":    return "Вправо";
            case "Attack":       return "Атака";
            case "Interact":     return "Взаимодействие";
            case "Pause":        return "Пауза";
            case "Spell1":       return "Заклинание 1";
            case "Spell2":       return "Заклинание 2";
            case "Spell3":       return "Заклинание 3";
            case "Spell4":       return "Заклинание 4";
            case "Spell5":       return "Заклинание 5";
            default:             return action;
        }
    }

    public static KeyCode? ListenForKey()
    {
        if (!Input.anyKeyDown) return null;
        foreach (KeyCode code in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(code))
                return code;
        }
        return null;
    }
}
