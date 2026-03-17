using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// "Please Donate" style community stand.
/// Interacts with the player to purchase elements, preview them with a material, and place them globally.
/// </summary>
public class CommunityStandSystem : MonoBehaviour
{
    [Header("Stand Identity (For Saving)")]
    public string elementID;

    [Header("Economy & Setup")]
    public GameObject elementPrefab;
    public int currentPrice = 100;
    public Transform placementTransform; // Usually child of player hand or front offset
    public Material previewMaterial;
    
    [Header("UI References")]
    public GameObject standCanvas;
    public TMP_Text priceText;
    public TMP_Text nameText;
    public UnityEngine.UI.Image productImage; // Image showing the product

    private GameObject activePreviewObject;
    private bool isPlayerInRange = false;
    private bool isPlacingMode = false;
    
    // Original Material Cache for when the item is finally placed
    private Material[] originalMaterials;

    private void Start()
    {
        if (standCanvas != null) standCanvas.SetActive(false);

        // Load price multiplier state
        int purchaseCount = PlayerPrefs.GetInt("StandPurchases_" + elementID, 0);
        currentPrice = currentPrice * (int)Mathf.Pow(2, purchaseCount);

        UpdateUI();

        // Restore previously bought items for this stand across scene loads
        RestorePlacedElements();
    }

    private void UpdateUI()
    {
        if (priceText != null) priceText.text = "Precio: " + currentPrice + " Semillas";
        if (nameText != null) nameText.text = elementID;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isPlacingMode)
        {
            isPlayerInRange = true;
            if (standCanvas != null) standCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (standCanvas != null) standCanvas.SetActive(false);
        }
    }

    private void Update()
    {
        // Handle "Enter" key press during placement mode
        if (isPlacingMode && Input.GetKeyDown(KeyCode.Return))
        {
            TryPlaceElement();
        }
    }

    public void OnBuyButtonPressed()
    {
        if (!isPlayerInRange || isPlacingMode) return;
        if (LevelManager.instance == null) return;

        if (LevelManager.instance.currentCoins >= currentPrice)
        {
            // 1. Pay
            LevelManager.instance.AddCoins(-currentPrice);
            
            // Increment price for next time
            int purchaseCount = PlayerPrefs.GetInt("StandPurchases_" + elementID, 0);
            purchaseCount++;
            PlayerPrefs.SetInt("StandPurchases_" + elementID, purchaseCount);
            
            currentPrice *= 2;
            UpdateUI();

            // 2. Hide Canvas
            if (standCanvas != null) standCanvas.SetActive(false);
            
            // 3. Instantiate Preview
            StartPlacementMode();
        }
        else
        {
            Debug.Log("Not enough coins for Stand Item!");
            AudioManager.instance.PlaySFXPitched(6); // Generic error/bump sound
        }
    }

    private void StartPlacementMode()
    {
        isPlacingMode = true;

        PlayerController player = FindObjectOfType<PlayerController>();
        Transform targetParent = placementTransform != null ? placementTransform : player.transform;

        // Instantiate at parent
        activePreviewObject = Instantiate(elementPrefab, targetParent.position + (targetParent.forward * 2f), targetParent.rotation, targetParent);
        
        // Cache original materials and apply preview material
        Renderer[] renderers = activePreviewObject.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            // Assuming single renderer for simplicity of this script
            originalMaterials = renderers[0].materials;
            
            Material[] previewMats = new Material[originalMaterials.Length];
            for(int i=0; i<previewMats.Length; i++) previewMats[i] = previewMaterial;
            renderers[0].materials = previewMats;
        }

        // Disable physical collider during preview to prevent physics freakoúts
        Collider col = activePreviewObject.GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    private void TryPlaceElement()
    {
        if (activePreviewObject == null) return;

        // Note: The user requested it shouldn't be placed if colliding. 
        // We do a brief overlap sphere check on its bounding box to see if it hits environment
        // Assuming environment is default layer or specific layer
        Collider col = activePreviewObject.GetComponent<Collider>();
        if(col != null)
        {
            Collider[] overlaps = Physics.OverlapBox(col.bounds.center, col.bounds.extents, activePreviewObject.transform.rotation);
            bool isBlocked = false;
            foreach(var overlap in overlaps)
            {
                if(overlap.gameObject != activePreviewObject && !overlap.CompareTag("Player") && !overlap.isTrigger)
                {
                    isBlocked = true;
                    break;
                }
            }

            if (isBlocked)
            {
                Debug.Log("Cannot place here, space is blocked");
                // Play error sound
                return;
            }
        }

        // --- SUCCESSFUL PLACEMENT ---
        isPlacingMode = false;

        // Unparent and stay in last local world position
        activePreviewObject.transform.SetParent(null);

        // Restore colliders
        if (col != null) col.isTrigger = false;

        // Restore original materials
        Renderer[] renderers = activePreviewObject.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0 && originalMaterials != null)
        {
            renderers[0].materials = originalMaterials;
        }

        // Play particle system if attached
        ParticleSystem ps = activePreviewObject.GetComponentInChildren<ParticleSystem>();
        if (ps != null) ps.Play();

        // Save position to PlayerPrefs for persistence
        SavePlacedElement(activePreviewObject.transform.position, activePreviewObject.transform.rotation);

        activePreviewObject = null;
        
        // Re-enable canvas if still in range
        if (isPlayerInRange && standCanvas != null) standCanvas.SetActive(true);
    }

    // --- Persistence System ---
    private void SavePlacedElement(Vector3 pos, Quaternion rot)
    {
        int count = PlayerPrefs.GetInt("StandItemsCount_" + elementID, 0);
        
        PlayerPrefs.SetFloat(elementID + "_Item_" + count + "_X", pos.x);
        PlayerPrefs.SetFloat(elementID + "_Item_" + count + "_Y", pos.y);
        PlayerPrefs.SetFloat(elementID + "_Item_" + count + "_Z", pos.z);
        
        PlayerPrefs.SetFloat(elementID + "_Item_" + count + "_RotY", rot.eulerAngles.y);

        PlayerPrefs.SetInt("StandItemsCount_" + elementID, count + 1);
        PlayerPrefs.Save();
    }

    private void RestorePlacedElements()
    {
        if (elementPrefab == null) return;

        int count = PlayerPrefs.GetInt("StandItemsCount_" + elementID, 0);
        for(int i = 0; i < count; i++)
        {
            float x = PlayerPrefs.GetFloat(elementID + "_Item_" + i + "_X");
            float y = PlayerPrefs.GetFloat(elementID + "_Item_" + i + "_Y");
            float z = PlayerPrefs.GetFloat(elementID + "_Item_" + i + "_Z");
            float rotY = PlayerPrefs.GetFloat(elementID + "_Item_" + i + "_RotY");

            Vector3 pos = new Vector3(x,y,z);
            Quaternion rot = Quaternion.Euler(0, rotY, 0);

            Instantiate(elementPrefab, pos, rot);
        }
    }
}
