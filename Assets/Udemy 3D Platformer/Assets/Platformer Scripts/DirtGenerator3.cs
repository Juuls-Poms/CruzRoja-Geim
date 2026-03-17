using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirtGenerator3 : MonoBehaviour
{
    [Header("Prefabs Array")]
    public GameObject[] prefabsToSpawn;
    
    [Header("Settings")]
    public float minDistance = 0.5f;
    public int minElements = 1;
    public int maxElements = 5;

    private void Start()
    {
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0)
        {
            return;
        }

        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogWarning("DirtGenerator3 requires a Collider to know where to spawn!");
            return;
        }

        Bounds bounds = col.bounds;
        List<Vector2> usedPositions = new List<Vector2>();

        int countToSpawn = Random.Range(minElements, maxElements + 1);
        int spawnedCount = 0;

        while (spawnedCount < countToSpawn)
        {
            GameObject prefab = prefabsToSpawn[Random.Range(0, prefabsToSpawn.Length)];
            if (prefab == null) continue;

            bool spawned = false;
            int attempts = 0;

            while (!spawned && attempts < 50)
            {
                attempts++;
                
                float randomX = Random.Range(bounds.min.x, bounds.max.x);
                float randomZ = Random.Range(bounds.min.z, bounds.max.z);
                Vector2 tentativePos = new Vector2(randomX, randomZ);

                bool tooClose = false;
                foreach (Vector2 p in usedPositions)
                {
                    if (Vector2.Distance(p, tentativePos) < minDistance)
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (!tooClose)
                {
                    usedPositions.Add(tentativePos);
                    Vector3 spawnPos = new Vector3(randomX, bounds.max.y, randomZ);
                    
                    GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity, transform);
                    obj.transform.localScale = Vector3.one;
                    spawned = true;
                    spawnedCount++;
                }
            }

            if (attempts >= 50 && !spawned)
            {
                // Give up on this specific instance if no room found
                spawnedCount++;
            }
        }
    }
}
