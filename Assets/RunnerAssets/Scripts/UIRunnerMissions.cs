using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 2.5 UI Runner Missions: Tab toggle (smooth fade), interpolated fill amounts, and stars.
/// </summary>
public class UIRunnerMissions : MonoBehaviour
{
    // Removed static target inspector variables as we now read records from PlayerPrefs

    [Header("UI Text References")]
    public TMP_Text textDistance;
    public TMP_Text textDogs;
    public TMP_Text textMigrants;

    [Header("UI Fill References")]
    public Image fillDistance;
    public Image fillDogs;
    public Image fillMigrants;

    [Header("UI Star References (Images for Alpha)")]
    public Image starDistance;
    public Image starDogs;
    public Image starMigrants;

    [Header("Panel Visibility")]
    public GameObject panelGroup;
    public float uiFadeSpeed = 5f;
    private bool showPanel = false;

    [Header("Coin Reward")]
    public MonedaManager monedaManager; // Assign in Inspector (optional, falls back to Instancia)
    public int coinsPerMission = 100;

    // Internal targets for interpolation
    private float tFillDist, tFillDogs, tFillMigrants;
    private float cFillDist, cFillDogs, cFillMigrants;

    private float tStarDist, tStarDogs, tStarMigrants;
    private float cStarDist, cStarDogs, cStarMigrants;

    private void Start()
    {
        // 2.5 Fix: Prevent the mission panel from blocking clicks/raycasts to buttons behind it
        if (panelGroup != null)
        {
            CanvasGroup cg = panelGroup.GetComponent<CanvasGroup>();
            if (cg == null) cg = panelGroup.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;
        }

        // Ensure stars start hidden
        SetImageAlpha(starDistance, 0f);
        SetImageAlpha(starDogs, 0f);
        SetImageAlpha(starMigrants, 0f);
    }

    private void OnEnable()
    {
        // Not strictly needed anymore since we calculate in Update, but good for first frame
        CalculateTargets();
    }

    private void Update()
    {
        CalculateTargets(); // Update values continuously without buttons

        // Interpolate Fills
        cFillDist = Mathf.MoveTowards(cFillDist, tFillDist, Time.deltaTime);
        cFillDogs = Mathf.MoveTowards(cFillDogs, tFillDogs, Time.deltaTime);
        cFillMigrants = Mathf.MoveTowards(cFillMigrants, tFillMigrants, Time.deltaTime);

        if (fillDistance != null) fillDistance.fillAmount = cFillDist;
        if (fillDogs != null) fillDogs.fillAmount = cFillDogs;
        if (fillMigrants != null) fillMigrants.fillAmount = cFillMigrants;

        // Smoothly color fills yellow when completed
        LerpFillColor(fillDistance, cFillDist);
        LerpFillColor(fillDogs, cFillDogs);
        LerpFillColor(fillMigrants, cFillMigrants);

        // Interpolate Stars
        cStarDist = Mathf.MoveTowards(cStarDist, tStarDist, uiFadeSpeed * Time.deltaTime);
        cStarDogs = Mathf.MoveTowards(cStarDogs, tStarDogs, uiFadeSpeed * Time.deltaTime);
        cStarMigrants = Mathf.MoveTowards(cStarMigrants, tStarMigrants, uiFadeSpeed * Time.deltaTime);

        SetImageAlpha(starDistance, cStarDist);
        SetImageAlpha(starDogs, cStarDogs);
        SetImageAlpha(starMigrants, cStarMigrants);
    }

    private void LerpFillColor(Image img, float fillValue)
    {
        if (img == null) return;
        Color targetColor = fillValue >= 1f ? Color.yellow : Color.white;
        img.color = Color.Lerp(img.color, targetColor, uiFadeSpeed * Time.deltaTime);
    }

    private void SetImageAlpha(Image img, float alpha)
    {
        if (img != null)
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }

    private bool awardedDist, awardedDogs, awardedMigrants;

    public void CalculateTargets()
    {
        float currentDist = 0f;
        int currentDogs = 0;
        int currentMigrants = 0;

        if (GameManager.Instancia != null)
        {
            currentDist = GameManager.Instancia.DistanciaRecorrida;
            currentDogs = GameManager.Instancia.DogsRescuedThisRun;
            currentMigrants = GameManager.Instancia.MigrantsHelpedThisRun;
        }

        // Get all-time records
        float recordDist = PlayerPrefs.GetFloat("Runner_MaxDistance", 100f); 
        int recordDogs = PlayerPrefs.GetInt("Runner_MaxDogs", 1);
        int recordMigrants = PlayerPrefs.GetInt("Runner_MaxMigrants", 1);

        // Visual targets for the fill (current record, unless we beat it in this run)
        float targetDist = Mathf.Max(recordDist, currentDist, 1f);
        int targetDogs = Mathf.Max(recordDogs, currentDogs, 1);
        int targetMigrants = Mathf.Max(recordMigrants, currentMigrants, 1);

        // Set Texts: Current Run vs All-Time Record
        if (textDistance != null) textDistance.text = string.Format("{0:0} / {1:0}", currentDist, targetDist);
        if (textDogs != null) textDogs.text = string.Format("{0} / {1}", currentDogs, targetDogs);
        if (textMigrants != null) textMigrants.text = string.Format("{0} / {1}", currentMigrants, targetMigrants);

        // Set Fill Targets
        tFillDist = currentDist / targetDist;
        tFillDogs = (float)currentDogs / targetDogs;
        tFillMigrants = (float)currentMigrants / targetMigrants;

        // Set Star Targets & Give Coins if record beaten this run
        if (currentDist >= recordDist && !awardedDist)
        {
            tStarDist = 1f;
            awardedDist = true;
            AddCoins(100);
        }
        else if (currentDist >= recordDist) tStarDist = 1f;
        else tStarDist = 0f;

        if (currentDogs >= recordDogs && !awardedDogs)
        {
            tStarDogs = 1f;
            awardedDogs = true;
            AddCoins(100);
        }
        else if (currentDogs >= recordDogs) tStarDogs = 1f;
        else tStarDogs = 0f;

        if (currentMigrants >= recordMigrants && !awardedMigrants)
        {
            tStarMigrants = 1f;
            awardedMigrants = true;
            AddCoins(100);
        }
        else if (currentMigrants >= recordMigrants) tStarMigrants = 1f;
        else tStarMigrants = 0f;
    }

    private void AddCoins(int amount)
    {
        MonedaManager mgr = monedaManager != null ? monedaManager : MonedaManager.Instancia;
        if (mgr != null)
            mgr.AñadirMonedas(amount);
        else
        {
            // Fallback if MonedaManager not present in scene
            int c = PlayerPrefs.GetInt("MIS_MONEDAS", 0);
            PlayerPrefs.SetInt("MIS_MONEDAS", c + amount);
            PlayerPrefs.Save();
        }
    }
}

