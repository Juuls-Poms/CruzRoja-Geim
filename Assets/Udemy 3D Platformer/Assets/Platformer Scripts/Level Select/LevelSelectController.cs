using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelSelectController : MonoBehaviour
{
    public static LevelSelectController instance;

    private void Awake()
    {
        instance = this;
    }

    public GameObject levelInfoBox;
    public TMP_Text levelText, actionText;

    private Vector3 originalScale;
    private Coroutine showHideCoroutine;

    private void Start()
    {
        AudioManager.instance.PlayMusic(1);
        if (levelInfoBox != null)
        {
            originalScale = levelInfoBox.transform.localScale;
            levelInfoBox.transform.localScale = Vector3.zero;
            levelInfoBox.SetActive(false);
        }
    }

    public void ShowLevelInfoBox()
    {
        if (levelInfoBox == null) return;
        if (showHideCoroutine != null) StopCoroutine(showHideCoroutine);
        levelInfoBox.SetActive(true);
        showHideCoroutine = StartCoroutine(ScaleBox(Vector3.zero, originalScale, 0.3f));
    }

    public void HideLevelInfoBox()
    {
        if (levelInfoBox == null) return;
        if (showHideCoroutine != null) StopCoroutine(showHideCoroutine);
        showHideCoroutine = StartCoroutine(ScaleAndDeactivate(originalScale, Vector3.zero, 0.3f));
    }

    private IEnumerator ScaleBox(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            levelInfoBox.transform.localScale = Vector3.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        levelInfoBox.transform.localScale = to;
    }

    private IEnumerator ScaleAndDeactivate(Vector3 from, Vector3 to, float duration)
    {
        yield return StartCoroutine(ScaleBox(from, to, duration));
        levelInfoBox.SetActive(false);
    }
}
