# DryPlatform

## 1. Planeacion
Este script gestiona las plataformas "secas" o sedientas de la villa. El jugador debe interactuar con ellas usando su pistola de agua o el ataque giratorio para hidratarlas. A medida que reciben agua, una barra de progreso visual se llena. Al completarse, la plataforma se revitaliza, cambia su apariencia a una verde y orgánica, activa una animación de crecimiento y notifica al sistema de misiones que el objetivo ha sido cumplido.

## 2. Algoritmo
1.  **Inicio**: El script prepara los materiales visuales y mantiene oculta la barra de progreso hasta que el jugador se acerque a la zona.
2.  **Detección**: Cuando el jugador entra en el área de la plataforma, se activa el panel visual informativo.
3.  **Proceso de hidratación**:
    *   El script detecta si el jugador está lanzando agua sobre la plataforma.
    *   La reserva de agua aumenta gradualmente y se refleja en la barra de progreso en tiempo real.
4.  **Finalización**: Una vez que la barra llega al máximo:
    *   **Transformación**: La plataforma cambia su material seco por uno lleno de vida y vegetación de forma instantánea.
    *   **Animación**: Se activa una animación de crecimiento para mostrar que la zona ha sido restaurada.
    *   **Registro**: Se envía una señal al gestor de misiones para contabilizar este logro en el progreso global de la villa.
    *   **Efectos**: Se desactivan los menús de ayuda y se reproduce un efecto de partículas de celebración.

## 3. Pseudocodigo
```pseint
Proceso DryPlatform
    Definir CapacidadMaxima <- 100
    Definir AguaActual <- 0
    Definir Completado <- Falso

    Al Iniciar:
        GuardarMaterialOriginal()
        OcultarBarraDeProgreso()
    Fin Al Iniciar

    Subproceso AlRecibirAgua(Cantidad)
        Si Completado Entonces Salir
        
        AguaActual <- AguaActual + Cantidad
        ActualizarBarraUI(AguaActual / CapacidadMaxima)
        
        Si AguaActual >= CapacidadMaxima Entonces
            FinalizarRestauracion()
        FinSi
    Fin Subproceso

    Subproceso FinalizarRestauracion()
        Completado <- Verdadero
        CambiarMaterialAVerde()
        ActivarAnimacionCrecimiento()
        NotificarMisionCumplida()
        OcultarBarraDeProgreso()
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DryPlatform : MonoBehaviour
{
    public float currentWater = 10f;
    public float maxWater = 100f;
    public bool isCompleted = false;

    public Animator anim;
    public UIDryPlatform uiDryPlatform;

    public Renderer platformRenderer;
    public Material completedMaterial;
    public ParticleSystem completedParticle;
    private Material originalMaterial;

    private void Start()
    {
        if (platformRenderer != null) originalMaterial = platformRenderer.material;
        if (uiDryPlatform != null)
        {
            uiDryPlatform.gameObject.SetActive(false); 
            uiDryPlatform.UpdateUI(currentWater, maxWater);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCompleted)
        {
            if (uiDryPlatform != null) uiDryPlatform.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other) { /* Apagar canvas flotante al irse */ }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && other.isTrigger)
        {
            ReceiveWater(20f * Time.deltaTime);
        }
    }

    public void ReceiveWater(float amount)
    {
        if (isCompleted) return;

        currentWater += amount;
        
        if (uiDryPlatform != null) uiDryPlatform.UpdateUI(currentWater, maxWater);

        if (currentWater >= maxWater)
        {
            currentWater = maxWater;
            CompletePlatform();
        }
    }

    private void CompletePlatform()
    {
        isCompleted = true;
        
        if (anim != null) anim.SetTrigger("Completed");

        if (UIMissions.instance != null) UIMissions.instance.OnPlatformCompleted();

        if (uiDryPlatform != null) uiDryPlatform.gameObject.SetActive(false);

        if (platformRenderer != null && completedMaterial != null && originalMaterial != null)
        {
            platformRenderer.material = completedMaterial;
            
            if (completedParticle != null)
            {
                ParticleSystem p = Instantiate(completedParticle, transform.position, Quaternion.Euler(-90, 0, 0));
                p.Play();
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador lanza agua a la plataforma"] --> B{"¿Ya está completada?"}
    B -- "Sí" --> C["Ignorar"]
    B -- "No" --> D["Aumentar nivel de agua"]
    D --> E["Actualizar barra de progreso visual"]
    E --> F{"¿Llegó al máximo?"}
    F -- "No" --> G["Esperar más agua"]
    F -- "Sí" --> H["Cambiar apariencia a color verde"]
    H --> I["Activar animación de crecimiento"]
    I --> J["Avisar al sistema de misiones"]
    J --> K["Ocultar panel de información"]
```

## 6. Hipervinculos
- [[UIMissions]]
- [[UIDryPlatform]]
- [[PlayerController]]
