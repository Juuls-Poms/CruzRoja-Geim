using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class UIMainMenu : MonoBehaviour
{
    [Header("Menu Tracking")]
    [Tooltip("If true, this menu will only show once per application run.")]
    public bool showOnlyOncePerGame = true;

    [Header("Village Transition")]
    public PlayableDirector mainDirector;
    public PlayableAsset goToVillageAsset;
    public Transform villageSpawnPoint;

    [Header("Delayed Activation")]
    [Tooltip("This script/component will be enabled 2 seconds after the menu appears.")]
    public MonoBehaviour scriptToActivate;

    private static bool hasShownMainMenu = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        hasShownMainMenu = false;
    }

    private void Awake()
    {
        if (showOnlyOncePerGame)
        {
            if (hasShownMainMenu)
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void Start()
    {
        if (showOnlyOncePerGame)
        {
            hasShownMainMenu = true;
        }

        // Disable PlayerController while the Main Menu is active
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = false;
        }

        // Keep the scriptToActivate disabled until GoToVillage is pressed
        if (scriptToActivate != null)
            scriptToActivate.enabled = false;
    }

    /// <summary>
    /// Called by the "Village" UI Button.
    /// </summary>
    public void GoToVillage()
    {
        StartCoroutine(ActivateScriptAfterDelay());
        StartCoroutine(VillageTransitionRoutine());
    }

    private IEnumerator ActivateScriptAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        if (scriptToActivate != null)
            scriptToActivate.enabled = true;
    }

    /// <summary>
    /// Called by the "Quit Game" UI Button.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private IEnumerator VillageTransitionRoutine()
    {
        // 1. Swap the asset on the director and play it
        if (mainDirector != null && goToVillageAsset != null)
        {
            mainDirector.playableAsset = goToVillageAsset;
            mainDirector.Play();
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        CameraController cam = FindObjectOfType<CameraController>();

        // 2. Set the persistent spawn position for when returning to this scene
        if (villageSpawnPoint != null)
        {
            PlayerPrefs.SetFloat("VillageSpawn_X", villageSpawnPoint.position.x);
            PlayerPrefs.SetFloat("VillageSpawn_Y", villageSpawnPoint.position.y);
            PlayerPrefs.SetFloat("VillageSpawn_Z", villageSpawnPoint.position.z);
            PlayerPrefs.SetInt("UseVillageSpawn", 1);
            PlayerPrefs.Save();
            
            if (player != null)
            {
                if (player.charCon != null) player.charCon.enabled = false;
                
                Vector3 startPos = player.transform.position;
                Quaternion startRot = player.transform.rotation;
                
                float elapsed = 0f;
                float duration = 3f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                    
                    player.transform.position = Vector3.Lerp(startPos, villageSpawnPoint.position, t);
                    player.transform.rotation = Quaternion.Slerp(startRot, villageSpawnPoint.rotation, t);
                    
                    if(cam != null) cam.SnapToTarget();
                    
                    yield return null;
                }

                player.transform.position = villageSpawnPoint.position;
                player.transform.rotation = villageSpawnPoint.rotation;

                if (player.charCon != null) player.charCon.enabled = true;
                player.enabled = true; // Activa el player controller solo cuando termine de moverse
            }
            else
            {
                yield return new WaitForSeconds(3f);
            }
        }
        else
        {
            yield return new WaitForSeconds(3f);
        }

        // 4. Deactivate timeline and this menu
        if (mainDirector != null)
        {
            mainDirector.gameObject.SetActive(false);
        }
        
        gameObject.SetActive(false);
    }
}
