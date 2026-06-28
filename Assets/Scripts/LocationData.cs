using UnityEngine;

public static class LocationData
{
    public static string[] SceneNames = new string[]
    {
        "Home",
        "Forest",
        "Swamp",
        "BarrenLand",
        "Castle"
    };

    public static Color[] SkyColors = new Color[]
    {
        new Color(0.6f, 0.4f, 0.3f),
        new Color(0.2f, 0.5f, 0.2f),
        new Color(0.3f, 0.3f, 0.2f),
        new Color(0.7f, 0.5f, 0.2f),
        new Color(0.2f, 0.2f, 0.4f)
    };

    public static Color[] AmbientColors = new Color[]
    {
        new Color(0.4f, 0.3f, 0.2f),
        new Color(0.2f, 0.4f, 0.2f),
        new Color(0.2f, 0.2f, 0.15f),
        new Color(0.5f, 0.35f, 0.15f),
        new Color(0.15f, 0.15f, 0.3f)
    };

    public static Color[] LightColors = new Color[]
    {
        new Color(1f, 0.8f, 0.6f),
        new Color(0.6f, 1f, 0.6f),
        new Color(0.5f, 0.7f, 0.5f),
        new Color(1f, 0.7f, 0.4f),
        new Color(0.5f, 0.5f, 1f)
    };

    public static int TotalLocations => SceneNames.Length;
}
