using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class BattleGridGenerator : MonoBehaviour
{
    [MenuItem("Tools/BattleGrid/Create 7x7 Grid")]
    public static void Create7x7Grid()
    {
        // 1. Cleanup existing grid (if any)
        var existing = GameObject.Find("BattleGrid");
        if (existing != null) Object.DestroyImmediate(existing);

        // 2. Create parent object
        GameObject grid = new GameObject("BattleGrid");
        grid.transform.position = Vector3.zero;
        grid.AddComponent<GridManager>();

        // 3. Generate cells
        for (int x = -3; x <= 3; x++)
        {
            for (int z = -3; z <= 3; z++)
            {
                GameObject cell;
                // Edge cells: red emissive cube
                if (x == -3 || x == 3 || z == -3 || z == 3)
                {
                    cell = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    var mat = new Material(Shader.Find("Standard"));
                    mat.color = new Color(1, 0, 0, 0.5f);
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", Color.red);
                    var rend = cell.GetComponent<Renderer>();
                    rend.sharedMaterial = mat;
                }
                else // interior cells: blue translucent plane
                {
                    cell = GameObject.CreatePrimitive(PrimitiveType.Plane);
                    var mat = new Material(Shader.Find("Standard"));
                    mat.color = new Color(0, 0, 1, 0.5f);
                    var rend = cell.GetComponent<Renderer>();
                    rend.sharedMaterial = mat;
                }
                cell.name = $"Cell_{x}_{z}";
                cell.transform.SetParent(grid.transform);
                cell.transform.position = new Vector3(x, 0, z);
                cell.transform.localScale = Vector3.one;
            }
        }

        // 4. Add camera
        var camGO = new GameObject("BattleCamera");
        camGO.transform.SetParent(grid.transform);
        camGO.transform.position = new Vector3(0, 8, -5);
        camGO.transform.LookAt(grid.transform.position);
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGO.AddComponent<CameraController>();

        // 5. Select the grid in the editor for convenience
        Selection.activeGameObject = grid;
    }

    private static void DestroyAnyExistingGrid()
    {
        var old = GameObject.Find("BattleGrid");
        if (old != null) Object.DestroyImmediate(old);
    }
}
