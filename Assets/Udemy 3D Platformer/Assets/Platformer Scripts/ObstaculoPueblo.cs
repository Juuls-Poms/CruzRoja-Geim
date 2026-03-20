using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ObstaculoPueblo – Coin-gated Town Obstacle
///
/// Attach to an obstacle GameObject (with a Collider).
/// When the player walks into it, a Canvas is shown asking
/// them to pay a coin cost to remove the obstacle.
///
/// • Pay button  : spends coins, plays a particle, destroys this obstacle, hides canvas.
/// • Cancel button: hides canvas without doing anything.
///
/// Wire the buttons in the Inspector using:
///   payButton.onClick.AddListener(() => obstacle.TryPay());
///   cancelButton.onClick.AddListener(() => obstacle.CancelPay());
/// OR reference this script's public methods directly from the Button's UnityEvent.
/// </summary>
public class ObstaculoPueblo : MonoBehaviour
{
    [Header("Cost")]
    [Tooltip("How many coins the player must spend to remove this obstacle.")]
    public int coinCost = 10;

    [Header("Canvas")]
    [Tooltip("The Canvas (or panel) to show when the player collides with this obstacle.")]
    public GameObject obstacleCanvas;

    [Header("VFX")]
    [Tooltip("Particle System to play when the obstacle is successfully removed.")]
    public ParticleSystem removeParticle;

    [Tooltip("Optional prefab to instantiate at this position when the obstacle is removed.")]
    public GameObject removeInstantiatePrefab;

    [Header("UI Buttons (optional wiring)")]
    [Tooltip("Assign the Pay button here to auto-wire its onClick listener at runtime.")]
    public Button payButton;

    [Tooltip("Assign the Cancel button here to auto-wire its onClick listener at runtime.")]
    public Button cancelButton;

    [Header("Feedback Text (optional)")]
    [Tooltip("Assign a Text/TMP_Text to display 'Not enough coins' feedback.")]
    public TMPro.TextMeshProUGUI feedbackText;

    private bool obstacleActive = true;

    // ─────────────────────────────────────────────────────────────────────────
    private void Start()
    {
        // Auto-wire buttons if assigned in the Inspector
        if (payButton    != null) payButton.onClick.AddListener(TryPay);
        if (cancelButton != null) cancelButton.onClick.AddListener(CancelPay);

        // Make sure the canvas starts hidden
        if (obstacleCanvas != null) obstacleCanvas.SetActive(false);
    }

    // ─────────────────────────────────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!obstacleActive) return;
        if (!other.CompareTag("Player")) return;

        ShowCanvas();
    }

    // Also support non-trigger colliders
    private void OnCollisionEnter(Collision collision)
    {
        if (!obstacleActive) return;
        if (!collision.collider.CompareTag("Player")) return;

        ShowCanvas();
    }

    // ─────────────────────────────────────────────────────────────────────────
    private void ShowCanvas()
    {
        if (obstacleCanvas == null) return;
        obstacleCanvas.SetActive(true);
        if (feedbackText != null) feedbackText.text = "";
    }

    // ─────────────────────────────────────────────────────────────────────────
    /// <summary>
    /// Called by the Pay button.
    /// Checks the player's coin count; if enough, removes the obstacle.
    /// </summary>
    public void TryPay()
    {
        // Use LevelManager coins (Platformer) or MonedaManager (Runner / global)
        int playerCoins = GetPlayerCoins();

        if (playerCoins >= coinCost)
        {
            SpendCoins(coinCost);
            RemoveObstacle();
        }
        else
        {
            // Not enough coins – show feedback
            if (feedbackText != null)
                feedbackText.text = $"Need {coinCost} coins! (You have {playerCoins})";
            Debug.Log($"[ObstaculoPueblo] Not enough coins. Need {coinCost}, have {playerCoins}.");
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    /// <summary>Called by the Cancel button. Just hides the canvas.</summary>
    public void CancelPay()
    {
        if (obstacleCanvas != null) obstacleCanvas.SetActive(false);
    }

    // ─────────────────────────────────────────────────────────────────────────
    private void RemoveObstacle()
    {
        obstacleActive = false;

        // Hide the canvas immediately
        if (obstacleCanvas != null) obstacleCanvas.SetActive(false);

        // Play removal particle
        if (removeParticle != null)
        {
            removeParticle.transform.position = transform.position;
            removeParticle.Play();

            // Detach so it survives the Destroy call
            removeParticle.transform.SetParent(null);
        }

        // Optionally instantiate a prefab (e.g. debris, effect)
        if (removeInstantiatePrefab != null)
            Instantiate(removeInstantiatePrefab, transform.position, transform.rotation);

        // Destroy this obstacle
        Destroy(gameObject);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // ── Coin helpers (works for both platformer and runner) ──────────────────

    private int GetPlayerCoins()
    {
        // Prefer MonedaManager (runner / global) if available
        if (MonedaManager.Instancia != null)
            return MonedaManager.Instancia.MonedasTotales;

        // Fallback to Platformer LevelManager
        if (LevelManager.instance != null)
            return LevelManager.instance.currentCoins;

        return 0;
    }

    private void SpendCoins(int amount)
    {
        if (MonedaManager.Instancia != null)
        {
            MonedaManager.Instancia.GastarMonedas(amount);
            return;
        }

        if (LevelManager.instance != null)
        {
            LevelManager.instance.currentCoins -= amount;
            // Reflect in Platformer UI if available
            if (UIController.instance != null)
                UIController.instance.coinText.text = LevelManager.instance.currentCoins.ToString();
            PlayerPrefs.SetInt("Coins", LevelManager.instance.currentCoins);
            PlayerPrefs.Save();
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (TryGetComponent<Collider>(out var col))
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);

        // Show cost label position
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position + Vector3.up * 2f, 0.2f);
    }
}
