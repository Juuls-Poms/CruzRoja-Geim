using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 0.8 DIRT: Instantiates dirt prefabs at specific transforms.
/// Uses PlayerPrefs to remember which have been cleaned so they don't respawn.
/// </summary>
public class DirtPersistentGenerator : MonoBehaviour
{
    [Header("Generator ID")]
    [Tooltip("Unique ID for this group of dirt objects to track persistence.")]
    public string generatorID;

    [Header("Setup")]
    public GameObject dirtPrefab;
    public Transform[] spawnPoints;

    private void Start()
    {
        if (string.IsNullOrEmpty(generatorID))
        {
            Debug.LogError("DirtPersistentGenerator requires a unique Generator ID!");
            return;
        }

        SpawnPersistentDirt();
    }

    private void SpawnPersistentDirt()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null) continue;

            // Check if this specific point has been cleaned
            string key = "Dirt_" + generatorID + "_Point_" + i;
            bool isCleaned = PlayerPrefs.GetInt(key, 0) == 1;

            if (!isCleaned)
            {
                // Instantiate the dirt
                GameObject dirtObj = Instantiate(dirtPrefab, spawnPoints[i].position, spawnPoints[i].rotation, transform);
                
                // We need to tell the Dirt script which key to save when it gets destroyed
                // Since the original Dirt.cs doesn't have this, we'll create a small wrapper 
                // or just modify the Dirt.cs to accept a callback/key if possible.
                // However, to keep it clean, I'll attach a small helper to the instance.
                DirtPersistenceHelper helper = dirtObj.AddComponent<DirtPersistenceHelper>();
                helper.persistenceKey = key;
            }
        }
    }
}

/// <summary>
/// Small helper to save the cleaned state when the Dirt is destroyed.
/// </summary>
public class DirtPersistenceHelper : MonoBehaviour
{
    public string persistenceKey;

    private void OnDestroy()
    {
        // Check if the application is quitting to avoid saving during cleanup
        if (!gameObject.scene.isLoaded) return;

        // If it was destroyed (cleaned), save it. 
        // Note: This relies on the original Dirt.cs calling Destroy(gameObject) as the FINAL step.
        if (!string.IsNullOrEmpty(persistenceKey))
        {
            PlayerPrefs.SetInt(persistenceKey, 1);
            PlayerPrefs.Save();
        }
    }
}
