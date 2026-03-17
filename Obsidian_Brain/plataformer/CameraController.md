# CameraController

## 1. Planeacion
Este script es el "ojo" del jugador. Su trabajo es seguir al personaje de forma suave y natural, asegurándose de que siempre tengas la mejor vista posible de la acción. Se ajusta automáticamente si decides volar, si apuntas con tu arma de agua o si estás en una carrera a toda velocidad, inclinándose para que sientas la adrenalina del movimiento.

## 2. Algoritmo
1.  **Enfoque inicial**: Al comenzar, la cámara identifica al jugador y calcula la distancia perfecta para no estar ni muy cerca ni muy lejos.
2.  **Seguimiento inteligente**: La cámara se desplaza suavemente siguiendo los pasos del jugador, pero permitiéndote también girarla manualmente para explorar el entorno.
3.  **Adaptación dinámica**:
    *   **Modo Puntería**: Si sacas el arma de agua, la cámara se acerca para que no falles el disparo.
    *   **Modo Vuelo/Salto**: Ajusta su altura para que no pierdas de vista el suelo ni el cielo.
    *   **Modo Carrera (Runner)**: Se inclina hacia los lados cuando giras bruscamente, dando una sensación de velocidad real.
4.  **Enfoque final**: Mantiene siempre el centro de la pantalla apuntando al pecho del personaje para que la jugabilidad sea cómoda y predecible.

## 3. Pseudocodigo
```pseint
Proceso CameraController
    Definir Jugador, DistanciaFija, AnguloGiro

    Al Iniciar:
        LocalizarJugador()
        CalcularDistanciaIdeal()
    Fin Al Iniciar

    Cada Frame (Update):
        Si EscenaCinematica Entonces
            MoverAPuntoFijo()
        Sino
            ActualizarGiroConMouse()
            CalcularNuevaPosicion(DistanciaFija, AnguloGiro)
            
            Si JugadorApunta Entonces
                AcercarZoom()
            FinSi

            Si ModoCarrera Entonces
                AplicarInclinacionLateral()
            FinSi

            SuavizarMovimientoHaciaDestino()
            MirarAlJugador()
        FinSi
    Fin Cada Frame
FinProceso
```

## 4. Codigo

#### #Funcion_Update
#### #Efectos_Seguimiento_Zoom_Roll
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour 
{
    // El código completo reside en CameraController.cs
    // Gestiona: Follow, Orbit, Zoom, Roll (Runner) y Height Smooth.
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del Seguimiento"] --> B{"¿Es una escena fija?"}
    B -- "Sí" --> C["Mover a posición cinematográfica"]
    B -- "No" --> D["Calcular rotación (Manual o Automática)"]
    D --> E["Calcular nueva posición con Zoom"]
    E --> F{"¿Modo Runner activo?"}
    F -- "Sí" --> G["Aplicar inclinación lateral (Roll)"]
    F -- "No" --> H["Mantener cámara nivelada"]
    G --> I["Suavizar movimiento y mirar al jugador"]
    H --> I["Suavizar movimiento y mirar al jugador"]
    I --> J["Fin del frame"]
```

## 6. Hipervínculos
- [[PlayerController]]
- [[GameManager]]
