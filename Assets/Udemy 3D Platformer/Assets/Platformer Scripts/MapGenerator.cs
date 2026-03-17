using UnityEngine;

/// <summary>
/// Attached to a Terrain or a manager to generate height data.
/// Generates a smooth island-like perlin noise map of 200x200 
/// with a max height of 1000 and edges curved down to 0 smoothly.
/// Note: To see the changes in Editor without playing, you may need a custom Inspector button.
/// Currently runs on Start().
/// </summary>
public class MapGenerator : MonoBehaviour
{
    public Terrain targetTerrain;
    
    [Header("Noise Settings")]
    public float scale = 20f;
    public float heightMultiplier = 0.2f; // Unity terrain heights are normalized 0-1. 0.2 means max 200 units on a 1000 unit terrain

    [Header("Edge Smoothness (Island Falloff)")]
    // Defines how thick the "smooth edge" dropoff margin should be near the borders
    public float edgePadding = 20f; 

    void Start()
    {
        if (targetTerrain == null)
        {
            targetTerrain = GetComponent<Terrain>();
        }

        if (targetTerrain != null)
        {
            GenerateTerrain();
        }
        else
        {
            Debug.LogWarning("MapGenerator: No Terrain assigned or found!");
        }
    }

    public void GenerateTerrain()
    {
        TerrainData tData = targetTerrain.terrainData;
        
        // Ensure size is exactly what you requested
        // tData.size = new Vector3(200f, 1000f, 200f);

        int resolution = tData.heightmapResolution;
        float[,] heights = new float[resolution, resolution];

        // Random offset for unique noise each time
        float offsetX = Random.Range(0f, 9999f);
        float offsetY = Random.Range(0f, 9999f);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // Normalize coordinates 0 to 1
                float xCoord = (float)x / resolution;
                float yCoord = (float)y / resolution;

                // Calculate Perlin Noise
                float perlinValue = Mathf.PerlinNoise(xCoord * scale + offsetX, yCoord * scale + offsetY);

                // Apply Falloff (smooth edges down to 0)
                // We find the normalized distance from the center (0.5, 0.5)
                float distX = Mathf.Abs(xCoord - 0.5f) * 2f; // 0 at center, 1 at edge
                float distY = Mathf.Abs(yCoord - 0.5f) * 2f;
                float dist = Mathf.Max(distX, distY); // Square falloff gradient

                // Calculate dampening multiplier
                // We want values near the edge (dist -> 1) to push the multiplier -> 0
                // We define an 'island radius' where the falloff starts
                float falloffMultiplier = 1f;
                float innerSafeRadius = 1f - (edgePadding / 100f); // e.g. 0.8 starts slope 20 units from edge on 200x200
                
                if (dist > innerSafeRadius)
                {
                    // Scale from 1 down to 0 as it approaches the exact edge
                    float dropoffT = (dist - innerSafeRadius) / (1f - innerSafeRadius);
                    falloffMultiplier = Mathf.Lerp(1f, 0f, dropoffT);
                    
                    // Smoothstep the multiplier to make the slope curved instead of harsh angle
                    falloffMultiplier = falloffMultiplier * falloffMultiplier * (3f - 2f * falloffMultiplier);
                }

                // Unity Terrain heights are 0.0 to 1.0 floats.
                // 1.0 represents the Y magnitude specified on the TerrainData size.
                heights[y, x] = perlinValue * heightMultiplier * falloffMultiplier;
            }
        }

        tData.SetHeights(0, 0, heights);
    }
}
