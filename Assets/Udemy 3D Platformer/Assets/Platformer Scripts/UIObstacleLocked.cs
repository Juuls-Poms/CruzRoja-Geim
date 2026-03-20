using UnityEngine;
using TMPro;

/// <summary>
/// Attach to a destroyable obstacle.
/// Players can purchase/destroy this obstacle using Coins.
/// </summary>
public class UIObstacleLocked : MonoBehaviour
{
    [Header("Obstacle Identity")]
    public string obstacleName; // Equivalent to levelName
    public string displayName;

    [Header("Coin Cost")]
    public int baseCoinCost = 100;

    [Header("UI References")]
    public TMP_Text obstacleNameText; // Equivalent to levelNameText
    public TMP_Text coinCostText;
    public GameObject obstacleCanvas; // The canvas/panel to activate on collision

    [Header("VFX (Optional)")]
    public ParticleSystem destroyParticle;

    private bool isPurchased = false;

    private void Start()
    {
        // Setup UI text if assigned
        if (obstacleNameText != null) 
            obstacleNameText.text = displayName;
            
        if (coinCostText != null) 
            coinCostText.text = "Costo: " + baseCoinCost + " Monedas";

        // Ensure canvas starts hidden
        if (obstacleCanvas != null)
        {
            obstacleCanvas.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isPurchased) return;
        
        if (other.CompareTag("Player"))
        {
            if (obstacleCanvas != null) 
                obstacleCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (isPurchased) return;
        
        if (other.CompareTag("Player"))
        {
            if (obstacleCanvas != null) 
                obstacleCanvas.SetActive(false);
        }
    }

    /// <summary>
    /// Call this from the OnClick() event of the "Buy/Destroy" button on your Canvas
    /// </summary>
    public void TryPurchaseObstacle()
    {
        if (isPurchased) return;

        // Check coin count using the LevelManager
        if (LevelManager.instance == null)
        {
            Debug.LogError("UIObstacleLocked: No LevelManager found in scene!");
            return;
        }

        if (LevelManager.instance.currentCoins < baseCoinCost)
        {
            Debug.Log("UIObstacleLocked: Not enough coins! Need " + baseCoinCost + ", have " + LevelManager.instance.currentCoins);
            return;
        }

        // Deduct coins using LevelManager's helper
        LevelManager.instance.AddCoins(-baseCoinCost);
        Debug.Log($"UIObstacleLocked: Successfully deducted {baseCoinCost} coins.");

        isPurchased = true;

        // Hide canvas immediately
        if (obstacleCanvas != null)
        {
            obstacleCanvas.SetActive(false);
        }

        // Play particle effect if assigned
        if (destroyParticle != null)
        {
            // Detach it from this object so it finishes playing after the obstacle is destroyed
            destroyParticle.transform.SetParent(null);
            destroyParticle.Play();
        }

        // Destroy the obstacle
        Destroy(gameObject);
    }
}
