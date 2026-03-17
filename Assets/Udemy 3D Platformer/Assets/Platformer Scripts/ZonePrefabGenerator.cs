using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns a random number of prefabs within a zone defined by 4 transform points.
/// </summary>
public class ZonePrefabGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] prefabsToSpawn;

    [Header("Count Range")]
    public int minCount = 5;
    public int maxCount = 10;

    [Header("Zone Boundaries (Polygon Points)")]
    public Transform[] zonePoints;

    [Header("Settings")]
    public Vector3 spawnOffset;
    public bool alignFromBottom = true;
    public float minDistance = 2f;
    public float raycastHeight = 50f;
    public LayerMask groundLayer = -1;

    private List<Vector2> usedPositions = new List<Vector2>();

    private void Start()
    {
        Generate();
    }

    [ContextMenu("Generate Zone Prefabs")]
    public void Generate()
    {
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0) return;
        if (zonePoints == null || zonePoints.Length < 3)
        {
            Debug.LogWarning("ZonePrefabGenerator: Please assign at least 3 points to define a zone!");
            return;
        }

        usedPositions.Clear();

        // Calculate areas of triangles in the fan for weighted selection
        float[] cumulativeAreas = new float[zonePoints.Length - 2];
        float totalArea = 0f;
        for (int i = 0; i < zonePoints.Length - 2; i++)
        {
            float area = GetTriangleArea(zonePoints[0].position, zonePoints[i + 1].position, zonePoints[i + 2].position);
            totalArea += area;
            cumulativeAreas[i] = totalArea;
        }

        int spawnCount = Random.Range(minCount, maxCount + 1);
        int placed = 0;
        int attempts = 0;
        int maxAttempts = spawnCount * 100;

        while (placed < spawnCount && attempts < maxAttempts)
        {
            attempts++;

            // Pick a triangle based on weighted area
            float randomVal = Random.Range(0f, totalArea);
            int triIndex = 0;
            for (int i = 0; i < cumulativeAreas.Length; i++)
            {
                if (randomVal <= cumulativeAreas[i])
                {
                    triIndex = i;
                    break;
                }
            }

            // Pick random point in the selected triangle
            Vector3 spawnPoint = GetRandomPointInTriangle(
                zonePoints[0].position, 
                zonePoints[triIndex + 1].position, 
                zonePoints[triIndex + 2].position
            );

            Vector2 flatPos = new Vector2(spawnPoint.x, spawnPoint.z);

            // Distance check
            bool tooClose = false;
            foreach (var pos in usedPositions)
            {
                if (Vector2.Distance(pos, flatPos) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }

            if (tooClose) continue;

            // Raycast down to surface
            Vector3 rayOrigin = spawnPoint + Vector3.up * raycastHeight;
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, raycastHeight * 2f, groundLayer))
            {
                usedPositions.Add(flatPos);

                GameObject prefab = prefabsToSpawn[Random.Range(0, prefabsToSpawn.Length)];
                
                // Random Y rotation
                Quaternion randomRot = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                
                // Apply spawn point + global offset
                Vector3 finalPos = hit.point + spawnOffset;

                GameObject instance = Instantiate(prefab, finalPos, randomRot, transform);
                
                // Keep original scale
                instance.transform.localScale = prefab.transform.localScale;

                // Align from bottom if requested
                if (alignFromBottom)
                {
                    MeshRenderer renderer = instance.GetComponentInChildren<MeshRenderer>();
                    if (renderer != null)
                    {
                        float yOffset = instance.transform.position.y - renderer.bounds.min.y;
                        instance.transform.position += new Vector3(0, yOffset, 0);
                    }
                }

                placed++;
            }
        }
    }

    private float GetTriangleArea(Vector3 a, Vector3 b, Vector3 c)
    {
        return Vector3.Cross(b - a, c - a).magnitude * 0.5f;
    }

    private Vector3 GetRandomPointInTriangle(Vector3 a, Vector3 b, Vector3 c)
    {
        float r1 = Random.value;
        float r2 = Random.value;
        if (r1 + r2 > 1)
        {
            r1 = 1 - r1;
            r2 = 1 - r2;
        }
        return a + r1 * (b - a) + r2 * (c - a);
    }

    private void OnDrawGizmos()
    {
        if (zonePoints != null && zonePoints.Length >= 3)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < zonePoints.Length; i++)
            {
                if (zonePoints[i] == null) continue;
                int next = (i + 1) % zonePoints.Length;
                if (zonePoints[next] == null) continue;
                Gizmos.DrawLine(zonePoints[i].position, zonePoints[next].position);
            }
        }
    }
}
