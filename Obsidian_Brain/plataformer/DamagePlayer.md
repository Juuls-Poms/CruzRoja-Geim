# DamagePlayer

## 1. Planeacion
Este es un script muy sencillo que se coloca en cualquier objeto que deba lastimar al jugador (como pinchos, fuego o enemigos). Su única función es detectar si el jugador lo ha tocado y avisar inmediatamente al sistema de salud para que le reste un corazón y el personaje realice su efecto de parpadeo de daño.

## 2. Algoritmo
1.  **Detección de contacto**: El script vigila constantemente si el jugador entra en su zona de peligro.
2.  **Identificación**: Al ocurrir un contacto, verifica si el objeto que lo tocó tiene la etiqueta "Player".
3.  **Aplicar daño**: Si es el jugador, el script envía una orden al controlador de vida (`PlayerHealthController`) para que reste salud. No requiere más lógica interna, ya que el sistema de salud se encarga del resto.

## 3. Pseudocodigo
```pseint
Proceso DamagePlayer
    Subproceso AlEntrarEnContacto(ObjetoQueToca)
        Si ObjetoQueToca Es "Jugador" Entonces
            QuitarVidaAlJugador()
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if (PlayerHealthController.instance != null)
            {
                PlayerHealthController.instance.DamagePlayer();
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador toca el objeto peligroso"] --> B{"¿Es realmente el jugador?"}
    B -- "Sí" --> C["Enviar orden de daño al sistema de salud"]
    B -- "No" --> D["Ignorar contacto"]
    C --> E["El jugador pierde un corazón"]
```

## 6. Hipervinculos
- [[PlayerHealthController]]
