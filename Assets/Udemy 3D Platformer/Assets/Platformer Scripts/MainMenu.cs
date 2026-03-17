using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string firstLevel, levelSelect;

    public GameObject continueButton;

    [Header("Village / Aldea")]
    public Transform villageTarget;
    public CameraController cameraController;

    // Start is called before the first frame update
    void Start()
    {
        if(PlayerPrefs.HasKey("GameStarted"))
        {
            if(PlayerPrefs.GetInt("GameStarted") == 1)
            {
                continueButton.SetActive(true);
            }
        }

        AudioManager.instance.PlayMusic(3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GoToVillage()
    {
        StartCoroutine(VillageRoutine());
    }

    private IEnumerator VillageRoutine()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) yield break;

        // Disable player control while moving
        player.stopMoving = true;

        // Move player to the village target position with a +0.03 Z offset
        if (villageTarget != null)
        {
            Vector3 dest = villageTarget.position;
            dest.z += 0.03f;
            player.charCon.Move(dest - player.transform.position);
        }

        // Play jump animation
        if (player.anim != null)
            player.anim.SetTrigger("Jump");

        // Activate camera follow
        if (cameraController != null)
            cameraController.enabled = true;

        // Wait 2 seconds then give back player control
        yield return new WaitForSeconds(2f);

        player.stopMoving = false;
    }

    public void NewGame()
    {
        PlayerPrefs.DeleteAll();

        PlayerPrefs.SetInt("GameStarted", 1);

        PlayerPrefs.SetString("CurrentLevel", firstLevel);

        SceneManager.LoadScene(firstLevel);
    }

    public void Continue()
    {
        SceneManager.LoadScene(levelSelect);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");

        Application.Quit();
    }
}
