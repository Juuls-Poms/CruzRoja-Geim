using UnityEngine;

/// <summary>
/// A utility script to delete all PlayerPrefs for testing purposes.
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
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("<b>DeletePrefs:</b> All PlayerPrefs have been deleted.");
    }
}
