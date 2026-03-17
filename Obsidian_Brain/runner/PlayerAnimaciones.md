# PlayerAnimaciones

## 1. Planeacion
Este script se encarga de que los movimientos del personaje se vean fluidos y naturales mientras corre por los escenarios. Controla cuándo el personaje debe estar corriendo, saltando, deslizándose por el suelo o cuándo ha chocado contra un obstáculo. Su objetivo es que el cambio entre una animación y otra sea instantáneo y sin errores visuales, mejorando la experiencia del jugador.

## 2. Algoritmo
1.  **Control de estados**: El script mantiene un registro de todos los movimientos posibles (correr, saltar, morir, etc.).
2.  **Cambio inteligente**: Antes de ejecutar un nuevo movimiento, el script verifica si el personaje ya está realizando esa misma animación. Si ya está corriendo, por ejemplo, no reinicia el movimiento para evitar "parpadeos" o saltos bruscos en la imagen.
3.  **Órdenes externas**: Funciona como un receptor de órdenes. Otros scripts (como el que controla el movimiento) le dicen "¡Salta!" o "¡Detente!", y este script ejecuta el movimiento visual correcto en el modelo 3D del personaje.

## 3. Pseudocodigo
```pseint
Proceso PlayerAnimaciones
    Definir AnimacionActual <- "Ninguna"

    Subproceso CambiarA(NuevaAnimacion)
        Si NuevaAnimacion == AnimacionActual Entonces
            DetenerProceso // Evitar repetición innecesaria
        FinSi
        
        EjecutarAnimacionEnModelo3D(NuevaAnimacion)
        AnimacionActual <- NuevaAnimacion
    Fin Subproceso

    // Ejemplos de uso
    Funcion Saltar()
        CambiarA("Salto")
    Fin Funcion
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class PlayerAnimaciones : MonoBehaviour
{
    private Animator animator;
    private string animacionActual;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void CambiarAnimacion(string nuevaAnimacion)
    {
        if (animacionActual == nuevaAnimacion) return;
        
        animator.Play(nuevaAnimacion);
        animacionActual = nuevaAnimacion;
    }

    public void MostrarAnimacionIdle() { CambiarAnimacion("Idle"); }
    public void MostrarAnimacionCorrer() { CambiarAnimacion("Run"); }
    public void MostrarAnimacionSaltar() { CambiarAnimacion("Jump"); }
    public void MostrarAnimacionDeslizar() { CambiarAnimacion("Crawl"); }
    public void MostrarAnimacionColision() { CambiarAnimacion("Dead"); }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Recibir orden de movimiento (ej: Saltar)"] --> B{"¿Ya está haciendo esa animación?"}
    B -- "Sí" --> C["No hacer nada (mantener fluidez)"]
    B -- "No" --> D["Cambiar a la nueva animación visual"]
    D --> E["Actualizar registro de animación actual"]
```

## 6. Hipervinculos
- [[PlayerController]]
- [[GameManager]]
