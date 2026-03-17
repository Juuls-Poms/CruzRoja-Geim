# FloraAndTree

## 1. Planeacion
Este script controla cómo reaccionan los árboles y las flores cuando el jugador interactúa con ellos (usando su giro de agua o disparándoles). Al ser "purificados", estos elementos de la naturaleza crecen visualmente, sueltan monedas como recompensa y activan efectos de partículas, haciendo que el mundo se sienta más vivo y agradecido por la ayuda del jugador.

## 2. Algoritmo
1.  **Detección de ayuda**: El script detecta si el jugador toca el árbol o la flor con su giro de agua o si recibe un impacto directo de agua.
2.  **Entrega de recompensas**: Al activarse, el script crea varias monedas (la cantidad es configurable) que salen disparadas de forma aleatoria alrededor de la planta.
3.  **Crecimiento visual**: Activa una animación de crecimiento y muestra un efecto de partículas (como un destello de naturaleza) para celebrar la purificación.
4.  **Estado final**: Una vez purificado, el objeto deja de reaccionar a nuevos ataques para evitar entregar recompensas infinitas.

## 3. Pseudocodigo
```pseint
Proceso FloraAndTree
    Definir CantidadMonedas, NombreAnimacion
    Definir YaEstaLimpio <- Falso

    Subproceso AlSerTocadoPorAgua()
        Si YaEstaLimpio Entonces
            DetenerProceso
        FinSi

        YaEstaLimpio <- Verdadero
        
        Repetir CantidadMonedas Veces
            NuevaMoneda <- CrearObjeto(Moneda)
            NuevaMoneda.LanzarEnDireccionAleatoria()
        Fin Repetir

        MostrarEfectoChispas()
        EjecutarAnimacion(NombreAnimacion)
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using System.Collections;
using UnityEngine;

public class FloraAndTree : MonoBehaviour
{
    [Header("Settings")]
    public int coinAmount = 5;
    public string animationTrigger = "Grow"; 
    public GameObject coinPrefab;
    public ParticleSystem burstParticle;

    private bool isCleaned = false;
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCleaned) return;

        if (other.CompareTag("Player"))
        {
            if (other is SphereCollider || other.isTrigger)
            {
                Clean();
            }
        }
    }

    public void Clean()
    {
        if (isCleaned) return;
        isCleaned = true;

        if (coinPrefab != null)
        {
            for (int i = 0; i < coinAmount; i++)
            {
                GameObject newCoin = Instantiate(coinPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                Coin coinScript = newCoin.GetComponent<Coin>();
                if (coinScript != null)
                {
                    Vector2 flatOffset = Random.insideUnitCircle * 3f;
                    Vector3 randomOffset = new Vector3(flatOffset.x, 0f, flatOffset.y);
                    coinScript.MoveToOffset(transform.position + randomOffset);
                }
            }
        }

        if (burstParticle != null)
        {
            ParticleSystem p = Instantiate(burstParticle, transform.position, Quaternion.identity);
            p.Play();
        }

        StartCoroutine(CleanRoutine());
    }

    private IEnumerator CleanRoutine()
    {
        if (anim != null)
        {
            anim.SetTrigger(animationTrigger);
            yield return new WaitForSeconds(1.5f); 
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador moja la planta (Giro o Agua)"] --> B{"¿Ya fue purificada?"}
    B -- "Sí" --> C["No hacer nada"]
    B -- "No" --> D["Marcar como limpia"]
    D --> E["Soltar monedas de recompensa"]
    E --> F["Mostrar destellos y crecer (Animación)"]
    F --> G["Fin de la interacción"]
```

## 6. Hipervinculos
- [[Coin]]
- [[PlayerController]]
- [[FloraCollider]]
- [[Dirt]]
