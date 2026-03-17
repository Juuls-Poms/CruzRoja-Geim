using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirtGenerator : MonoBehaviour
{
    [Header("Generation Settings")]
    public GameObject dirtPrefab;
    public int maxDirt = 10;
    
    // Start is called before the first frame update
    void Start()
    {
        if (dirtPrefab == null)
        {
            Debug.LogWarning("DirtGenerator needs a Dirt Prefab assigned!");
            return;
        }

        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogWarning("DirtGenerator requires a Collider on the same object to determine spawn area bounds.");
            return;
        }

        Bounds bounds = col.bounds;
        
        // Pick a random number of dirts to spawn up to maxDirt
        int numToSpawn = Random.Range(1, maxDirt + 1);

        for (int i = 0; i < numToSpawn; i++)
        {
            // Pick random X and Z within the collider's bounds
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomZ = Random.Range(bounds.min.z, bounds.max.z);

            // Set Y to the top of the bounds
            Vector3 spawnPos = new Vector3(randomX, bounds.max.y, randomZ);

            GameObject obj = Instantiate(dirtPrefab, spawnPos, Quaternion.identity, transform);
            obj.transform.localScale = Vector3.one;
        }
    }
}
