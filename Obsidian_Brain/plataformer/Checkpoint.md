# Checkpoint

## 1. Planeación
**Descripción Mínima:** Bandera o punto de control para guardar la progresión topográfica de reaparición del jugador.
**Explicación Escrita:** Script que funciona como una meta volantín interactiva. Al ser atravesado por el jugador, reescribe el vector global de reaparición (`respawnPoint`) alojado en el `LevelManager`. También está encargado de la retroiluminación y retroalimentación estética: apaga la animación de cualquier otro checkpoint que estuviese brillando en el nivel, activa la suya propia mediante un componente `Animator` (cambiando un booleano `active` a `true`), y destella partículas si las tuviese configuradas mientras emite un repiqueteo de audio de confirmación.

## 2. Algoritmo
1. **`OnTriggerEnter`**: Actúa cuando una malla invade su caja invisible.
2. Comprueba la firma del tag identificando si fue un "Player".
3. Examina su propia coordenada `transform.position` cotejándola contra el `LevelManager.instance.respawnPoint` actual. Si ya son iguales (es decir, el jugador retrocedió y volvió a pisar el mismo checkpoint válido) no hace nada.
4. De ser un checkpoint nuevo o renovado:
   - Sobrescribe la memoria del `LevelManager` fijando el nuevo hogar de resurrección allí mismo.
   - Detona las partículas visuales `effect` en el `effectPoint`.
   - Efectúa una búsqueda pesada de array `FindObjectsOfType<Checkpoint>()` (tolerable dado que ocurre pocas veces por partida).
   - Itera todos los checkpoints extraídos y les inyecta un `.SetBool("active", false)` para apagarlos.
   - Actúa sobre su propio `Animator` en local y se enciende a `true`.
   - Orquesta al `AudioManager` tocar la pista "3".

## 3. Pseudocódigo
```pseint
Proceso Checkpoint
    Definir PuntoDeParticulas, AnimadorDeBandera

    Subproceso EnColisionCiegaEntrante(Visitador)
        Si Visitador Tiene Etiqueta "Player" Entonces
            Si GestorNivel.UltimoPuntoGuardado No Es Igual A MiPosicion Entonces
                GestorNivel.FijarNuevoPuntoGuardado(MiPosicion)
                
                InstanciarParticulas(PuntoDeParticulas)
                
                // Apagar a los demas
                Definir ArrayDeTodasLasBanderas <- EncontrarTodosLos(Checkpoint)
                Para Cada bandera En ArrayDeTodasLasBanderas Hacer
                    bandera.Animador.FijarBooleano("active", Falso)
                FinPara
                
                // Encenderme a mi
                AnimadorDeBandera.FijarBooleano("active", Verdadero)
                
                Audio.ReproducirEfecto(3)
            FinSi
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public GameObject effect;

    public Transform effectPoint;
    public Animator anim;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if (LevelManager.instance.respawnPoint != transform.position)
            {

                LevelManager.instance.respawnPoint = transform.position;

                if (effect != null)
                {
                    Instantiate(effect, effectPoint.position, Quaternion.identity);
                }

                Checkpoint[] allCP = FindObjectsOfType<Checkpoint>();
                foreach(Checkpoint cp in allCP)
                {
                    cp.anim.SetBool("active", false);
                }


                anim.SetBool("active", true);

                AudioManager.instance.PlaySFX(3);
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[OnTriggerEnter] --> B{¿Es Player?}
    B -- Sí --> C{¿LevelManager RespawnPoint ya es igual a mí?}
    C -- Sí --> D[Ignorar y no repetir Checkpoint]
    C -- No --> E[Sobrescribir LevelManager RespawnPoint]
    
    E --> F[Instanciar effect particulas]
    F --> G[Encontrar todos los Checkpoints del Nivel]
    G --> H[Loop Foreach apagando el 'active' a False]
    H --> I[Encencer mi Animador local a True]
    I --> J[Sonar AudioManager Index 3]
```

## 6. Hipervínculos
- [[LevelManager]]
- [[AudioManager]]
