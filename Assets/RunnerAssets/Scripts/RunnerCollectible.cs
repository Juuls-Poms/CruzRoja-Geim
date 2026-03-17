using System.Collections;
using UnityEngine;

/// <summary>
/// 2.2 / 2.3 Runner Collectible: Attaches to Dogs or Migrants in the Runner mode.
/// </summary>
public class RunnerCollectible : MonoBehaviour
{
    public enum CollectibleType
    {
        Dog,
        Migrant
    }

    [Header("Settings")]
    public CollectibleType type = CollectibleType.Dog;
    public int amount = 1;

    [Header("Feedback")]
    public ParticleSystem collectParticle;

    [Header("Migrant Specific")]
    public Animator migrantAnimator;
    public Transform prefabSpawnPoint;
    public GameObject migrantHappyPrefab;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // Notify GameManager
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.AddCollectible(type, amount);
            }

            if (type == CollectibleType.Migrant)
            {
                // Play migrant happy animation
                if (migrantAnimator != null)
                    migrantAnimator.SetTrigger("migrant happy");

                // Spawn and scale-in the prefab
                if (migrantHappyPrefab != null && prefabSpawnPoint != null)
                    StartCoroutine(SpawnAndScalePrefab());
                
            }
            else
            {
                // Visual/Audio feedback
                if (collectParticle != null)
                {
                    ParticleSystem p = Instantiate(collectParticle, transform.position, Quaternion.identity);
                    p.Play();
                }
                Destroy(gameObject);
            }
        }
    }

    private IEnumerator SpawnAndScalePrefab()
    {
        GameObject spawned = Instantiate(migrantHappyPrefab, prefabSpawnPoint.position, prefabSpawnPoint.rotation);
        spawned.transform.localScale = Vector3.zero;

        float elapsed = 0f;
        float duration = 0.5f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Ease out: smooth scale from 0 to 1
            float scale = 1f - Mathf.Pow(1f - t, 3f);
            spawned.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        spawned.transform.localScale = Vector3.one;

        // Play collect particle
        if (collectParticle != null)
        {
            ParticleSystem p = Instantiate(collectParticle, transform.position, Quaternion.identity);
            p.Play();
        }

        Destroy(gameObject); // Remove the original collectible
    }
}
