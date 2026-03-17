# FloraCollider

## 1. Planeacion
Script auxiliar de detección de colisiones para los objetos de Flora y Árboles. Permite separar la zona de impacto del script principal, permitiendo que sub-objetos (como hojas o ramas específicas) detecten el ataque del jugador y notifiquen al componente padre `FloraAndTree` para iniciar la purificación.

## 2. Algoritmo
1.  **Detección Selectiva**: Captura tanto activadores (`OnTriggerEnter`) como colisiones físicas (`OnCollisionEnter`).
2.  **Validación de Colisionador**:
    *   Si se asigna un `targetCollider` específico, solo reacciona ante ese colisionador del jugador.
    *   Si está vacío, busca por defecto un `BoxCollider` (comúnmente usado en el sistema de disparo/giro).
3.  **Notificación**: Si se detecta el colisionador correcto, busca el componente `FloraAndTree` en los objetos superiores (`GetComponentInParent`) y ejecuta su método `Clean()`.

## 3. Pseudocodigo
```text
Clase FloraCollider
    Variable targetCollider (Colisionador esperado)

    Inicio Metodo OnTriggerEnter (otro)
        Si otro coincide con targetCollider Entonces
            Llamar Clean() en componente FloraAndTree del padre
        Sino Si otro es BoxCollider Entonces
            Llamar Clean() en componente FloraAndTree del padre
        Fin Si
    Fin Metodo

    Inicio Metodo OnCollisionEnter (colision)
        Repetir lógica de validación de colisionador
        Llamar Clean() si hay coincidencia
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using UnityEngine;

public class FloraCollider : MonoBehaviour
{
    [Tooltip("Asignar el colisionador específico del jugador a detectar (ej: SphereCollider). Si se deja vacío, cualquier BoxCollider activará el trigger.")]
    public Collider targetCollider;

    private void OnTriggerEnter(Collider other)
    {
        bool matches = targetCollider != null ? (other == targetCollider) : (other is BoxCollider);
        if (matches)
        {
            FloraAndTree flora = GetComponentInParent<FloraAndTree>();
            if (flora != null) flora.Clean();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        bool matches = targetCollider != null ? (collision.collider == targetCollider) : (collision.collider is BoxCollider);
        if (matches)
        {
            FloraAndTree flora = GetComponentInParent<FloraAndTree>();
            if (flora != null) flora.Clean();
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Colision o Trigger] --> B{¿Es Colisionador Válido?}
    B -->|Si| C[Buscar FloraAndTree en Padres]
    C --> D[Ejecutar Clean]
    B -->|No| E[Ignorar]
```

## 6. Hipervinculos
- [[FloraAndTree]]
- [[PlayerController]]
- [[DirtCollider]]
