using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays mission progress for a specific level.
/// Shows 3 mission images (dirt, platforms, river) and reacts to UIMissions data.
/// When the river mission is complete, fades out, plays "BuildingBuilt" animation, then fades back in.
/// </summary>
public class UILevelProgress : MonoBehaviour
{
    [Header("Mission Images")]
    public Image dirtMissionImage;
    public Image platformMissionImage;
    public Image riverMissionImage;

    [Header("UI")]
    public Canvas levelCanvas;

    [Header("Animation")]
    public Animator buildingAnimator;   // Animator with "BuildingBuilt" trigger
    public Animator playerAnimator;     // Player Animator with "LevelPassed" trigger
    [Header("House Visualization")]
    public Animator houseAnimator;
    public string houseProgressAnim = "CASA PROCESO";
    public string houseCompleteAnim = "CASA CONSTRUIDA";

    private bool isPlayerInside = false;
    private bool riverEventTriggered = false;

    private void Start()
    {
        if (levelCanvas != null)
        {
            levelCanvas.gameObject.SetActive(false);
        }
        isPlayerInside = false;
        UpdateMissionImages();
    }

    private void OnEnable()
    {
        riverEventTriggered = false;
        if (levelCanvas != null)
        {
            levelCanvas.gameObject.SetActive(false);
        }
        isPlayerInside = false;
        UpdateMissionImages();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!enabled) return;
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            if (levelCanvas != null) levelCanvas.gameObject.SetActive(true);

            // Play house process animation when panel appears
            if (houseAnimator != null)
            {
                houseAnimator.Play(houseProgressAnim);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        // If we are enabled but haven't detected the player yet (e.g. just purchased), 
        // this will catch the player who is already standing here.
        if (!enabled || isPlayerInside) return;
        
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            if (levelCanvas != null) levelCanvas.gameObject.SetActive(true);

            if (houseAnimator != null) houseAnimator.Play(houseProgressAnim);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!enabled) return;
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            if (levelCanvas != null) levelCanvas.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        UpdateMissionImages();

        if (!riverEventTriggered)
        {
            string targetLevel = string.IsNullOrEmpty(levelToLoad) ? UnityEngine.SceneManagement.SceneManager.GetActiveScene().name : levelToLoad;
            if (UIMissions.IsMissionCompleted(targetLevel, "RiverMissions"))
            {
                riverEventTriggered = true;
                StartCoroutine(RiverCompleteRoutine());
            }
        }
    }

    private void UpdateMissionImages()
    {
        string targetLevel = string.IsNullOrEmpty(levelToLoad) ? UnityEngine.SceneManagement.SceneManager.GetActiveScene().name : levelToLoad;

        bool dirtDone = UIMissions.IsMissionCompleted(targetLevel, "DirtMissions");
        bool platDone = UIMissions.IsMissionCompleted(targetLevel, "PlatformMissions");
        bool riverDone = UIMissions.IsMissionCompleted(targetLevel, "RiverMissions");

        SetMissionColor(dirtMissionImage, dirtDone);
        SetMissionColor(platformMissionImage, platDone);
        SetMissionColor(riverMissionImage, riverDone);

        // If any mission is completed, play "Constructed" animation
        if (houseAnimator != null && (dirtDone || platDone || riverDone))
        {
            houseAnimator.Play(houseCompleteAnim);
        }
    }

    private void SetMissionColor(Image img, bool completed)
    {
        if (img != null)
        {
            img.color = completed ? Color.white : Color.black;
        }
    }

    private IEnumerator RiverCompleteRoutine()
    {
        if (levelCanvas != null)
        {
            levelCanvas.gameObject.SetActive(false);
        }

        // Play animations
        if (buildingAnimator != null)
            buildingAnimator.SetTrigger("BuildingBuilt");

        if (playerAnimator != null)
            playerAnimator.SetTrigger("LevelPassed");

        yield return new WaitForSeconds(1f);

        // Show back only if the player is still standing here
        if (levelCanvas != null && isPlayerInside)
        {
            levelCanvas.gameObject.SetActive(true);
        }
    }

    [Header("Level Loading")]
    public string levelToLoad;

    public void PlayLevel()
    {
        if (!string.IsNullOrEmpty(levelToLoad))
        {
            // Save player position for return
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                PlayerPrefs.SetFloat(sceneName + "_Return_X", player.transform.position.x);
                PlayerPrefs.SetFloat(sceneName + "_Return_Y", player.transform.position.y);
                PlayerPrefs.SetFloat(sceneName + "_Return_Z", player.transform.position.z);
                PlayerPrefs.SetInt(sceneName + "_HasReturnPos", 1);
                PlayerPrefs.Save();
            }

            UnityEngine.SceneManagement.SceneManager.LoadScene(levelToLoad);
        }
    }
}
