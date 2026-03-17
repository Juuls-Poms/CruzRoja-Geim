using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Attach to a locked level node in the Level Select scene.
/// Players can purchase this level using Coins. Price doubles with each level bought.
/// </summary>
public class UILevelLocked : MonoBehaviour
{
    [Header("Level Identity")]
    public string levelName;
    public string displayName;

    [Header("Coin Cost")]
    public int baseCoinCost = 100;  // First level costs this. Each subsequent doubles.

    [Header("UI References")]
    public TMP_Text levelNameText;
    public TMP_Text coinCostText;
    public GameObject uiLevelProgress;   // Panel to activate after purchase
    public Canvas levelInfoCanvas; // The info box to fade out

    [Header("Script Activation")]
    public MonoBehaviour scriptToEnable; // Custom script to enable upon purchase
    public Animator levelAnimator;  // Animator with "BuildingProcess" trigger

    private Vector3 originalScale;
    private Coroutine scaleCoroutine;
    private int actualCost;
    private bool isPurchased;

    private void Start()
    {
        // Position player if returning from this level
        if (PlayerPrefs.GetString("CurrentLevel") == levelName)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.charCon.Move(transform.position - player.transform.position);
                FindObjectOfType<CameraController>()?.SnapToTarget();
            }
        }

        // Check if already purchased
        isPurchased = PlayerPrefs.GetInt("LevelBought_" + levelName, 0) == 1;

        // Calculate actual cost based on global bought count
        int buyCount = PlayerPrefs.GetInt("TotalLevelsBought", 0);
        actualCost = baseCoinCost * (int)Mathf.Pow(2, buyCount);

        if (levelNameText != null) levelNameText.text = displayName;
        if (coinCostText != null) coinCostText.text = "Cost: " + actualCost + " Coins";

        // Initial Canvas States
        if (levelInfoCanvas != null)
        {
            levelInfoCanvas.gameObject.SetActive(false); // Default to off, trigger activates it
        }

        if (uiLevelProgress != null)
        {
            UILevelProgress progressScript = uiLevelProgress.GetComponent<UILevelProgress>();
            
            if (isPurchased)
            {
                // Level bought: enable progress UI, disable this locked script
                uiLevelProgress.SetActive(true);
                if (progressScript != null) 
                {
                    progressScript.enabled = true;
                    if (progressScript.levelCanvas != null) progressScript.levelCanvas.gameObject.SetActive(false); // trigger will show it
                }
                if (scriptToEnable != null) scriptToEnable.enabled = true;
                this.enabled = false;
            }
            else
            {
                // Level not bought: Deactivate the entire progress UI object
                uiLevelProgress.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isPurchased) return;
        if (other.CompareTag("Player"))
        {
            if (levelInfoCanvas != null) levelInfoCanvas.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (isPurchased) return;
        if (other.CompareTag("Player"))
        {
            if (levelInfoCanvas != null) levelInfoCanvas.gameObject.SetActive(false);
        }
    }


    public void TryPurchaseLevel()
    {
        if (isPurchased)
        {
            // If already purchased but script was just re-enabled, just transition
            if (uiLevelProgress != null)
            {
                uiLevelProgress.SetActive(true);
                UILevelProgress progressScript = uiLevelProgress.GetComponent<UILevelProgress>();
                if (progressScript != null) progressScript.enabled = true;

                if (scriptToEnable != null) scriptToEnable.enabled = true;

                this.enabled = false;
            }
            return;
        }

        // Check coin count using the LevelManager's active stat
        if (LevelManager.instance == null)
        {
            Debug.LogError("UILevelLocked: No LevelManager found in scene!");
            return;
        }

        Debug.Log($"UILevelLocked: Attempting purchase. Cost: {actualCost}, Current Coins: {LevelManager.instance.currentCoins}");

        if (LevelManager.instance.currentCoins < actualCost)
        {
            Debug.Log("UILevelLocked: Not enough coins! Need " + actualCost + ", have " + LevelManager.instance.currentCoins);
            return;
        }

        // Deduct coins using LevelManager's helper
        LevelManager.instance.AddCoins(-actualCost);
        Debug.Log($"UILevelLocked: Successfully deducted {actualCost} coins. New balance: {LevelManager.instance.currentCoins}");

        // Track purchase globally
        int buyCount = PlayerPrefs.GetInt("TotalLevelsBought", 0);
        PlayerPrefs.SetInt("TotalLevelsBought", buyCount + 1);
        PlayerPrefs.SetInt("LevelBought_" + levelName, 1);
        PlayerPrefs.Save();
        Debug.Log($"UILevelLocked: Saved purchase for {levelName}. Total levels bought: {buyCount + 1}");

        isPurchased = true;

        // Run animation and transition
        if (levelAnimator != null)
            levelAnimator.SetTrigger("BuildingProcess");

        StartCoroutine(PurchaseTransitionRoutine());
    }

    private IEnumerator PurchaseTransitionRoutine()
    {
        // Swap canvases instantly
        if (levelInfoCanvas != null)
        {
            levelInfoCanvas.gameObject.SetActive(false);
        }

        if (uiLevelProgress != null)
        {
            uiLevelProgress.SetActive(true);
            UILevelProgress progressScript = uiLevelProgress.GetComponent<UILevelProgress>();
            if (progressScript != null)
            {
                progressScript.enabled = true;
            }

            if (scriptToEnable != null) scriptToEnable.enabled = true;
        }

        yield return null; // Small break for the building animation to be seen
        this.enabled = false;
    }
}
