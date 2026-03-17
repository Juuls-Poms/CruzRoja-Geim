# RandomPointMovement

## 1. Planeación
**Descripción Mínima:** Rutina de movimiento estocástico de patrullaje para NPCs amigables o aldeanos (sin persecución).
**Explicación Escrita:** Script con el objetivo de dar vida al ambiente (como los indígenas en el campamento). Otorga un comportamiento muy lineal donde el objeto, tras reposar quietamente durante `timeBetweenMoves` segundos, escoge arbitrariamente mediante una tirada de dados un "Waypoint" o Transform de un arreglo proveído por el usuario (`points`). Activa en el Animator un trigger opcional "Jump" simulando dar el salto, y procesa un bucle `while` que traza un `Vector3.Lerp` moviendo el avatar y encarándolo `Quaternion.LookRotation` hacia el sitio hasta aterrizar en `moveDuration` segundos exactos.

## 2. Algoritmo
1. **`Start`**: Valida que la lista `points` contenga mínimo 1 elemento y enciende el motor en hilo la Corrutina `MoveRoutine`.
2. **`MoveRoutine` (Bucle Infinito `while(true)`)**:
    - **Espera**: Duerme la ejecución `yield return new WaitForSeconds(timeBetweenMoves)`.
    - **Elección**: Toma una semilla `Random.Range` sobre el array de transformaciones para dictar destino final.
    - **Animación**: Golpea el disparador (Trigger) `jumpTriggerName` de existir.
    - **Interpolación Fija**: Declara un tiempo acumulable `elapsed` desde 0 hasta la duración definida `moveDuration`. Extrae en cada ciclo el "Porcentaje de avance" normalizado entre 0f y 1f usando  `t = elapsed / moveDuration`.
    - **Salto Matemático Arqueado**: Opcionalmente suma artificialmente al recorrido del Lerp clásico (Línea Recta) una elevación curvilínea con `Mathf.Sin(t * Mathf.PI) * 1f` originando una parábola para justificar visualmente que el personaje "saltó" a dicha baldosa en lugar de deslizarse por la tierra.
    - **Rotación**: Ignora la Y directriz y Slerpea el cuaternión del objeto para ver de frente el futuro destino `(endPos - startPos)`.

## 3. Pseudocódigo
```pseint
Proceso RandomPointMovement
    Definir ListaDeUbicacionesSeguras
    Definir SegundosDeDescanso, SegundosAlTrasladarse
    Definir AnimadorHumano

    Al Iniciar:
        EjecutarHiloPermanente(RutinaDeVida)
    Fin Al Iniciar

    Corrutina RutinaDeVida()
        Mientras Verdadero Hacer
            Esperar(SegundosDeDescanso)
            
            UbicacionDestino <- ElegirPorSorteo(ListaDeUbicacionesSeguras)
            AnimadorHumano.LanzarAccion("Jump")
            
            Definir TiempoTranscurrido = 0
            Mientras TiempoTranscurrido < SegundosAlTrasladarse Hacer
                TiempoTranscurrido = TiempoTranscurrido + TiempoReal
                PorcentajeViaje = TiempoTranscurrido / SegundosAlTrasladarse
                
                ArcoSalto = SenoFuncionalDe(PorcentajeViaje * ConstantePI)
                PosicionEnSuelo = InterpolarLineal(MiPosicion, UbicacionDestino, PorcentajeViaje)
                PosicionFinal = PosicionEnSuelo + Altura(ArcoSalto)
                
                RotarGirandoHacia(PosicionFinal)
                AvanzarMallaFisica(PosicionFinal)
                
                EsperarAlSiguienteFrame()
            Fin Mientras
            
            MiPosicion <- PosicionExactaDelDestino // Forzar
        Fin Mientras
    Fin Corrutina
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using UnityEngine;

public class RandomPointMovement : MonoBehaviour
{
    [Header("Movement Points")]
    public Transform[] points;
    public float timeBetweenMoves = 3f;
    public float moveDuration = 1f;

    [Header("Animation")]
    public Animator animator;
    public string jumpTriggerName = "Jump";
    public string idleStateName = "Idle"; 

    private void Start()
    {
        if (points.Length > 0)
        {
            StartCoroutine(MoveRoutine());
        }
    }

    private IEnumerator MoveRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeBetweenMoves);

            if (points.Length == 0) yield break;

            Transform targetPoint = points[Random.Range(0, points.Length)];
            Vector3 startPos = transform.position;
            Vector3 endPos = targetPoint.position;

            if (animator != null && !string.IsNullOrEmpty(jumpTriggerName))
            {
                animator.SetTrigger(jumpTriggerName);
            }

            float elapsed = 0f;
            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / moveDuration;
                
                float heightOffset = Mathf.Sin(t * Mathf.PI) * 1f; 
                Vector3 currentPos = Vector3.Lerp(startPos, endPos, t);
                currentPos.y += heightOffset; 

                transform.position = currentPos;

                Vector3 direction = (endPos - startPos).normalized;
                direction.y = 0; 
                if (direction != Vector3.zero)
                {
                    Quaternion targetRot = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
                }

                yield return null;
            }

            transform.position = endPos;
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start] --> B[Crear Hilo MoveRoutine Loop Básico]
    B --> C[Cortar Fotograma por TimeBetweenMoves Segundos]
    
    C --> D[Random.Range para seleccionar EndPos TargetPoint]
    D --> E[Triggerear Animator Jump]
    
    E --> F[Inception Bucle Interpolación: Timer 0 a MoveDuration]
    F --> G[Sacar Porcentaje T normalizado]
    G --> H[Sacar V3.Lerp para la ruta Base]
    H --> I[Añadir Offset Y mediante SineWave Pi arco parabólico]
    I --> J[Ejecutar rotación Slerp LookRotation sin hundir Y]
    
    J --> F
    J -- Finalizó Ciclo While --> K[Anclar a EndPos Perfecto y Repetir Todo Main Loop]
```

## 6. Hipervínculos
- *(Script huérfano para NPCs, no depende de Player ni GameManager)*
