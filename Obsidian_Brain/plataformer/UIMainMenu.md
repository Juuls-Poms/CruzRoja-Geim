# UIMainMenu

## 1. Planeación
**Descripción Mínima:** Administrador de aparición única de UI y de la transición introductoria hacia la "Villa".
**Explicación Escrita:** Este script es una pieza clave para la experiencia inicial del juego de Plataformas. El `UIMainMenu` se activa cuando se arranca la aplicación (evitando duplicarse en cargas futuras gracias a la configuración de estáticos con `showOnlyOncePerGame`). Bloquea la interacción del `PlayerController` mientras se le presenta el menú (Play). Cuando se presiona el botón, invoca una co-rutina encargada de reproducir una cinemática a través del componente `PlayableDirector` (Timeline de Unity). Simúltaneamente, en código, interpola suavemente por tres segundos al jugador (`Lerp/Slerp`) hacia su posición de "Aparición en la Villa" (`villageSpawnPoint`) guardando en `PlayerPrefs` que ya ha iniciado partida ahí para reubicarse al recargar, hasta que, finalmente, devuelve el control en el fotograma último apagando la UI.

## 2. Algoritmo
1. **Configuración Inicial Estática (`ResetStatic`)**: Anotado con `RuntimeInitializeOnLoadMethod` para asegurar que la bandera de siembra `hasShownMainMenu` vuelva a ser falsa si Unity recarga en Editor. 
2. **`Awake`**: Evalúa si el bool estático revela que este menú ya fue mostrado en otra iteración; si fue así, se "auto-destruye" desactivándose.
3. **`Start`**: Activa la bandera `hasShownMainMenu = true`. Encuentra al `PlayerController` y deshabilita temporalmente su script `enabled = false` para que no se mueva bajo el menú.
4. **`GoToVillage`**: Método público acoplado al botón "Play", arranca la función temporizada `VillageTransitionRoutine`.
5. **`VillageTransitionRoutine`**:
   - Intercambia el clip `playableAsset` del director principal (`mainDirector`) poniendo la cinemática de vuelo, y la reproduce (`Play`).
   - Salva la posición del `villageSpawnPoint` fraccionado en 3 flotantes dentro de `PlayerPrefs` ("VillageSpawn_X/Y/Z") y pone la variable usoVillageSpawn a 1.
   - Pone `enabled = false` al `CharacterController` para prever fallos de colisiones mientras interpola matemáticamente (`SmoothStep`).
   - Durante 3 segundos (`duration`) realiza un `Vector3.Lerp` y un `Quaternion.Slerp` para atraer la cámara y el peón al campamento sin cortes.
   - Restablece el control, apaga el Timeline al acabar, y desaparece por fin los paneles del menú activándose de vuelta el `PlayerController`. 

## 3. Pseudocódigo
```pseint
Proceso UIMainMenu
    VariableGlobal Estatica Mostrado = Falso
    Definir DirectorCinematico, PuntoVilla
    
    Al Iniciar:
        Si Mostrado Es Verdadero Entonces
            DesactivarEsteGameObject() // Solo para el 1er arranque
        Sino
            Mostrado <- Verdadero
            DeshabilitarMovimientoDeJugador(Jugador)
        FinSi
    Fin Al Iniciar

    Metodo BotonJugarIrAVilla()
        IniciarTransicionDePaso()
    Fin Metodo

    Subproceso IniciarTransicionDePaso()
        DirectorCinematico.ReproducirAssetDespeque()
        
        GuardarPuntoCargaEnDisco("VillageSpawn", PuntoVilla.Posicion)
        FijarEstado("UsoVillageSpawn", 1)
        
        DesactivarFisicasControles(Jugador)
        Definir TiempoTranscurrido = 0
        Definir DuracionDeViaje = 3.0 Segundos
        
        Mientras (TiempoTranscurrido < DuracionDeViaje) Hacer
            Definir Ritmo = SuaveInterpolacion(TiempoTranscurrido / Duracion)
            Jugador.Mover(Ritmo, DesdePuntoA, HastaPuntoVilla)
            EsperarAlSiguienteFrame()
        Fin Mientras
        
        Jugador.Forzar(PuntoVilla.Posicion)
        ReactivarFisicasControles(Jugador)
        
        DesactivarEsteGameObject()
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class UIMainMenu : MonoBehaviour
{
    [Header("Menu Tracking")]
    [Tooltip("If true, this menu will only show once per application run.")]
    public bool showOnlyOncePerGame = true;

    [Header("Village Transition")]
    public PlayableDirector mainDirector;
    public PlayableAsset goToVillageAsset;
    public Transform villageSpawnPoint;

    private static bool hasShownMainMenu = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        hasShownMainMenu = false;
    }

    private void Awake()
    {
        if (showOnlyOncePerGame)
        {
            if (hasShownMainMenu)
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void Start()
    {
        if (showOnlyOncePerGame)
        {
            hasShownMainMenu = true;
        }

        // Disable PlayerController while the Main Menu is active
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = false;
        }
    }

    /// <summary>
    /// Called by the "Village" UI Button.
    /// </summary>
    public void GoToVillage()
    {
        StartCoroutine(VillageTransitionRoutine());
    }

    private IEnumerator VillageTransitionRoutine()
    {
        // 1. Swap the asset on the director and play it
        if (mainDirector != null && goToVillageAsset != null)
        {
            mainDirector.playableAsset = goToVillageAsset;
            mainDirector.Play();
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        CameraController cam = FindObjectOfType<CameraController>();

        // 2. Set the persistent spawn position for when returning to this scene
        if (villageSpawnPoint != null)
        {
            PlayerPrefs.SetFloat("VillageSpawn_X", villageSpawnPoint.position.x);
            PlayerPrefs.SetFloat("VillageSpawn_Y", villageSpawnPoint.position.y);
            PlayerPrefs.SetFloat("VillageSpawn_Z", villageSpawnPoint.position.z);
            PlayerPrefs.SetInt("UseVillageSpawn", 1);
            PlayerPrefs.Save();
            
            if (player != null)
            {
                if (player.charCon != null) player.charCon.enabled = false;
                
                Vector3 startPos = player.transform.position;
                Quaternion startRot = player.transform.rotation;
                
                float elapsed = 0f;
                float duration = 3f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                    
                    player.transform.position = Vector3.Lerp(startPos, villageSpawnPoint.position, t);
                    player.transform.rotation = Quaternion.Slerp(startRot, villageSpawnPoint.rotation, t);
                    
                    if(cam != null) cam.SnapToTarget();
                    
                    yield return null;
                }

                player.transform.position = villageSpawnPoint.position;
                player.transform.rotation = villageSpawnPoint.rotation;

                if (player.charCon != null) player.charCon.enabled = true;
                player.enabled = true; // Activa el player controller solo cuando termine de moverse
            }
            else
            {
                yield return new WaitForSeconds(3f);
            }
        }
        else
        {
            yield return new WaitForSeconds(3f);
        }

        // 4. Deactivate timeline and this menu
        if (mainDirector != null)
        {
            mainDirector.gameObject.SetActive(false);
        }
        
        gameObject.SetActive(false);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Awake] --> B{¿showOnlyOncePerGame == true?}
    B -- Sí --> C{¿hasShownMainMenu?}
    C -- Sí --> D[gameObject.SetActive false]
    C -- No --> E[Continuar]
    
    F[Start] --> G[Deshabilitar PlayerController]
    
    H[Boton Click GoToVillage] --> I[Lanzar VillageTransitionRoutine]
    
    I --> J[Reproducir Timeline = goToVillageAsset]
    J --> K[Guardar XYZ en PlayerPrefs = villageSpawnPoint]
    K --> L[Desactivar Componentes Fisicos CharacterController]
    L --> M[Bucle 3 Segundos Lerp/Slerp Hacia Destino]
    M --> N[Esperar]
    N --> O[Reactivar Physical Controllers y Movimiento Del Jugador]
    O --> P[Auto Destruirse/Ocultarse Menu]
```

## 6. Hipervínculos
- [[PlayerController]]
- [[CameraController]]
