using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generates DryPlatform prefabs randomly on the terrain surface within a defined bounds area.
/// </summary>
public class DryPlatformGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] dryPlatformPrefabs;

    [Header("Generation Settings")]
    public int numberOfGenerations = 5;
    public float minDistance = 5f;

    [Header("Bounds (uses this object's BoxCollider or manual bounds)")]
    public Vector3 boundsCenter;
    public Vector3 boundsSize = new Vector3(50f, 10f, 50f);

    private List<Vector2> usedPositions = new List<Vector2>();

    private void Start()
    {
        // Try to use a BoxCollider if available
        BoxCollider box = GetComponent<BoxCollider>();
        if (box != null)
        {
            boundsCenter = box.center + transform.position;
            boundsSize = box.size;
        }

        Generate();
    }

    public void Generate()
    {
        if (dryPlatformPrefabs == null || dryPlatformPrefabs.Length == 0)
        {
            Debug.LogWarning("DryPlatformGenerator: No prefabs assigned!");
            return;
        }

        int attempts = 0;
        int placed = 0;
        int maxAttempts = numberOfGenerations * 50;

        while (placed < numberOfGenerations && attempts < maxAttempts)
        {
            attempts++;

            float randX = boundsCenter.x + Random.Range(-boundsSize.x / 2f, boundsSize.x / 2f);
            float randZ = boundsCenter.z + Random.Range(-boundsSize.z / 2f, boundsSize.z / 2f);
            Vector2 flatPos = new Vector2(randX, randZ);

            bool tooClose = false;
            foreach (var p in usedPositions)
            {
                if (Vector2.Distance(p, flatPos) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            // Raycast downward from above to find surface
            Vector3 rayOrigin = new Vector3(randX, boundsCenter.y + boundsSize.y / 2f + 1f, randZ);
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, boundsSize.y + 5f))
            {
                usedPositions.Add(flatPos);
                GameObject selectedPrefab = dryPlatformPrefabs[Random.Range(0, dryPlatformPrefabs.Length)];
                
                // Random Y rotation
                Quaternion randomRot = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                
                GameObject newPlatform = Instantiate(selectedPrefab, hit.point, randomRot, transform);
                
                // Maintain the prefab's original scale even if the parent (generator) is scaled
                newPlatform.transform.localScale = selectedPrefab.transform.localScale;
                
                placed++;
            }
        }

        if (placed < numberOfGenerations)
            Debug.LogWarning("DryPlatformGenerator: Only placed " + placed + "/" + numberOfGenerations);
    }
}
