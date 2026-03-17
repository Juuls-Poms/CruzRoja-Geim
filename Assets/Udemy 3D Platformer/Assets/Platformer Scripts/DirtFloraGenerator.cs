using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generates a random number of prefabs on top of surfaces (terrain, objects, etc.).
/// Uses raycasting downward to find the surface.
/// </summary>
public class DirtFloraGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] prefabs;

    [Header("Generation Settings")]
    [Tooltip("Average number of objects to spawn. Actual count is randomized around this.")]
    public int averageCount = 10;
    public float minDistance = 1f;

    [Header("Bounds")]
    public Vector3 boundsCenter;
    public Vector3 boundsSize = new Vector3(30f, 20f, 30f);

    private List<Vector2> usedPositions = new List<Vector2>();

    private void Start()
    {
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
        if (prefabs == null || prefabs.Length == 0)
        {
            Debug.LogWarning("DirtFloraGenerator: No prefabs assigned!");
            return;
        }

        int count = Random.Range(Mathf.Max(1, averageCount - 3), averageCount + 4);
        int attempts = 0;
        int placed = 0;
        int maxAttempts = count * 50;

        while (placed < count && attempts < maxAttempts)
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

            // Raycast downward to land on surface
            Vector3 rayOrigin = new Vector3(randX, boundsCenter.y + boundsSize.y / 2f + 1f, randZ);
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, boundsSize.y + 5f))
            {
                usedPositions.Add(flatPos);
                GameObject selected = prefabs[Random.Range(0, prefabs.Length)];
                if (selected != null)
                    Instantiate(selected, hit.point, Quaternion.identity, transform);
                placed++;
            }
        }
    }
}
