# VillageSpin

## 1. Planeacion
Script especializado para la habilidad de "Giro de Agua" dentro de la escena del Pueblo (Village). Replica la lógica de combate del modo de juego principal pero adaptada al entorno del hub. Permite al jugador interactuar con el entorno (limpiar suciedad, regar plantas) sin las restricciones de combate, gestionando animaciones, rotación programática y detección de objetivos mediante raycasts.

## 2. Algoritmo
1.  **Escucha de Entrada (Update)**: Gestiona el tiempo de enfriamiento (`cooldown`) y detecta la presión de la tecla de giro (E).
2.  **Ciclo de Giro (VillageSpinRoutine)**:
    *   Bloquea el movimiento del jugador (`stopMoving = true`).
    *   Activa el disparador de animación `"WaterSpin"`.
    *   **Rotación Local**: Inicia la corrutina `LocalSpinRoutine` que hace girar físicamente al jugador un número determinado de vueltas usando interpolación suavizada (`Lerp`).
    *   **Detección Dinámica**: Durante 1 segundo, ejecuta repetidamente `PerformSpinRaycast`.
    *   Habilita los colisionadores de interacción para asegurar contacto físico.
3.  **Detección de Objetivos (PerformSpinRaycast)**: Realiza un `Linecast` entre dos puntos del jugador (`spinRayStart` y `spinRayEnd`). Si detecta un objeto:
    *   Si es `Dirt`: Llama a `CleanDirt()`.
    *   Si es `FloraAndTree`: Llama a `Clean()`.
    *   Si es `DryPlatform`: Activa su UI y le entrega agua.
4.  **Finalización**: Tras un breve periodo de recuperación, libera el movimiento del jugador.

## 3. Pseudocodigo
```text
Clase VillageSpin
    Variables spinKey, cooldown
    Variable player (Referencia a PlayerController)

    Inicio Metodo Update
        Actualizar Cooldown
        Si Presiona E y cooldown <= 0 Entonces
            Iniciar VillageSpinRoutine()
        Fin Si
    Fin Metodo

    Corrutina VillageSpinRoutine
        Bloquear Movimiento Player
        Disparar Animacion "WaterSpin"
        Iniciar LocalSpinRoutine() (Giro físico)
        
        Durante 1 segundo:
            Ejecutar PerformSpinRaycast()
            Esperar al siguiente Frame
        
        Permitir Movimiento tras 0.5 seg
    Fin Corrutina

    Metodo PerformSpinRaycast
        Lanzar Linecast entre puntos del Jugador
        Si impacta algo:
            Tratar impacto como Suciedad, Planta o Plataforma
            Ejecutar metodo de limpieza correspondiente
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using UnityEngine;
using System.Collections;

public class VillageSpin : MonoBehaviour
{
    [Header("Input")]
    public KeyCode spinKey = KeyCode.E;
    public float cooldown = 2f;
    
    [Header("References")]
    private PlayerController player;
    private float currentCooldown = 0f;
    private bool isSpinning = false;

    private void Start()
    {
        player = GetComponent<PlayerController>();
        if (player == null) player = FindObjectOfType<PlayerController>();
    }

    private void Update()
    {
        if (currentCooldown > 0) currentCooldown -= Time.deltaTime;

        if (!isSpinning && currentCooldown <= 0 && Input.GetKeyDown(spinKey))
        {
            StartCoroutine(VillageSpinRoutine());
            currentCooldown = cooldown;
        }
    }

    private IEnumerator VillageSpinRoutine()
    {
        if (player == null) yield break;

        isSpinning = true;
        player.stopMoving = true;
        if (player.anim != null) player.anim.SetTrigger("WaterSpin");

        StartCoroutine(LocalSpinRoutine(2, 1f));
        SetInteractionColliders(true);
        
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            PerformSpinRaycast();
            yield return null;
        }

        SetInteractionColliders(false);
        yield return new WaitForSeconds(0.5f);
        
        player.stopMoving = false;
        isSpinning = false;
    }

    private void SetInteractionColliders(bool active)
    {
        SphereCollider sc = GetComponent<SphereCollider>();
        if (sc != null) sc.enabled = active;

        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            if (c.isTrigger && c.gameObject != gameObject) c.enabled = active;
        }
    }

    private void PerformSpinRaycast()
    {
        if (player.spinRayStart == null || player.spinRayEnd == null) return;

        RaycastHit hit;
        if (Physics.Linecast(player.spinRayStart.position, player.spinRayEnd.position, out hit))
        {
            Dirt dirt = hit.collider.GetComponent<Dirt>();
            if (dirt != null) dirt.CleanDirt();

            FloraAndTree flora = hit.collider.GetComponent<FloraAndTree>();
            if (flora != null) flora.Clean();

            DryPlatform platform = hit.collider.GetComponent<DryPlatform>();
            if (platform != null) { platform.ShowUI(); platform.ReceiveWater(20f * Time.deltaTime); }
        }
    }

    private IEnumerator LocalSpinRoutine(int spins, float duration)
    {
        player.isProgrammaticSpinning = true;
        float elapsed = 0f;
        float startRotationY = transform.eulerAngles.y;
        float targetRotationY = startRotationY + (360f * spins);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t--; // Easing circular out
            float easeVal = Mathf.Sqrt(1f - t * t);
            
            float currentY = Mathf.Lerp(startRotationY, targetRotationY, easeVal);
            Vector3 euler = transform.eulerAngles;
            euler.y = currentY;
            transform.eulerAngles = euler;
            yield return null;
        }

        Vector3 finalEuler = transform.eulerAngles;
        finalEuler.y = targetRotationY;
        transform.eulerAngles = finalEuler;
        player.isProgrammaticSpinning = false;
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Presionar Tecla E] --> B[Bloquear Movimiento]
    B --> C[Disparar Animación Giro]
    C --> D[Iniciar Giro Físico Corrutina]
    D --> E[Activar Raycasts de Interacción]
    E --> F{¿Detecta Dirt/Flora?}
    F -->|Si| G[Llamar Metodo Limpieza/Agua]
    F -->|No| H[Continuar Giro]
    G --> H
    H --> I{¿Terminó Duración?}
    I -->|No| E
    I -->|Si| J[Recuperación 0.5s]
    J --> K[Desbloquear Movimiento]
```

## 6. Hipervinculos
- [[PlayerController]]
- [[Dirt]]
- [[FloraAndTree]]
- [[DryPlatform]]
