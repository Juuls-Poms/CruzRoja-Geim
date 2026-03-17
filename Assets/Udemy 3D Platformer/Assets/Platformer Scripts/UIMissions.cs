using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class UIMissions : MonoBehaviour
{
    public static UIMissions instance;

    [Header("UI Text")]
    public TMP_Text dirtText;
    public TMP_Text platformText;
    public TMP_Text riverText;

    [Header("Stars/Checkmarks")]
    public GameObject dirtStar;
    public GameObject platformStar;
    public GameObject riverStar;

    [Header("Fill References")]
    public Image fillDirt;
    public Image fillPlatform;
    public Image fillRiver;

    [Header("Coin Reward")]
    public MonedaManager monedaManager; // Assign in Inspector (optional, falls back to Instancia)
    public int coinsPerMission = 200;

    private int totalDirt;
    private int dirtLeft;
    private int totalPlatforms;
    private int platformsLeft;
    private bool riverCompleted;

    private void Awake()
    {
        // Scene-local: always point to the instance in the current scene.
        // No DontDestroyOnLoad — each scene keeps its own UIMissions UI.
        instance = this;
    }

    private void Start()
    {
        // Hide all stars first (ensures they start inactive for new scenes)
        if (dirtStar != null) dirtStar.SetActive(false);
        if (platformStar != null) platformStar.SetActive(false);
        if (riverStar != null) riverStar.SetActive(false);

        InitializeLevel();
        LoadProgress();
        UpdateUI();
    }


    private void Update()
    {
        if (!riverCompleted)
        {
            RiverComplete river = FindObjectOfType<RiverComplete>();
            if (river != null && river.isCompleted)
            {
                OnRiverFound();
            }
        }
    }

    private void InitializeLevel()
    {
        // Find everything in scene
        totalDirt = GameObject.FindGameObjectsWithTag("Dirt").Length;
        dirtLeft = totalDirt;

        DryPlatform[] platforms = FindObjectsOfType<DryPlatform>();
        totalPlatforms = 0;
        platformsLeft = 0;
        foreach (var p in platforms)
        {
            if (!p.isCompleted)
            {
                totalPlatforms++;
                platformsLeft++;
            }
        }
        
        // If we found 0 in scene, but we had progress saved, we might need logic here
        // But the user wants it to count from prefabs in scene
    }

    public void OnDirtCleaned()
    {
        dirtLeft--;
        if (dirtLeft <= 0)
        {
            dirtLeft = 0;
            // Activate star only when dirtLeft is 0
        }
        UpdateUI();
    }

    public void OnPlatformCompleted()
    {
        platformsLeft--;
        if (platformsLeft <= 0)
        {
            platformsLeft = 0;
            // Activate star only when platformsLeft is 0
        }
        UpdateUI();
    }

    public void OnRiverFound()
    {
        riverCompleted = true;
        ActivateStar(riverStar, "RiverMissions");
        UpdateUI();
        SaveProgress();
    }

    public static bool IsMissionCompleted(string sceneName, string missionKey)
    {
        return PlayerPrefs.GetInt(missionKey + "_" + sceneName, 0) == 1;
    }

    private string SceneKey(string baseName)
    {
        return baseName + "_" + SceneManager.GetActiveScene().name;
    }

    private void ActivateStar(GameObject star, string prefKey)
    {
        if (star != null && !star.activeSelf)
        {
            star.SetActive(true);
            StartCoroutine(FadeInStar(star));
            
            // Award coins on first completion of each mission
            if (PlayerPrefs.GetInt(SceneKey(prefKey), 0) == 0)
            {
                MonedaManager mgr = monedaManager != null ? monedaManager : MonedaManager.Instancia;
                if (mgr != null)
                    mgr.AñadirMonedas(coinsPerMission);
                else
                {
                    int c = PlayerPrefs.GetInt("MIS_MONEDAS", 0);
                    PlayerPrefs.SetInt("MIS_MONEDAS", c + coinsPerMission);
                    PlayerPrefs.Save();
                }
            }
        }
        
        PlayerPrefs.SetInt(SceneKey(prefKey), 1);
        PlayerPrefs.Save();
    }

    private IEnumerator FadeInStar(GameObject star)
    {
        CanvasGroup cg = star.GetComponent<CanvasGroup>();
        if (cg == null) cg = star.AddComponent<CanvasGroup>();
        
        float elapsed = 0f;
        float duration = 0.5f;
        cg.alpha = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }
        cg.alpha = 1f;
    }

    private void UpdateUI()
    {
        if (dirtText != null) dirtText.text = (totalDirt - dirtLeft) + " / " + totalDirt;
        if (platformText != null) platformText.text = (totalPlatforms - platformsLeft) + " / " + totalPlatforms;
        if (riverText != null) riverText.text = riverCompleted ? "1 / 1" : "0 / 1";

        // Update Fill amounts
        if (totalDirt > 0 && fillDirt != null)
        {
            float targetFill = (float)(totalDirt - dirtLeft) / totalDirt;
            fillDirt.fillAmount = Mathf.Lerp(fillDirt.fillAmount, targetFill, Time.deltaTime * 5f);
            fillDirt.color = Color.Lerp(fillDirt.color, targetFill >= 1f ? Color.yellow : Color.white, Time.deltaTime * 5f);
        }
        if (totalPlatforms > 0 && fillPlatform != null)
        {
            float targetFill = (float)(totalPlatforms - platformsLeft) / totalPlatforms;
            fillPlatform.fillAmount = Mathf.Lerp(fillPlatform.fillAmount, targetFill, Time.deltaTime * 5f);
            fillPlatform.color = Color.Lerp(fillPlatform.color, targetFill >= 1f ? Color.yellow : Color.white, Time.deltaTime * 5f);
        }
        if (fillRiver != null)
        {
            float targetFill = riverCompleted ? 1f : 0f;
            fillRiver.fillAmount = Mathf.Lerp(fillRiver.fillAmount, targetFill, Time.deltaTime * 5f);
            fillRiver.color = Color.Lerp(fillRiver.color, targetFill >= 1f ? Color.yellow : Color.white, Time.deltaTime * 5f);
        }

        // Logic for stars - ONLY when completed
        if (dirtLeft == 0 && totalDirt > 0) ActivateStar(dirtStar, "DirtMissions");
        if (platformsLeft == 0 && totalPlatforms > 0) ActivateStar(platformStar, "PlatformMissions");
        if (riverCompleted) ActivateStar(riverStar, "RiverMissions");
    }

    private void SaveProgress()
    {
        // Persistence logic for completion
        // PlayerPrefs.Save() is called in ActivateStar
    }

    private void LoadProgress()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (PlayerPrefs.GetInt(SceneKey("DirtMissions"), 0) == 1 && dirtStar != null) dirtStar.SetActive(true);
        if (PlayerPrefs.GetInt(SceneKey("PlatformMissions"), 0) == 1 && platformStar != null) platformStar.SetActive(true);
        if (PlayerPrefs.GetInt(SceneKey("RiverMissions"), 0) == 1)
        {
            riverCompleted = true;
            if (riverStar != null) riverStar.SetActive(true);
        }
    }
}
