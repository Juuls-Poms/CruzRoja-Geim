# RunnerCollectible

## 1. Planeación
**Descripción Mínima:** Script que representa ítems recolectables en el Runner Mode (Perros y Migrantes).
**Explicación Escrita:** Al estar asociado a un objeto coleccionable en pantalla, este script detecta el contacto (Trigger) con el jugador a lo largo de su paso en el nivel generado proceduralmente. Garantiza que solo el jugador pueda activar su recogida usando comparaciones de la etiqueta ("Player") y previene una doble ejecución al cambiar la variable local `collected`. Cuando es atrapado, este notifica instantáneamente al `GameManager` para sumarlo en la partida. Finalmente, despliega feedback visual (un sistema de partículas instanciado) y se destruye a sí mismo, despejando la vía.

## 2. Algoritmo
1. **Definiciones y variables**: Declara un enumerador `CollectibleType` (Dog o Migrant), su configuración pública (`type` y `amount`) y referencias al sistema de partículas.
2. **`OnTriggerEnter(Collider other)`**: Escucha las colisiones tipo Trigger de físicas de Unity.
3. **Validación de colisión**: Comprueba si `collected` es verdadero y de ser así anula la ejecución actual. Luego comprueba si el objeto con el que colisionó (`other`) tiene el tag `"Player"`.
4. **Ejecución lógica de evento**: 
   - Cambia `collected` a verdadero.
   - Accede a la instancia estática (`Singleton`) del `GameManager` (`GameManager.Instancia`), e invoca `AddCollectible(type, amount)`.
5. **Feedback y limpieza**: Si existe un prefab de partículas configurado (`collectParticle`), se instancia en la posición mundial del recolectable y se reproduce. Al terminar la recolección procedimentalmente despacha la acción `Destroy(gameObject)`.

## 3. Pseudocódigo
```pseint
Proceso RunnerCollectible
    Definir TipoColeccionable, Cantidad, YaRecolectado, Particulas

    Subproceso AlEntrarEnColision(OtroObjeto)
        Si YaRecolectado = Verdadero Entonces
            Retornar/Salir
        FinSi

        Si OtroObjeto.Etiqueta Es "Player" Entonces
            YaRecolectado <- Verdadero
            
            GameManager.AniadirColeccionable(TipoColeccionable, Cantidad)
            
            Si Particulas No Esta Vacio Entonces
                CrearInstancia(Particulas, PosicionActual)
            FinSi
            
            DestruirEsteObjeto()
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using UnityEngine;

/// <summary>
/// 2.2 / 2.3 Runner Collectible: Attaches to Dogs or Migrants in the Runner mode.
/// </summary>
public class RunnerCollectible : MonoBehaviour
{
    public enum CollectibleType
    {
        Dog,
        Migrant
    }

    [Header("Settings")]
    public CollectibleType type = CollectibleType.Dog;
    public int amount = 1;

    [Header("Feedback")]
    public ParticleSystem collectParticle;
    // public AudioClip collectSound;
    // public int soundId = 7; // If using AudioManager

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // Notify GameManager
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.AddCollectible(type, amount);
            }

            // Visual/Audio feedback
            if (collectParticle != null)
            {
                ParticleSystem p = Instantiate(collectParticle, transform.position, Quaternion.identity);
                p.Play();
            }

            // if (AudioManager.instance != null) AudioManager.instance.PlaySFX(soundId);

            Destroy(gameObject); // Or gameObject.SetActive(false) if using an object pool
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[OnTriggerEnter] --> B{¿collected == true?}
    B -- Sí --> C[Ignorar Evento]
    B -- No --> D{¿El tag del Colisionador es Player?}
    
    D -- Sí --> E[Actualizar collected = true]
    D -- No --> C
    
    E --> F[Llamar GameManager.Instancia.AddCollectible]
    F --> G{¿Hay Sistema De Particulas?}
    
    G -- Sí --> H[Instanciar y Reproducir Particulas]
    G -- No --> I[Destruir Objeto]
    H --> I
```

## 6. Hipervínculos
- [[GameManager]]
