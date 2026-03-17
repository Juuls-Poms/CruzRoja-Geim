# UIMainMenu

## 1. Planeación
Este script se encarga de controlar el menú principal que aparece al abrir el juego (el cual se asegura de que solo se muestre una vez por sesión). Sirve también como puente para realizar transiciones hacia la "Villa" (el hub principal del juego), desactivando el control del jugador durante la navegación y moviéndolo a una posición de inicio preestablecida usando un efecto cinemático. 

## 2. Algoritmo
1. **Inicialización Mantenida (`ResetStatic`)**: Se asegura de que la variable estática de mostrado del menú se reinicie al cargar la aplicación.
2. **Despertar (`Awake`)**: Verifica si el menú ya se mostró en el juego; si es así, se desactiva por completo.
3. **Inicio (`Start`)**:
   - Marca que el menú ya ha sido mostrado en esta sesión.
   - Busca al `PlayerController` del nivel y lo desactiva.
4. **Método `GoToVillage`**: Es invocado por un botón en la UI para iniciar la corrutina de transición hacia la Villa.
5. **Corrutina `VillageTransitionRoutine`**:
   - Activa una cinemática con `PlayableDirector`.
   - Busca referencias del jugador y de la cámara principal.
   - Guarda coordenadas persistentes (`PlayerPrefs`) del punto de aparición en la villa.
   - Si el jugador existe, lo desactiva y lo interpola suavemente (movimiento lerp) hacia el punto de aparición de la villa durante 3 segundos. Al mismo tiempo asocia la vista de la cámara.
   - Traslada y activa nuevamente al jugador.
   - Desactiva la cinemática y la misma interfaz del menú principal.

## 3. Pseudocódigo (PSeInt)
```pseint
Algoritmo UIMainMenu_Comportamiento
    Definir hasShownMainMenu Como Logico
    // Al despertar
    Si mostrarSoloUnaVez Y hasShownMainMenu Entonces
        Desactivar_Objeto()
    FinSi

    // Al Iniciar
    Si mostrarSoloUnaVez Entonces
        hasShownMainMenu <- Verdadero
    FinSi
    jugador <- Buscar(PlayerController)
    Si jugador existe Entonces
        Desactivar(jugador)
    FinSi

    // Accion del botón Village
    Funcion IrAVilla()
        IniciarCorrutina(TransicionVilla)
    FinFuncion

    // Corrutina de la transicion
    Funcion TransicionVilla()
        ReproducirCinematica()
        GuardarPosicionEnPlayerPrefs(spawnPoint)
        jugador <- Buscar(PlayerController)
        DeshabilitarColisiones(jugador)
        
        Mientras tiempo < 3 Segundos Hacer
            InterpolarPosicion(jugador.posicion, spawnPoint.posicion)
            EsperarFrame()
        FinMientras
        
        HabilitarColisiones(jugador)
        DesactivarCinematica()
        DesactivarMenu()
    FinFuncion
FinAlgoritmo
```

## 4. Código (Chunks)
```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class UIMainMenu : MonoBehaviour
{
    // === CHUNK 1: Variables de Control y Referencias ===
    [Header("Menu Tracking")]
    public bool showOnlyOncePerGame = true;

    [Header("Village Transition")]
    public PlayableDirector mainDirector;
    public PlayableAsset goToVillageAsset;
    public Transform villageSpawnPoint;

    private static bool hasShownMainMenu = false;

    // === CHUNK 2: Reset Estático ===
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        hasShownMainMenu = false;
    }

    // === CHUNK 3: Gestión del Ciclo de Vida ===
    private void Awake()
    {
        if (showOnlyOncePerGame && hasShownMainMenu)
            gameObject.SetActive(false);
    }

    private void Start()
    {
        if (showOnlyOncePerGame) hasShownMainMenu = true;

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.enabled = false;
    }

    // === CHUNK 4: Interfaz y Transición ===
    public void GoToVillage()
    {
        StartCoroutine(VillageTransitionRoutine());
    }

    private IEnumerator VillageTransitionRoutine()
    {
        if (mainDirector != null && goToVillageAsset != null)
        {
            mainDirector.playableAsset = goToVillageAsset;
            mainDirector.Play();
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        CameraController cam = FindObjectOfType<CameraController>();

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
                player.enabled = true;
            }
            else yield return new WaitForSeconds(3f);
        }
        else yield return new WaitForSeconds(3f);

        if (mainDirector != null) mainDirector.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Script UIMainMenu] --> B{showOnlyOncePerGame?}
    B -- Sí --> C{hasShownMainMenu?}
    C -- Sí --> D[Desactivar Menú Objeto]
    C -- No --> E[Setear hasShownMainMenu]
    B -- No --> E
    E --> F[Encontrar jugador]
    F --> G[Deshabilitar jugador]
    
    H[Boton GoToVillage] --> I[Iniciar VillageTransitionRoutine]
    I --> J[Reproducir PlayableDirector]
    J --> K[Encontrar Player y Camera]
    K --> L[Guardar Spawn en PlayerPrefs]
    L --> M[Desactivar charCon de Jugador]
    M --> N[Interpolar pos/rot durante 3 segs]
    N --> O[Activar charCon de Jugador]
    O --> P[Desactivar PlayableDirector y Menú]
```

## 6. Hipervínculos
* [[PlayerController]]
* [[CameraController]]
