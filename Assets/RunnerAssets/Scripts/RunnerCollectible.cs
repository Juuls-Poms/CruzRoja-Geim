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

    [Header("Dog Movement Settings")]
    [Tooltip("How fast the dog moves between lanes")]
    public float dogMoveSpeed = 8f;
    [Tooltip("How often the dog decides to switch lanes")]
    public float dogMoveInterval = 3f;
    private float dogMoveTimer = 0f;
    private float targetX = 0f;
    private readonly float[] lanes = { -3.1f, 0f, 3.1f };

    [Header("Feedback")]
    public ParticleSystem collectParticle;

    [Header("Migrant Specific")]
    public Animator migrantAnimator;
    public Transform prefabSpawnPoint;
    public GameObject migrantHappyPrefab;

    private bool collected = false;

    private void Start()
    {
        if (type == CollectibleType.Dog)
        {
            // Initialize targetX to the closest lane to its starting position
            targetX = GetClosestLane(transform.position.x);
        }
    }

    private void Update()
    {
        if (type == CollectibleType.Dog && !collected)
        {
            dogMoveTimer += Time.deltaTime;
            
            // Periodically pick a new lane
            if (dogMoveTimer >= dogMoveInterval)
            {
                dogMoveTimer = 0f;
                targetX = lanes[Random.Range(0, lanes.Length)];
            }

            // Move towards the target lane on the X axis only
            if (Mathf.Abs(transform.position.x - targetX) > 0.01f)
            {
                float newX = Mathf.MoveTowards(transform.position.x, targetX, dogMoveSpeed * Time.deltaTime);
                transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            }
        }
    }

    private float GetClosestLane(float currentX)
    {
        float closest = lanes[0];
        float minDiff = Mathf.Abs(currentX - lanes[0]);
        for (int i = 1; i < lanes.Length; i++)
        {
            float diff = Mathf.Abs(currentX - lanes[i]);
            if (diff < minDiff)
            {
                minDiff = diff;
                closest = lanes[i];
            }
        }
        return closest;
    }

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
                // Play happy animation on the Migrant NPC itself
                if (migrantAnimator != null)
                    migrantAnimator.SetTrigger("migrant happy");

                // Spawn the happy prefab with a scale-in animation
                if (migrantHappyPrefab != null && prefabSpawnPoint != null)
                    StartCoroutine(SpawnAndScalePrefab());
                
                // NOTE: The Migrant NPC is intentionally NOT destroyed — it stays in the scene.
            }
            else
            {
                // Dog – visual/audio feedback then destroy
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

        // Also play the happy animation on the spawned prefab (if it has an Animator)
        Animator spawnedAnim = spawned.GetComponent<Animator>();
        if (spawnedAnim == null) spawnedAnim = spawned.GetComponentInChildren<Animator>();
        if (spawnedAnim != null)
            spawnedAnim.SetTrigger("migrant happy");

        // Play collect particle
        if (collectParticle != null)
        {
            ParticleSystem p = Instantiate(collectParticle, transform.position, Quaternion.identity);
            p.Play();
        }

        // The original Migrant NPC is kept alive — do NOT Destroy(gameObject) here.
    }
}
