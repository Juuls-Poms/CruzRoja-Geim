using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UISign : MonoBehaviour
{
    [Header("UI References")]
    public GameObject signCanvas;
    public RectTransform panelContent;
    public Button quitButton;
    public Button donateButton;

    [Header("Animation Settings")]
    public float animationDuration = 0.5f;

    private bool isPlayerInRange = false;
    private bool isPanelOpen = false;
    private Coroutine scalingCoroutine;

    private void Start()
    {
        if (signCanvas != null)
        {
            signCanvas.SetActive(false);
        }

        if (panelContent != null)
        {
            panelContent.localScale = Vector3.zero;
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitPanel);
        }

        if (donateButton != null)
        {
            donateButton.onClick.AddListener(DonateIRL);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isPanelOpen)
        {
            isPlayerInRange = true;
            OpenPanel();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && isPanelOpen)
        {
            isPlayerInRange = false;
            QuitPanel();
        }
    }

    public void OpenPanel()
    {
        if (isPanelOpen) return;
        isPanelOpen = true;

        if (signCanvas != null)
        {
            signCanvas.SetActive(true);
        }

        if (scalingCoroutine != null) StopCoroutine(scalingCoroutine);
        scalingCoroutine = StartCoroutine(ScalePanel(Vector3.zero, Vector3.one));
    }

    public void QuitPanel()
    {
        if (!isPanelOpen) return;
        isPanelOpen = false;

        if (scalingCoroutine != null) StopCoroutine(scalingCoroutine);
        scalingCoroutine = StartCoroutine(ScalePanel(Vector3.one, Vector3.zero, () => {
            if (signCanvas != null) signCanvas.SetActive(false);
        }));
    }

    public void DonateIRL()
    {
        Application.OpenURL("https://donar.cruzrojabogota.org.co/");
    }

    private IEnumerator ScalePanel(Vector3 from, Vector3 to, System.Action onComplete = null)
    {
        if (panelContent == null) yield break;

        float elapsed = 0f;
        panelContent.localScale = from;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;
            
            // Using a simple ease out elastic-ish bounce for the "wow" factor
            float bounce = 0f;
            if (to == Vector3.one)
            {
                // Ease out back/bounce
                bounce = 1f - Mathf.Pow(1f - t, 3f);
            }
            else
            {
                // Simple ease in
                bounce = t * t;
            }

            panelContent.localScale = Vector3.Lerp(from, to, bounce);
            yield return null;
        }

        panelContent.localScale = to;
        onComplete?.Invoke();
    }
}
