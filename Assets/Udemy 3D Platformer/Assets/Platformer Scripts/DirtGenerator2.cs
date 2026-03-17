using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirtGenerator2 : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject prefabA;
    public GameObject prefabB;
    
    [Header("Settings")]
    public Terrain targetTerrain;
    public int numberOfGenerations = 20;

    // The restricted playable area of the 200x200 terrain (10 to 190)
    public float minCoord = 10f;
    public float maxCoord = 190f;

    // Minimum distance between spawned prefabs (0.2 Unity Units = ~20cm)
    public float minDistance = 0.2f;

    // Optional height constraints (e.g., don't spawn underwater)
    public float minHeight = 5f;
    public float maxHeight = 800f;

    private List<Vector2> usedPositions = new List<Vector2>();

    private void Start()
    {
        if (targetTerrain == null)
            targetTerrain = FindObjectOfType<Terrain>();

        if (targetTerrain != null && prefabA != null && prefabB != null)
        {
            Generate();
        }
        else
        {
            Debug.LogWarning("DirtGenerator2: Missing references (Terrain or Prefabs)!");
        }
    }

    public void Generate()
    {
        int spawnAttempts = 0;
        int successfulSpawns = 0;
        
        // Max attempts to prevent infinite loops if area gets too crowded
        int maxAttempts = numberOfGenerations * 50;

        while (successfulSpawns < numberOfGenerations && spawnAttempts < maxAttempts)
        {
            spawnAttempts++;

            // 1. Pick random X and Z inside the restricted 180x180 area
            float randX = Random.Range(minCoord, maxCoord);
            float randZ = Random.Range(minCoord, maxCoord);
            Vector2 tentativePos = new Vector2(randX, randZ);

            // 2. Check spacing constraint (Is it at least minDistance away from existing?)
            bool tooClose = false;
            foreach (Vector2 existingPos in usedPositions)
            {
                if (Vector2.Distance(tentativePos, existingPos) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }

            if (tooClose) continue;

            // 3. Get Terrain Y height at this world coordinate
            float worldY = targetTerrain.SampleHeight(new Vector3(randX, 0, randZ));
            
            // Note: SampleHeight doesn't include the terrain's base transform Y, so we add it if the terrain isn't at 0,0,0
            worldY += targetTerrain.transform.position.y;

            // 4. Check height constraints
            if (worldY < minHeight || worldY > maxHeight)
            {
                continue; // Too high or too low, try another spot
            }

            // 5. Success! Mark position and spawn
            usedPositions.Add(tentativePos);

            Vector3 finalSpawnVector = new Vector3(randX, worldY, randZ);
            
            // 50/50 chance for either prefab
            GameObject selectedPrefab = (Random.value > 0.5f) ? prefabA : prefabB;

            Instantiate(selectedPrefab, finalSpawnVector, Quaternion.identity, transform);
            successfulSpawns++;
        }

        if (successfulSpawns < numberOfGenerations)
        {
            Debug.LogWarning("DirtGenerator2 could only fit " + successfulSpawns + " out of " + numberOfGenerations + " requested prefabs into constraints.");
        }
    }
}
