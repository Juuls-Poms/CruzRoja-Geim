using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Attach to a "Dirt" object in the scene.
/// It is cleaned when:
///   - The WaterSpin collider (child of the player) touches it, OR
///   - The WaterGun raycast hits it (call CleanDirt() from PlayerController when didHit and hit.collider is Dirt)
///
/// On cleaning: the renderer's material color fades to white over 2 seconds,
/// then the object deactivates and gives the player 20 coins.
/// </summary>
public class Dirt : MonoBehaviour
{
    [Header("Settings")]
    public float cleanDuration = 2f;   // seconds to fade to white
    public GameObject coinPrefab;      // the prefab to burst out
    public ParticleSystem completedParticle;

    // Internal
    private bool isCleaning = false;
    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();

        if (rend != null)
            originalColor = rend.material.color;
    }

    // Called when ANY collider touches this object
    private void OnTriggerEnter(Collider other)
    {
        if (isCleaning) return;

        if (other.CompareTag("Player"))
        {
            if (other.isTrigger || other is SphereCollider)
            {
                StartCleaning();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Rely purely on the root trigger hit in OnTriggerEnter instead of solid collisions for programmatic spin events
    }

    /// <summary>
    /// Call this from PlayerController when the WaterGun raycast hits this Dirt object.
    /// Example in PlayerController (inside water gun active block):
    ///     if (didHit)
    ///     {
    ///         Dirt dirt = hit.collider.GetComponent<Dirt>();
    ///         if (dirt != null) dirt.CleanDirt();
    ///     }
    /// </summary>
    public void CleanDirt()
    {
        if (!isCleaning)
            StartCleaning();
    }

    private void StartCleaning()
    {
        isCleaning = true;
        StartCoroutine(CleanRoutine());
    }

    private IEnumerator CleanRoutine()
    {
        float elapsed = 0f;
        Color startColor = originalColor;
        Color targetColor = Color.white;

        while (elapsed < cleanDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / cleanDuration);

            if (rend != null)
                rend.material.color = Color.Lerp(startColor, targetColor, t);

            yield return null;
        }

        // Burst 5 coins smoothly
        if (coinPrefab != null)
        {
            for (int i = 0; i < 5; i++)
            {
                GameObject newCoin = Instantiate(coinPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                Coin coinScript = newCoin.GetComponent<Coin>();
                if (coinScript != null)
                {
                    // Random local offset only on horizontal plane, maintain Y
                    Vector2 flatOffset = Random.insideUnitCircle * 3f;
                    Vector3 randomOffset = new Vector3(flatOffset.x, 0f, flatOffset.y);
                    
                    coinScript.MoveToOffset(transform.position + randomOffset);
                }
            }
        }

        if (completedParticle != null)
        {
            ParticleSystem p = Instantiate(completedParticle, transform.position, Quaternion.identity);
            p.Play();
        }

        // Notify Mission System
        if (UIMissions.instance != null)
            UIMissions.instance.OnDirtCleaned();

        // Wait 1 second before destroying
        yield return new WaitForSeconds(1f);

        // Destroy the object
        Destroy(gameObject);
    }
}
