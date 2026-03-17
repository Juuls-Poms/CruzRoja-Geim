# GameManager

## 1. Planeacion
Este script es el "cerebro" del modo Runner. Se encarga de vigilar todo lo que sucede: desde qué personaje seleccionaste, hasta qué tan lejos has llegado y cuántos diamantes has recogido en el camino. También es el responsable de decidir cuándo el juego comienza y cuándo termina (Game Over), guardando tus récords más altos en la memoria del dispositivo para que puedas superarte en la siguiente partida.

## 2. Algoritmo
1.  **Preparación inicial**: Al encenderse, el script activa el personaje que elegiste en la tienda y carga tus récords anteriores para tenerlos listos.
2.  **Ciclo de juego**: Mientras el jugador corre, el script calcula la distancia recorrida y gestiona los multiplicadores de puntaje si se recogen objetos especiales.
3.  **Control de estados**: Administra los momentos clave (Inicio, Jugando, GameOver) y notifica a los demás sistemas (como la cámara o el sonido) para que reaccionen adecuadamente.
4.  **Persistencia de datos**: Cuando la partida termina, el script compara el puntaje obtenido con el récord histórico. Si se superó la marca, guarda el nuevo récord junto con los diamantes recolectados y el progreso de las misiones de rescate.

## 3. Pseudocodigo
```pseint
Proceso GameManager
    Definir EstadoActual, PuntajeTotal, Multiplicador <- 1
    Definir PerrosRescatados, MigrantesAyudados

    Al Iniciar:
        ActivarPersonajeElegido()
        CargarMejoresRecords()
    Fin Al Iniciar

    Cada Frame (Update):
        Si EstadoActual = "Jugando" Entonces
            PuntajeTotal <- PuntajeTotal + (Velocidad * Tiempo * Multiplicador)
        FinSi
    Fin Cada Frame

    Funcion CambiarEstado(nuevoEstado)
        EstadoActual <- nuevoEstado
        Si nuevoEstado = "GameOver" Entonces
            ActualizarRecordsYGuardarMonedas()
            EnfocarCamaraHaciaFinal()
        FinSi
    Fin Funcion

    Funcion ObtenerItem(Tipo)
        Si Tipo = "Perro" Entonces PerrosRescatados + 1
        Si Tipo = "Migrante" Entonces MigrantesAyudados + 1
    Fin Funcion
FinProceso
```

## 4. Codigo
```csharp
using System;
using System.Collections;
using UnityEngine;

public enum EstadosDelJuego
{
    Inicio,
    Jugando,
    GameOver
}

public class GameManager : Singleton<GameManager>
{
    public static event Action EventoImanFinalizado;
    public static event Action<EstadosDelJuego> EventoCambioDeEstado;

    [Header("Personajes")] 
    [SerializeField] private GameObject[] personajes;
    
    [Header("Config")]
    [SerializeField] private int velocidadMundo = 5;

    public int MejorPuntaje => PlayerPrefs.GetInt(MEJOR_PUNTAJE_KEY);
    public int Puntaje => (int) distanciaRecorrida; 
    public float ValorMultiplicador { get; set; }
    public EstadosDelJuego EstadoActual { get; set; }
    public int MonedasObtenidasEnEsteNivel { get; set; }

    [Header("Runner Missions & Camera")]
    public int DogsRescuedThisRun { get; private set; }
    public int MigrantsHelpedThisRun { get; private set; }
    public Transform gameOverCameraTarget; 
    
    public Transform PersonajeActivo { get; private set; }
    
    private string MEJOR_PUNTAJE_KEY = "MI_MEJOR_PUNTAJE";
    private int mejorPuntajeCheck;
    private float distanciaRecorrida;

    protected override void Awake()
    {
        base.Awake();
        ActivarPersonajeSeleccionado();
    }

    private void Start()
    {
        ValorMultiplicador = 1f;
        mejorPuntajeCheck = MejorPuntaje;
    }

    private void Update()
    {
        if (EstadoActual != EstadosDelJuego.Jugando) return;
        distanciaRecorrida += Time.deltaTime * velocidadMundo * ValorMultiplicador;
    }

    public void CambiarEstado(EstadosDelJuego nuevoEstado)
    {
        if (EstadoActual != nuevoEstado)
        {
            EstadoActual = nuevoEstado;
            EventoCambioDeEstado?.Invoke(EstadoActual);
            
            if (nuevoEstado == EstadosDelJuego.GameOver && gameOverCameraTarget != null)
            {
                CameraController cam = FindObjectOfType<CameraController>();
                if (cam != null) cam.SetTarget(gameOverCameraTarget);
            }
        }
    }

    private void ActivarPersonajeSeleccionado()
    {
        foreach (var p in personajes) p.SetActive(false);
        PersonajeActivo = personajes[PersonajeManager.Instancia.PersonajeSeleccionadoIndex].transform;
        PersonajeActivo.gameObject.SetActive(true);
    }
    
    private void ActualizarMejorPuntaje()
    {
        if (Puntaje > mejorPuntajeCheck) PlayerPrefs.SetInt(MEJOR_PUNTAJE_KEY, Puntaje);
        
        float maxDist = PlayerPrefs.GetFloat("Runner_MaxDistance", 0f);
        if (distanciaRecorrida > maxDist) PlayerPrefs.SetFloat("Runner_MaxDistance", distanciaRecorrida);
    }

    private void RespuestaEventoCambioEstado(EstadosDelJuego nuevoEstado)
    {
        if (nuevoEstado == EstadosDelJuego.GameOver)
        {
            ActualizarMejorPuntaje();
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins", 0) + MonedasObtenidasEnEsteNivel);

            if (DogsRescuedThisRun > PlayerPrefs.GetInt("Runner_MaxDogs", 0))
                PlayerPrefs.SetInt("Runner_MaxDogs", DogsRescuedThisRun);

            if (MigrantsHelpedThisRun > PlayerPrefs.GetInt("Runner_MaxMigrants", 0))
                PlayerPrefs.SetInt("Runner_MaxMigrants", MigrantsHelpedThisRun);

            PlayerPrefs.Save();
        }
    }

    public void AddCollectible(RunnerCollectible.CollectibleType type, int amount)
    {
        if (type == RunnerCollectible.CollectibleType.Dog) DogsRescuedThisRun += amount;
        else if (type == RunnerCollectible.CollectibleType.Migrant) MigrantsHelpedThisRun += amount;
    }
    
    private void OnEnable() { EventoCambioDeEstado += RespuestaEventoCambioEstado; }
    private void OnDisable() { EventoCambioDeEstado -= RespuestaEventoCambioEstado; }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del Juego"] --> B["Cargar personaje seleccionado"]
    B --> C{"¿Estado == Jugando?"}
    C -- "Sí" --> D["Aumentar distancia y puntaje"]
    C -- "No" --> E["Esperar interacción del usuario"]
    D --> F{"¿Chocó contra obstáculo?"}
    F -- "Sí" --> G["Cambiar estado a GameOver"]
    G --> H["Comparar puntaje con récord histórico"]
    H --> I["Guardar diamantes y récords en la memoria"]
    I --> J["Mostrar pantalla de resultados"]
```

## 6. Hipervinculos
- [[Singleton]]
- [[PersonajeManager]]
- [[PotenciadorIman]]
- [[CameraController]]
- [[RunnerCollectible]]
