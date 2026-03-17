# DirtCollider

## 1. Planeación
**Descripción Mínima:** Proxy hijo para delegar colisiones físicas complejas hacia el script padre `Dirt`.
**Explicación Escrita:** La arquitectura tridimensional a menudo requiere que el script manejador principal (Dirt) no esté contenido en un simple plano, sino que deba acoplar cajas de colisión adyacentes a sus ramas o subgeometrías (un charco complejo muy grande hecho de piezas). Este script minimalista es solo un intermediario pasivo. Vive en los recuadros invisibles de contención (Colliders) en la jeraquía baja, examina si un jugador impactó y, si aprueba la condición (ser un BoxCollider per sé o el SphereCollider blanco deseado por inspector) asciende un grito telegráfico llamando la rutina magistral `CleanDirt()` de su antepasado arquitectónico `GetComponentInParent<Dirt>()`.

## 2. Algoritmo
1. **Atrapador Dual `OnTriggerEnter` y `OnCollisionEnter`**: Actúa sobre fantasmas y sólidos empíricamente.
2. Crea el discriminador `bool matches`. Exige una declaración lógica concisa:
   - ¿Tengo fijado en Inspector un `targetCollider` particular? (EJ: Solo quiero activarme por tu pierna derecha). Si lo tengo atado, verifica si `(other == targetCollider)` es exacto.
   - De no estar parametrizado un Target prepositivo, abro las compuertas revisando por inferencia el polimorfismo del collider `(other is BoxCollider)`. *(Nota de revisión: Posible cuello de botella lógico si se requieren colisiones esferas vs cajas y aquí difiere de "Dirt", pero funciona con el setup genérico)*.
3. Consigue a su tutor (`Dirt`) husmeando sus padres en la rama DOM jerárquica GetComponentInParent.
4. Llama la función pulcra `dirt.CleanDirt()` que ejecuta toda la magia pesada y monedas.

## 3. Pseudocódigo
```pseint
Proceso DirtCollider
    Definir ColisionadorExigidoInspector // Opcional

    Subproceso EnRoceFisico(ObjetoExtraño)
        Determinar EsMismo = Falso
        Si Existe(ColisionadorExigidoInspector) Entonces
            EsMismo <- (ObjetoExtraño Es Igual A ColisionadorExigidoInspector)
        Sino
            EsMismo <- (ObjetoExtraño Es Una Especie de CajaTridimensional)
        FinSi

        Si EsMismo Y SoyHijoDe(PadreManchaBarroScript) Entonces
            LlamarA(PadreManchaBarroScript.LimpiarMagicamenteEsteBarro())
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using UnityEngine;

public class DirtCollider : MonoBehaviour
{
    [Tooltip("Assign the specific player collider to detect (e.g. the SphereCollider). If left empty, any SphereCollider will trigger.")]
    public Collider targetCollider;

    private void OnTriggerEnter(Collider other)
    {
        bool matches = targetCollider != null ? (other == targetCollider) : (other is BoxCollider);
        if (matches)
        {
            Dirt dirt = GetComponentInParent<Dirt>();
            if (dirt != null) dirt.CleanDirt();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        bool matches = targetCollider != null ? (collision.collider == targetCollider) : (collision.collider is BoxCollider);
        if (matches)
        {
            Dirt dirt = GetComponentInParent<Dirt>();
            if (dirt != null) dirt.CleanDirt();
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[OnTriggerEnter / OnCollisionEnter] --> B{¿targetCollider != Null?}
    
    B -- Sí --> C[Comparar Absoluta Objetividad: other == targetCollider]
    B -- No --> D[Comparar Polimorfismo Fuerte: other is BoxCollider]
    
    C & D --> E{¿Respondió VERDADERO / matches?}
    E -- Sí --> F[Traer a Memoria al Padre 'Dirt']
    F --> G{¿Fue un padre encontrado null?}
    G -- No --> H[Ejecutar Función Dirt.CleanDirt Directa]
    G -- Sí --> Vacio(Aborto Silenciosa)
```

## 6. Hipervínculos
- [[Dirt]]
