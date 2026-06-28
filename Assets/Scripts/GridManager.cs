using UnityEngine;
using System.Collections;

public class GridManager : MonoBehaviour
{
    public const int Size = 10;
    private static GridManager _instance;
    public static GridManager Instance => _instance;

    private GameObject[,] cells = new GameObject[Size, Size];
    private Material[,] cellMaterials = new Material[Size, Size];
    private Color defaultBlue = new Color(0, 0.4f, 1, 0.12f);
    private Color defaultRed = new Color(1, 0.15f, 0.15f, 0.18f);
    private Color glowEmission = new Color(1f, 0.15f, 0.15f);

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }
        _instance = this;
        CacheCells();
        StartCoroutine(RedZoneGlowRoutine());
    }

    void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    private IEnumerator RedZoneGlowRoutine()
    {
        while (true)
        {
            float pulse = 0.3f + Mathf.Sin(Time.time * 2.5f) * 0.25f;
            for (int x = 0; x < Size; x++)
            {
                for (int z = 0; z < Size; z++)
                {
                    if (!IsRedZone(x, z)) continue;
                    var mat = cellMaterials[x, z];
                    if (mat == null) continue;
                    mat.SetColor("_EmissionColor", glowEmission * pulse);
                }
            }
            yield return null;
        }
    }

    private void CacheCells()
    {
        foreach (Transform child in transform)
        {
            var parts = child.name.Split('_');
            if (parts.Length == 3 && parts[0] == "Cell")
            {
                if (int.TryParse(parts[1], out int x) && int.TryParse(parts[2], out int z))
                {
                    if (x >= 0 && x < Size && z >= 0 && z < Size)
                    {
                        cells[x, z] = child.gameObject;
                        var rend = child.GetComponent<Renderer>();
                        if (rend != null)
                            cellMaterials[x, z] = rend.material;
                    }
                }
            }
        }
    }

    public static bool IsRedZone(int x, int z)
    {
        return x <= 1 || x >= Size - 2 || z <= 1 || z >= Size - 2;
    }

    public static Vector3 GetWorldPosition(int x, int z)
    {
        if (Instance != null)
            return Instance.transform.TransformPoint(new Vector3(x, 1.15f, z));
        return new Vector3(x, 1.15f, z);
    }

    public static bool IsValidMove(int x, int z)
    {
        return x >= 0 && x < Size && z >= 0 && z < Size;
    }

    public static void HighlightCell(int x, int z, Color color)
    {
        if (Instance == null) return;
        var cell = Instance.GetCell(x, z);
        if (cell == null) return;
        var rend = cell.GetComponent<Renderer>();
        if (rend != null)
        {
            var mat = rend.material;
            mat.color = color;
            rend.material = mat;
        }
    }

    public static void ResetHighlights()
    {
        if (Instance == null) return;
        foreach (var cell in Instance.cells)
        {
            if (cell == null) continue;
            var rend = cell.GetComponent<Renderer>();
            if (rend != null)
            {
                var mat = rend.material;
                bool isRed = cell.name.StartsWith("Cell_0_") || cell.name.StartsWith("Cell_1_") ||
                             cell.name.Contains("_8_") || cell.name.Contains("_9_") ||
                             cell.name.EndsWith("_0") || cell.name.EndsWith("_1") ||
                             cell.name.EndsWith("_8") || cell.name.EndsWith("_9");
                mat.color = isRed ? Instance.defaultRed : Instance.defaultBlue;
                rend.material = mat;
            }
        }
    }

    private GameObject GetCell(int x, int z)
    {
        if (x < 0 || x >= Size || z < 0 || z >= Size) return null;
        return cells[x, z];
    }
}
