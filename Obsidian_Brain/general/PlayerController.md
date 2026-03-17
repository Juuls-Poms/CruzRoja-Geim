# PlayerController

## 1. Planeacion
Este es el script principal que controla todas las acciones del personaje del jugador. Es un sistema "híbrido", diseñado para funcionar en dos modos distintos: como un juego de plataformas 3D o como un juego de carrera infinita (tipo runner). Dependiendo del nivel, el script activa habilidades específicas como saltos múltiples, uso de herramientas de agua para limpiar el entorno, o movimientos rápidos entre carriles para esquivar obstáculos.

## 2. Algoritmo
1.  **Configuración inicial**: Al iniciar el nivel, el script detecta automáticamente el modo de juego activo para preparar los controles y habilidades adecuados.
2.  **Modo de Plataformas**:
    *   **Control de movimiento**: Gestiona cómo el personaje camina, rota y salta basándose en las órdenes del teclado o mando.
    *   **Uso del agua**: Permite al jugador disparar agua para interactuar con el mundo (limpiar suciedad, regar plantas o activar mecanismos).
    *   **Habilidades especiales**: Controla funciones avanzadas como correr a mayor velocidad, realizar ataques giratorios o volar temporalmente usando chorros de agua como propulsores.
    *   **Gravedad y saltos**: Calcula la caída del personaje y permite realizar varios saltos consecutivos en el aire.
3.  **Modo de Carrera Infinita (Runner)**:
    *   **Desplazamiento automático**: El personaje corre siempre hacia adelante a una velocidad constante.
    *   **Cambio de carriles**: Permite al jugador moverse lateralmente entre tres carriles (izquierda, centro y derecha) para esquivar trenes y vallas.
    *   **Evasión**: Gestiona los saltos sobre obstáculos y los deslizamientos por el suelo para pasar bajo estructuras.
4.  **Actualización Visual y Sonora**: Envía información constante a los sistemas de animación y sonido para que el movimiento del personaje sea fluido y reactivo.

## 3. Pseudocodigo
```pseint
Proceso PlayerController
    Definir SistemaDeModo // Plataformas o Runner
    
    Al Iniciar:
        ConfigurarControlesSegunModo()
    Fin Al Iniciar

    Cada Frame:
        Si EsPlataformas Entonces
            GestionarMovimientoLibre()
            GestionarHabilidadesAgua()
            AplicarGravedadYSaltos()
        Sino // Modo Runner
            MoverSiguienteCarril()
            SaltarODeslizar()
            AvanzarAutomaticamente()
        FinSi
        
        ActualizarAnimaciones()
    Fin Cada Frame
FinProceso
```

## 4. Codigo
*(Debido a su extensión de más de 800 líneas, se muestra una síntesis de su estructura principal. Consulte el archivo original para ver el código completo).*
```csharp
using UnityEngine;

public enum DireccionInput { Null, Arriba, Izquierda, Derecha, Abajo }

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameMode gameMode = GameMode.Platformer;
    
    // ... [Variables de configuración y estados]

    private void Awake() { /* Configuración inicial */ }
    void Start() { /* Inicio de modo */ }
    void Update() { /* Lógica principal de control */ }
    
    // ... [Habilidades de agua y movimiento]
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio (Update)"] --> B{"¿Modo de juego?"}
    
    B -- "Runner" --> C["Detectar mando/teclado"]
    C --> D["Cambiar de carril o saltar/deslizar"]
    D --> E["Mover adelante automáticamente"]
    
    B -- "Plataformas" --> F["Gestionar habilidades de agua"]
    F --> G["Procesar movimiento y saltos"]
    G --> H["Aplicar gravedad realista"]
    
    E & H --> I["Actualizar animaciones y sonidos"]
```

## 6. Hipervinculos
- [[CameraController]]
- [[WaterStat]]
- [[LevelManager]]
- [[GameManager]]
- [[PlayerAnimaciones]]
- [[SoundManager]]
