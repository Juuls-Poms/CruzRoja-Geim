# UILevelProgress

## 1. Planeacion
Este script es el encargado de mostrarte qué tan cerca estás de dominar un nivel antes de entrar en él. Cuando te acercas a una entrada en la Villa, este panel se activa para enseñarte tus medallas de Limpieza, Plataformas y Río. Además, se encarga de que la Villa crezca contigo: si completas misiones, verás cómo las casas de tus amigos se construyen mágicamente frente a ti.

## 2. Algoritmo
1.  **Detección de Proximidad**: El script se activa cuando el jugador camina frente a un cartel o entrada de nivel.
2.  **Sincronización de Datos**: Consulta la base de datos del juego para saber qué misiones del nivel ya han sido superadas por el jugador.
3.  **Reflejo Visual**:
    *   **Iconos**: Cambia el color de los iconos (blanco para "misión cumplida", negro para "pendiente").
    *   **Construcción**: Si el jugador ha hecho progresos, el script le ordena a la casa de esa zona que pase a su estado "terminado".
4.  **Evento de Río**: Si el jugador completa la misión más difícil (el Río), activa una escena especial de celebración que oculta todos los menús para que disfrutes del momento.
5.  **Viaje al Nivel**: Al pulsar "Jugar", el script memoriza dónde estás parado exactamente para que, al volver de tu aventura, aparezcas en el mismo punto de la Villa.

## 3. Pseudocodigo
```pseint
Proceso UILevelProgress
    Definir Panel, AnimadorVilla, MisionesValidadas

    Cada Frame:
        Si PanelEstaActivo Entonces
            VerificarMisionesEnServidor()
            ColorearIconosSegunResultado()
        FinSi

        Si MisionRioRecienHecha Entonces
            EjecutarFiestaDeConstruccion()
        FinSi
    Fin Cada Frame

    Funcion ClickEnJugar()
        GuardarPosicionActualEnGPS()
        SaltarAEscenaDeAventura()
    Fin Funcion
FinProceso
```

## 4. Codigo

#### #Actualizacion_Iconos_Mision
#### #Evento_Rio_Completado
#### #Funcion_PlayLevel_y_GuardarPosicion
```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UILevelProgress : MonoBehaviour
{
    // Gestiona: Mission Icons, House Animators, River Event y Return Position.
    // El código completo reside en UILevelProgress.cs
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador se sitúa frente al nivel"] --> B["Cargar datos de misiones (Limpieza, Plat, Río)"]
    B --> C{"¿Hay misiones completadas?"}
    C -- "Sí" --> D["Encender iconos blancos y animar construcción"]
    C -- "No" --> E["Mantener iconos oscuros y casa en ruinas"]
    D --> F{"¿Es la primera vez que completa el Río?"}
    F -- "Sí" --> G["Activar cinemática de 'Villa Reconstruida'"]
    F -- "No" --> H["Esperar entrada del jugador"]
    E --> H
    G --> H
    H --> I["Presionar JUGAR"]
    I --> J["Memorizar posición (X, Y, Z) en PlayerPrefs"]
    J --> K["Cargar escena del nivel seleccionado"]
```

## 6. Hipervinculos
- [[UIMissions]]
- [[UILevelLocked]]
- [[PlayerController]]
