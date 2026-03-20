using UnityEngine;

/// <summary>
/// ColorHouseGenerator
/// Generates a random color for a house when it appears (OnEnable).
/// The RGB color values are restricted to between 30 and 180 (out of 255) as requested.
/// Uses two publicly assigned materials and applies them to the same house mesh.
/// </summary>
public class ColorHouseGenerator : MonoBehaviour
{
    [Header("Source Materials")]
    [Tooltip("The first base material (e.g., for the walls). A randomized instance will be created from this.")]
    public Material material1;
    [Tooltip("The second base material (e.g., for the roof). A randomized instance will be created from this.")]
    public Material material2;

    [Header("Target Mesh")]
    [Tooltip("The single Renderer (Mesh) of the house. Material 1 will go to Slot 0, Material 2 will go to Slot 1.")]
    public Renderer houseRenderer;

    private void OnEnable()
    {
        GenerateHouseColors();
    }

    public void GenerateHouseColors()
    {
        if (houseRenderer == null || material1 == null || material2 == null) return;

        // We create unique instances of the base materials
        Material mat1Instance = new Material(material1);
        Material mat2Instance = new Material(material2);

        // Assign them random colors
        mat1Instance.color = GetRandomRestrictedColor();
        mat2Instance.color = GetRandomRestrictedColor();

        // Apply them to the same mesh (Slot 0 and Slot 1)
        Material[] houseMaterials = houseRenderer.materials;
        
        if (houseMaterials.Length >= 1)
            houseMaterials[0] = mat1Instance;
            
        if (houseMaterials.Length >= 2)
            houseMaterials[1] = mat2Instance;

        // Reassign the array to the renderer
        houseRenderer.materials = houseMaterials;
    }

    /// <summary>
    /// Returns a random color where R, G, and B are between 30 and 180 (inclusive).
    /// </summary>
    private Color GetRandomRestrictedColor()
    {
        // Provide value between 30 and 180 out of 255
        float r = Random.Range(30f, 180f) / 255f;
        float g = Random.Range(30f, 180f) / 255f;
        float b = Random.Range(30f, 180f) / 255f;

        return new Color(r, g, b, 1f); // 1f is full alpha (opaque)
    }
}
