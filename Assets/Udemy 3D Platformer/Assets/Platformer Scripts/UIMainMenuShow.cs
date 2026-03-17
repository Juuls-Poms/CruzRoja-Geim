using System.Collections;
using UnityEngine;

public class UIMainMenuShow : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform panelContent; // Changed to RectTransform for scaling

    [Header("Animation Settings")]
    public float animationDuration = 0.5f;
    
    private GameObject activePlayer;
    private bool isPanelOpen = false;
    private Coroutine scalingCoroutine;

    private void Start()
    {
        if (panelContent != null)
        {
            panelContent.gameObject.SetActive(false);
            panelContent.localScale = new Vector3(1, 0, 1); // Start at Y=0
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            activePlayer = other.gameObject;
            OpenPanel();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.gameObject == activePlayer)
        {
            activePlayer = null;
            QuitPanel();
        }
    }

    public void OpenPanel()
    {
        if (isPanelOpen) return;
        isPanelOpen = true;

        if (panelContent != null) panelContent.gameObject.SetActive(true);

        if (scalingCoroutine != null) StopCoroutine(scalingCoroutine);
        scalingCoroutine = StartCoroutine(ScaleY(0f, 1f));
    }

    public void QuitPanel()
    {
        if (!isPanelOpen) return;
        isPanelOpen = false;

        if (scalingCoroutine != null) StopCoroutine(scalingCoroutine);
        scalingCoroutine = StartCoroutine(ScaleY(1f, 0f, () => {
            if (panelContent != null) panelContent.gameObject.SetActive(false);
        }));
    }

    private IEnumerator ScaleY(float from, float to, System.Action onComplete = null)
    {
        if (panelContent == null) yield break;

        float elapsed = 0f;
        Vector3 currentScale = panelContent.localScale;
        currentScale.y = from;
        panelContent.localScale = currentScale;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;
            
            // Smooth interpolation
            float y = Mathf.SmoothStep(from, to, t);
            
            currentScale.y = y;
            panelContent.localScale = currentScale;
            yield return null;
        }

        currentScale.y = to;
        panelContent.localScale = currentScale;
        onComplete?.Invoke();
    }
}
