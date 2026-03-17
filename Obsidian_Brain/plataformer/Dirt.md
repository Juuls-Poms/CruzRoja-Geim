# Dirt

## 1. Planeacion
Este script controla las manchas de barro que ensucian el escenario. Su función principal es reaccionar al agua (ya sea por el giro del personaje o por disparos directos), cambiando su color gradualmente hasta quedar limpia. Como recompensa por el trabajo del jugador, la mancha suelta monedas, activa efectos visuales y suma puntos al progreso de las misiones globales.

## 2. Algoritmo
1.  **Estado inicial**: Al aparecer en el escenario, la mancha identifica su material y color original.
2.  **Activación de limpieza**: El script espera a ser tocado por el "giro de agua" del jugador o a recibir un impacto de agua a distancia.
3.  **Proceso de purificación**:
    *   **Transición visual**: El color de la mancha cambia suavemente de marrón a blanco durante un tiempo determinado.
    *   **Generación de recompensas**: Al terminar de limpiarse, el script crea monedas físicas que saltan en direcciones aleatorias.
    *   **Efectos finales**: Activa una nube de partículas de éxito y envía una señal al sistema de misiones (`UIMissions`).
4.  **Limpieza del sistema**: Finalmente, la mancha se elimina del mundo para ahorrar recursos del juego.

## 3. Pseudocodigo
```pseint
Proceso Dirt
    Definir ColorOriginal, TiempoLimpieza, IsLimpiando

    Al Tocar(Objeto):
        Si Objeto Es Agua Y No IsLimpiando Entonces
            IsLimpiando <- Verdadero
            IniciarCorrutinaLimpieza()
        FinSi
    Fin Al Tocar

    Subproceso IniciarCorrutinaLimpieza()
        Mientras TiempoTranscurrido < TiempoLimpieza Hacer
            InterpolarColor(ColorOriginal, Blanco)
            EsperarFrame()
        Fin Mientras
        
        CrearMonedasAleatorias(5)
        ActivarParticulasExito()
        AvisarMisionCumplida()
        EsperarSegundos(1)
        DestruirObjeto()
    Fin Subproceso
FinProceso
```

## 4. Código

#### #Funcion_Start
#### #Funcion_OnTriggerEnter
#### #Funcion_CleanDirt
#### #Funcion_StartCleaning
#### #Corrutina_CleanRoutine
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dirt : MonoBehaviour
{
    [Header("Settings")]
    public float cleanDuration = 2f; 
    public GameObject coinPrefab;     
    public ParticleSystem completedParticle;

    private bool isCleaning = false;
    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) originalColor = rend.material.color;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCleaning) return;
        if (other.CompareTag("Player") && (other.isTrigger || other is SphereCollider))
        {
            StartCleaning();
        }
    }

    public void CleanDirt()
    {
        if (!isCleaning) StartCleaning();
    }

    private void StartCleaning()
    {
        isCleaning = true;
        StartCoroutine(CleanRoutine());
    }

    private IEnumerator CleanRoutine()
    {
        float elapsed = 0f;
        while (elapsed < cleanDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / cleanDuration);
            if (rend != null) rend.material.color = Color.Lerp(originalColor, Color.white, t);
            yield return null;
        }

        if (coinPrefab != null)
        {
            for (int i = 0; i < 5; i++)
            {
                GameObject newCoin = Instantiate(coinPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                Coin coinScript = newCoin.GetComponent<Coin>();
                if (coinScript != null)
                {
                    Vector2 flatOffset = Random.insideUnitCircle * 3f;
                    coinScript.MoveToOffset(transform.position + new Vector3(flatOffset.x, 0f, flatOffset.y));
                }
            }
        }

        if (completedParticle != null) Instantiate(completedParticle, transform.position, Quaternion.identity).Play();
        if (UIMissions.instance != null) UIMissions.instance.OnDirtCleaned();

        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Detección de agua o contacto"] --> B{"¿Ya se está limpiando?"}
    B -- "Sí" --> C["Ignorar acción"]
    B -- "No" --> D["Comenzar limpieza (Bloquear re-entrada)"]
    D --> E["Transición de color (Marrón -> Blanco)"]
    E --> F{"¿Limpieza completada?"}
    F -- "No" --> E
    F -- "Sí" --> G["Instanciar 5 monedas con dispersión"]
    G --> H["Activar efecto de partículas de limpieza"]
    H --> I["Actualizar contador en UIMissions"]
    I --> J["Esperar 1 segundo y Autodestruirse"]
```

## 6. Hipervinculos
- [[PlayerController]]
- [[Coin]]
- [[UIMissions]]
