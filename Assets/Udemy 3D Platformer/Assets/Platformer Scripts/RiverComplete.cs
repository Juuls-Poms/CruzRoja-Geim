using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RiverComplete : MonoBehaviour
{
    [Header("Cameras")]
    public Transform camPos1;
    public Transform camPos2;

    [Header("UI")]
    public GameObject resultsPanel;

    [Header("Scene Transition")]
    public bool changeSceneOnFinish = false;
    public string nextSceneName;

    public bool isCompleted = false;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;
            isCompleted = true; // Set immediately as requested
            StartCoroutine(SequenceRoutine());
        }
    }

    private IEnumerator SequenceRoutine()
    {
        // 1. Lock Player Movement
        if (PlayerController.instance != null)
        {
            PlayerController.instance.stopMoving = true;
            // Optionally clear velocity to completely halt them immediately
            PlayerController.instance.charCon.Move(Vector3.down * PlayerController.instance.gravityScale * Time.deltaTime);
        }

        CameraController cam = FindObjectOfType<CameraController>();
        
        // 2. Move Camera to first transform
        if (cam != null && camPos1 != null)
        {
            cam.endCamPos = camPos1;
        }

        // 3. Wait 4 Seconds
        yield return new WaitForSeconds(4f);

        // 4. Move Camera to second transform
        if (cam != null && camPos2 != null)
        {
            cam.endCamPos = camPos2;
        }

        // 5. Wait 1 Second
        yield return new WaitForSeconds(1f);

        // 6. Output Results Panel
        if (resultsPanel != null)
        {
            resultsPanel.SetActive(true);
            isCompleted = true;

            if (UIMissions.instance != null)
                UIMissions.instance.OnRiverFound();
            
            // Re-enable cursor since we are looking at a UI menu
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Debug.LogWarning("RiverComplete: No Results Panel assigned!");
        }

        if (changeSceneOnFinish && !string.IsNullOrEmpty(nextSceneName))
        {
            yield return new WaitForSeconds(2f); // Wait a bit before changing
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
    }
}
