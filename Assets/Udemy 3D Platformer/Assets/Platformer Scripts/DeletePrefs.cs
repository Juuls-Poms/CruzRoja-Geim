using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A utility script to delete all PlayerPrefs and completely reset the scene.
/// Attach to an object and use the context menu or call DeleteAllPrefs().
/// </summary>
public class DeletePrefs : MonoBehaviour
{
    [Header("Testing")]
    public bool deleteOnStart = false;

    private void Start()
    {
        if (deleteOnStart)
        {
            DeleteAllPrefs();
        }
    }

    [ContextMenu("Delete All PlayerPrefs")]
    public void DeleteAllPrefs()
    {
        // 1. Delete everything from disk
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("<b>DeletePrefs:</b> PlayerPrefs borrados. Reiniciando escena...");

        // 2. Reset statics and time so the intro plays normally on reload
        UIMainMenu.ResetMenu();
        Time.timeScale = 1f;

        // 3. Reload the current scene completely.
        //    This resets ALL GameObjects (buildings, obstacles, UI) back to
        //    their original Scene state, so nothing "bought" persists visually.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
