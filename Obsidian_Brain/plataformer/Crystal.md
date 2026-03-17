# Crystal

## 1. Planeacion
Los cristales son objetos valiosos y únicos que el jugador debe encontrar para completar el nivel al 100%. A diferencia de las monedas, los cristales son limitados y el juego recuerda permanentemente si ya los has recolectado. Si vuelves a jugar un nivel donde ya conseguiste un cristal, este no aparecerá de nuevo, premiando la exploración minuciosa de los escenarios.

## 2. Algoritmo
1.  **Memoria del juego (Inicio)**: Al comenzar el nivel, el script revisa la memoria de la partida (usando un código de identificación único para cada cristal). Si detecta que ese cristal ya fue recolectado en el pasado, lo desactiva automáticamente para que no vuelva a aparecer.
2.  **Detección de recolección**: El script espera a que el personaje del jugador toque directamente el cristal.
3.  **Proceso de obtención**:
    *   **Registro**: Informa al sistema central del nivel que se ha conseguido un cristal especial.
    *   **Guardado**: Inmortaliza en la memoria del juego que este cristal específico ya ha sido reclamado.
4.  **Efectos visuales y sonoros**:
    *   Crea un destello de luz intenso para marcar la importancia del objeto.
    *   Reproduce un sonido cristalino y único.
    *   Finalmente, el cristal se desvanece del mundo.

## 3. Pseudocodigo
```pseint
Proceso Crystal
    Definir IDUnica <- "Nivel1_Cristal3"
    
    Al Iniciar:
        Si YaEstaGuardadoEnMemoria(IDUnica) Entonces
            HacerInvisible()
        FinSi
    Fin Al Iniciar

    Subproceso AlTocarJugador()
        SumarCristalEspecial()
        GuardarEnMemoriaPermanente(IDUnica)
        MostrarLuzBrillante()
        ReproducirSonidoDeGema()
        BorrarCristalDeLaEscena()
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class Crystal : MonoBehaviour
{
    public GameObject pickupEffect;
    public string uniqueID;
    public bool keepActiveForTesting;

    private void Start()
    {
        uniqueID = SceneManager.GetActiveScene().name + uniqueID;

        if(PlayerPrefs.HasKey(uniqueID))
        {
            if(PlayerPrefs.GetInt(uniqueID) == 1)
            {
                gameObject.SetActive(false);
            }
        }

#if UNITY_EDITOR
        if(keepActiveForTesting) gameObject.SetActive(true);
#endif
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            LevelManager.instance.GetCrystal();
            if (pickupEffect != null)
            {
                Instantiate(pickupEffect, transform.position, Quaternion.identity);
            }
            PlayerPrefs.SetInt(uniqueID, 1);
            AudioManager.instance.PlaySFX(5);
            Destroy(gameObject);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del nivel"] --> B{"¿Ya fue recolectado antes?"}
    B -- "Sí" --> C["Desactivar cristal (no aparece)"]
    B -- "No" --> D["Mostrar cristal en el escenario"]
    
    E["Jugador encuentra el cristal"] --> F["Registrar hallazgo en la memoria"]
    F --> G["Sumar al contador de cristales especiales"]
    G --> H["Reproducir efectos de luz y sonido especial"]
    H --> I["Eliminar cristal del mapa"]
```

## 6. Hipervinculos
- [[LevelManager]]
- [[AudioManager]]
- [[Coin]]
