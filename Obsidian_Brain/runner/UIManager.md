# UIManager (Runner)

## 1. Planeacion
Este script gestiona la interfaz de usuario (UI) durante el modo de juego 'Runner'. Controla la visualización de elementos como botones, contadores de diamantes y la pantalla de resultados finales. Facilita la navegación del jugador entre la carrera, la tienda de personajes y la aldea principal.

## 2. Algoritmo
    *   **Resultados (GameOver)**: Se activa automáticamente cuando el jugador pierde, mostrando el resumen de lo logrado en esa partida específica.
3.  **Puente de navegación**: Implementa las funciones de los botones para que el usuario pueda reiniciar la carrera, ir a comprar nuevos personajes o regresar a la aldea para continuar su aventura en el modo plataforma.

## 3. Pseudocodigo
```pseint
Proceso UIManager
    Definir PantallaInicio, PantallaGameOver
    Definir TextoMonedas, TextoDistancia

    Al Iniciar:
        MostrarRecordsActualesEnMenu()
    Fin Al Iniciar

    Cada Frame (Update):
        ActualizarTextosEnPantalla(MonedasDeEstaPartida, DistanciaRecorrida)
    Fin Cada Frame

    Funcion AlPresionarBotonJugar()
        QuitarMenuInicio()
        AvisarAlJuegoQueComience()
    Fin Funcion

    Funcion AlPerderPartida()
        MostrarMenuResultados()
        PonerLabelsConPuntajeFinal()
    Fin Funcion
FinProceso
```

## 4. Codigo
```csharp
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

    private void ActualizarGameOver()
    {
        panelMenuGameOver.SetActive(true);
        puntajeGameOverTMP.text = GameManager.Instancia.Puntaje.ToString();
        diamantesGameOverTMP.text = GameManager.Instancia.MonedasObtenidasEnEsteNivel.ToString();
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
    
    private void OnEnable() { GameManager.EventoCambioDeEstado += RespuestaCambioEstado; }
    private void OnDisable() { GameManager.EventoCambioDeEstado -= RespuestaCambioEstado; }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Pantalla de Inicio"] --> B["Boton Jugar"]
    B --> C["Ocultar UI de inicio y empezar carrera"]
    C --> D["HUD: Mostrar diamantes y distancia en vivo"]
    D --> E{"¿El jugador perdió?"}
    E -- "Sí" --> F["Mostrar pantalla de GameOver"]
    F --> G["Mostrar estadísticas finales y botones de salida"]
```

## 6. Hipervinculos
- [[GameManager]]
- [[MonedaManager]]
- [[SoundManager]]
- [[PersonajeManager]]
