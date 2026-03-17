using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Component of the Player or a Manager.
/// Checks if a return position was saved for this scene and moves the player there.
/// </summary>
public class PlayerPositionLoader : MonoBehaviour
{
    private void Start()
    {
        RestorePosition();
    }

    private void RestorePosition()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        
        // Check "Go To Village" spawn (from UIMainMenu)
        if (PlayerPrefs.GetInt("UseVillageSpawn", 0) == 1)
        {
            float x = PlayerPrefs.GetFloat("VillageSpawn_X");
            float y = PlayerPrefs.GetFloat("VillageSpawn_Y");
            float z = PlayerPrefs.GetFloat("VillageSpawn_Z");
            
            MovePlayer(new Vector3(x, y, z));
            
            // Consume the spawn point
            PlayerPrefs.SetInt("UseVillageSpawn", 0);
            PlayerPrefs.Save();
            return;
        }

        // Check Scene-specific return pos (from UILevelProgress)
        if (PlayerPrefs.GetInt(sceneName + "_HasReturnPos", 0) == 1)
        {
            float x = PlayerPrefs.GetFloat(sceneName + "_Return_X");
            float y = PlayerPrefs.GetFloat(sceneName + "_Return_Y");
            float z = PlayerPrefs.GetFloat(sceneName + "_Return_Z");

            MovePlayer(new Vector3(x, y, z));
            
            // We can choose to keep it or consume it. Standard practice is to consume it 
            // so it doesn't loop if they die, but user asked for "each time that he enters".
            // Let's keep it for now as per "para después cuando vuelva... cada vez que".
            // Actually, keep it.
        }
    }

    private void MovePlayer(Vector3 pos)
    {
        PlayerController player = GetComponent<PlayerController>();
        if (player == null) player = FindObjectOfType<PlayerController>();

        if (player != null)
        {
            // Move through CharacterController to prevent physics snap back
            if (player.charCon != null)
            {
                player.charCon.enabled = false;
                player.transform.position = pos;
                player.charCon.enabled = true;
            }
            else
            {
                player.transform.position = pos;
            }

            // Sync camera
            CameraController cam = FindObjectOfType<CameraController>();
            if (cam != null) cam.SnapToTarget();
        }
    }
}
