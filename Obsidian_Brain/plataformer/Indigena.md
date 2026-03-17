# Indigena

## 1. Planeacion
IA básica para los habitantes (NPCs) del pueblo. El script permite que el personaje alterne entre estados de reposo (Idle) y caminata errática dentro de un área rectangular definida. Incluye detección de suelo para adaptarse a terrenos irregulares y gestión de animaciones para transiciones fluidas.

## 2. Algoritmo
1.  **Bucle de Comportamiento (BehaviourLoop)**: Una corrutina infinita que gestiona el ciclo de vida de las decisiones del NPC.
2.  **Estado Idle**:
    *   Marca `isMoving` como falso.
    *   Activa la animación "Idle".
    *   Espera un tiempo aleatorio entre 3 y 5.5 segundos.
3.  **Toma de Decisión**: Tiene un 70% de probabilidades de decidir moverse.
4.  **Estado Walk**:
    *   Define una posición objetivo basada en un desplazamiento aleatorio dentro de `maxMoveDistance`.
    *   **Clampeado**: Limita la posición objetivo para que no se salga de los `movementBounds` asignados.
    *   **Ajuste de Altura**: Lanza un Raycast en el destino para determinar la altura exacta del suelo.
    *   Activa la animación "Walk".
5.  **Desplazamiento**: Mueve al personaje hacia el objetivo usando `MoveTowards`, orientándolo siempre hacia la dirección del movimiento (`LookRotation`) mientras ignora el eje Y para evitar rotaciones extrañas.

## 3. Pseudocodigo
```text
Clase Indigena
    Variables Animator anim
    Variables limites (Center, Size)
    Variables targetPosition (Vector3)

    Inicio Corrutina BehaviourLoop
        Bucle Infinito
            // IDLE
            isMoving = FALSO
            Animacion.SetBool("Idle", VERDADERO)
            Esperar(TiempoAleatorio)

            // DECISION
            Si Probabilidad(70%) Entonces
                posTemporal = PosicionActual + OffsetAleatorio
                posTemporal = LimitarABounds(posTemporal, limites)
                posTemporal.y = DetectarSuelo(posTemporal)
                
                targetPosition = posTemporal
                isMoving = VERDADERO
                Animacion.SetBool("Walk", VERDADERO)

                Mientras (NPC no llegue al objetivo)
                    Rotar hacia targetPosition
                    Mover hacia targetPosition (MoveTowards)
                Fin Mientras
            Fin Si
        Fin Bucle
    Fin Corrutina
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections;
using UnityEngine;

public class Indigena : MonoBehaviour
{
    [Header("Animation")]
    public Animator anim;

    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float maxMoveDistance = 5f;

    [Header("Bounds")]
    public Vector3 movementBoundsCenter;
    public Vector3 movementBoundsSize = new Vector3(20f, 5f, 20f);

    private bool isMoving = false;
    private Vector3 targetPosition;

    private void Start()
    {
        if (anim == null) anim = GetComponentInChildren<Animator>();
        targetPosition = transform.position;
        StartCoroutine(BehaviourLoop());
    }

    private IEnumerator BehaviourLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(3f, 5.5f);
            isMoving = false;
            if (anim != null) { anim.SetBool("Walk", false); anim.SetBool("Idle", true); }

            yield return new WaitForSeconds(waitTime);

            if (Random.value <= 0.7f)
            {
                float offsetX = Random.Range(-maxMoveDistance, maxMoveDistance);
                float offsetZ = Random.Range(-maxMoveDistance, maxMoveDistance);
                Vector3 candidate = transform.position + new Vector3(offsetX, 0f, offsetZ);

                float halfX = movementBoundsSize.x / 2f;
                float halfZ = movementBoundsSize.z / 2f;
                candidate.x = Mathf.Clamp(candidate.x, movementBoundsCenter.x - halfX, movementBoundsCenter.x + halfX);
                candidate.z = Mathf.Clamp(candidate.z, movementBoundsCenter.z - halfZ, movementBoundsCenter.z + halfZ);

                if (Physics.Raycast(candidate + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 10f))
                    candidate.y = hit.point.y;

                targetPosition = candidate;
                isMoving = true;
                if (anim != null) { anim.SetBool("Idle", false); anim.SetBool("Walk", true); }

                float moveWait = Random.Range(3f, 5.5f);
                float elapsed = 0f;
                while (elapsed < moveWait && isMoving)
                {
                    elapsed += Time.deltaTime;
                    Vector3 dir = (targetPosition - transform.position);
                    dir.y = 0f;

                    if (dir.magnitude > 0.1f)
                    {
                        transform.rotation = Quaternion.LookRotation(dir.normalized);
                        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                    }
                    yield return null;
                }
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio NPC] --> B[Estado: Esperar Idle]
    B --> C{¿Decidir caminar?}
    C -->|No| B
    C -->|Si| D[Calcular Destino Aleatorio]
    D --> E[Ajustar Destino a Límites y Terreno]
    E --> F[Estado: Caminar]
    F --> G[Rotar hacia Destino]
    G --> H[Mover via MoveTowards]
    H --> I{¿Llegó o Agotó tiempo?}
    I -->|No| G
    I -->|Si| B
```

## 6. Hipervinculos
- [[IndigenasGenerator]]
- [[RandomPointMovement]]
- [[EnemyController]]
