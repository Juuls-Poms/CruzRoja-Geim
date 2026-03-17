using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Paneles")] 
    [SerializeField] private GameObject panelMenuInicio;
    [SerializeField] private GameObject panelMenuGameOver;

    [Header("Scenes")]
    [SerializeField] private string villageSceneName = "Village";
    
    [Header("Textos")] 
    [SerializeField] private TextMeshProUGUI diamantesObtenidosTMP;
    [SerializeField] private TextMeshProUGUI diamantesTotalesTMP;
    [SerializeField] private TextMeshProUGUI diamantesGameOverTMP;
    [SerializeField] private TextMeshProUGUI puntajeTMP;
    [SerializeField] private TextMeshProUGUI mejorPuntajeTMP;
    [SerializeField] private TextMeshProUGUI puntajeGameOverTMP;

    private void Start()
    {
        // Always show the start menu panel when the scene loads
        if (panelMenuInicio != null) panelMenuInicio.SetActive(true);
        if (panelMenuGameOver != null) panelMenuGameOver.SetActive(false);
        ActualizarMenu();
    }

    private void Update()
    {
        diamantesObtenidosTMP.text = GameManager.Instancia.MonedasObtenidasEnEsteNivel.ToString();
        puntajeTMP.text = GameManager.Instancia.Puntaje.ToString();
    }

    public void TiendaPersonajes()
    {
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
        SceneManager.LoadScene("TiendaPersonaje");
    }
    
    private void ActualizarMenu()
    {
        diamantesTotalesTMP.text = MonedaManager.Instancia.MonedasTotales.ToString();
        mejorPuntajeTMP.text = GameManager.Instancia.MejorPuntaje.ToString();
    }

    private IEnumerator MostrarGameOverConDelay()
    {
        // 2 second delay before showing game over
        yield return new WaitForSeconds(2f);

        panelMenuGameOver.SetActive(true);
        puntajeGameOverTMP.text = GameManager.Instancia.Puntaje.ToString();
        diamantesGameOverTMP.text = GameManager.Instancia.MonedasObtenidasEnEsteNivel.ToString();

        // Get/Add a CanvasGroup for fading
        CanvasGroup cg = panelMenuGameOver.GetComponent<CanvasGroup>();
        if (cg == null) cg = panelMenuGameOver.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        // Bounce fade: ease from 0 to 1 in 1 second using a sine-based bounce
        float elapsed = 0f;
        float duration = 1f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Bounce easing: overshoot then settle
            float bounce = 1f - Mathf.Cos(t * Mathf.PI * 2.5f) * (1f - t);
            cg.alpha = Mathf.Clamp01(bounce);
            yield return null;
        }
        cg.alpha = 1f;
    }
    
    private void ActualizarGameOver()
    {
        StartCoroutine(MostrarGameOverConDelay());
    }
    
    public void Jugar()
    {
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
        panelMenuInicio.SetActive(false);
        GameManager.Instancia.CambiarEstado(EstadosDelJuego.Jugando);
    }

    public void Reintentar()
    {
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToVillage()
    {
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
        SceneManager.LoadScene(villageSceneName);
    }

    private void RespuestaCambioEstado(EstadosDelJuego nuevoEstado)
    {
        if (nuevoEstado == EstadosDelJuego.GameOver)
        {
            ActualizarGameOver();
        }
    }
    
    private void OnEnable()
    {
        GameManager.EventoCambioDeEstado += RespuestaCambioEstado;
    }

    private void OnDisable()
    {
        GameManager.EventoCambioDeEstado -= RespuestaCambioEstado;
    }
}
