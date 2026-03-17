using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generates NPC (Indigena) prefabs randomly on top of surfaces within defined bounds.
/// </summary>
public class IndigenasGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] indigenaPrefabs;

    [Header("Generation Settings")]
    [Tooltip("Average number to spawn. Actual count randomized.")]
    public int averageCount = 5;
    public float minDistance = 3f;

    [Header("Bounds")]
    public Vector3 boundsCenter;
    public Vector3 boundsSize = new Vector3(40f, 20f, 40f);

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
        if (indigenaPrefabs == null || indigenaPrefabs.Length == 0)
        {
            Debug.LogWarning("IndigenasGenerator: No prefabs assigned!");
            return;
        }

        int count = Random.Range(Mathf.Max(1, averageCount - 2), averageCount + 3);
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

            Vector3 rayOrigin = new Vector3(randX, boundsCenter.y + boundsSize.y / 2f + 1f, randZ);
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, boundsSize.y + 5f))
            {
                usedPositions.Add(flatPos);
                GameObject selected = indigenaPrefabs[Random.Range(0, indigenaPrefabs.Length)];
                if (selected != null)
                {
                    GameObject npc = Instantiate(selected, hit.point, Quaternion.identity, transform);
                    // Optionally assign bounds to the NPC
                    Indigena indigena = npc.GetComponent<Indigena>();
                    if (indigena != null)
                    {
                        indigena.movementBoundsCenter = boundsCenter;
                        indigena.movementBoundsSize = boundsSize;
                    }
                }
                placed++;
            }
        }
    }
}
