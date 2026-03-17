# LevelManager

## 1. Planeacion
El LevelManager es el "director" de cada nivel. Se encarga de las reglas generales del juego, como contar las monedas recogidas, gestionar el tiempo transcurrido y decidir qué sucede cuando el jugador pierde o gana. Al igual que otros sistemas centrales, este script se adapta automáticamente si el nivel es de plataformas o si es una carrera infinita (runner).

## 2. Algoritmo
1.  **Inicio**: Configura el nivel según el modo detectado y carga los datos acumulados (monedas y cristales) que el jugador tiene guardados en su partida.
2.  **Modo de Plataformas**:
    *   **Control de Tesoros**: Registra cada moneda y cristal que el jugador recoge, actualizando los contadores en pantalla.
    *   **Reaparición (Respawn)**: Si el jugador cae al vacío o pierde toda su salud, el script oscurece la pantalla, pausa el juego y devuelve al personaje al último punto de control seguro.
    *   **Cronómetro**: Mide cuánto tiempo tarda el jugador en completar el nivel.
    *   **Final del nivel**: Al llegar a la meta, el script guarda el progreso final y realiza la transición hacia el siguiente nivel o menú.
3.  **Modo Runner (Carrera Infinita)**:
    *   **Generación de caminos**: Crea el suelo y el entorno de forma infinita a medida que el jugador avanza hacia adelante.
    *   **Dificultad progresiva**: Conforme el jugador recorre más distancia, el script comienza a generar obstáculos más complejos, como trenes en movimiento o rampas.
4.  **Actualización de Interfaz**: Se encarga de que todos los textos en pantalla (monedas, tiempo, etc.) se mantengan actualizados en tiempo real para el jugador.

## 3. Pseudocodigo
```pseint
Proceso LevelManager
    Definir ModoDeJuego // Plataformas o Runner

    Al Iniciar:
        Si ModoDeJuego Es Plataformas Entonces
            CargarInventarioYProgreso()
        Sino // Modo Runner
            PrepararGeneradorDeCaminos()
        FinSi
    Fin Al Iniciar

    Cada Frame:
        Si EsPlataformas Entonces
            ActualizarCronometro()
        Sino // Modo Runner
            GenerarNuevasSeccionesSiEsNecesario()
        FinSi
    Fin Cada Frame

    Subproceso AlPerder()
        OscurecerPantalla()
        MoverJugadorAPuntoDeControl()
        RestaurarSalud()
        AclararPantalla()
    Fin Subproceso
FinProceso
```

## 4. Codigo
*(Dada la complejidad del script, se muestra una versión simplificada de su estructura básica).*
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameMode { Platformer, Runner }

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    [SerializeField] private GameMode gameMode = GameMode.Platformer;
    
    // ... [Variables de monedas, tiempo y reaparición]

    private void Awake() { instance = this; }
    private void Start() { /* Inicialización según modo */ }
    private void Update() { /* Control de tiempo o generación */ }
    
    public void Respawn() { /* Proceso de reaparición */ }
    public void EndLevel(string nextLevel) { /* Finalizar nivel */ }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio (Start)"] --> B{"¿Modo de nivel?"}
    
    B -- "Plataformas" --> C["Cargar monedas y tiempo"]
    C --> D["Esperar eventos (Muerte o Meta)"]
    D --> E["Gestionar reaparición o fin de nivel"]
    
    B -- "Runner" --> F["Iniciar generación de suelo"]
    F --> G["Crear obstáculos infinitos"]
    G --> H["Aumentar dificultad con la distancia"]
    
    E & H --> I["Actualizar textos de la interfaz"]
```

## 6. Hipervinculos
- [[PlayerController]]
- [[UIController]]
- [[AudioManager]]
- [[PlayerHealthController]]
- [[Pooler]]
- [[Bloque]]
