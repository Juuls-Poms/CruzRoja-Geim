# MainMenu

## 1. Planeación
**Descripción Mínima:** Administrador global y root de interacciones del Nivel "Main Menu" físico exterior (Controles UI y Nueva Partida).
**Explicación Escrita:** Gestiona la lógica principal de la pantalla de título (escena). Determina si existe una partida salvada preguntando a la base de datos `PlayerPrefs` por la llave `"GameStarted"`. Si la encuentra activa el polémico botón oculto de `Continue`. Provee funciones llamadas desde botones UI (`UnityEvents`) para empezar nuevas cruzadas borrando salvados `NewGame`, saltar a selectores de niveles y salir cerrando el aplicativo. Además dispone de una minianimación `VillageRoutine` que intercepta al jugador y lo mueve en una caminata forzosa hacia la sección de la Aldea.

## 2. Algoritmo
1. **`Start`**: Activa la canción #3 `AudioManager.instance.PlayMusic(3)`. Revisa la base de datos; si la string int "GameStarted" tiene valor == 1 entonces habilita visible el componente `continueButton`.
2. **`GoToVillage`**: Corrutina cinemática atracada al botón de ir a la Villa. Interrumpe al `PlayerController` poniendo `stopMoving = true`. Fuerza el componente base `charCon.Move` trazándole el delta hacia el Destino `villageTarget` incrementándole un poco de profundidad para efecto 3D. Acciona la animación general de salto `anim.SetTrigger("Jump")` y activa a la cámara forzosamente a seguirlo. Resuelve regresándole movilidad al jugador al transcurrir dos segundos de delay total de la película.
3. **`NewGame`**: Evento destructivo. Detona `PlayerPrefs.DeleteAll()` demoliendo toda progresión del dispositivo. Restaura la llave Start de modo inaugural, setea nivel principal a cargar (`CurrentLevel = firstLevel`) y comanda al `SceneManager` empezar en blanco.
4. **`Continue`**: Invocable que instruye al SceneManager ir derecho a `levelSelect`.
5. **`QuitGame`**: `Application.Quit()` con apunte a consola.

## 3. Pseudocódigo
```pseint
Proceso MainMenu
    Definir NivelPrimero, NivelSeleccion, BotonContinuar

    Al Iniciar:
        Si PreferenciaExiste("GameStarted") == 1 Entonces
            BotonContinuar.Visible(Verdadero)
        FinSi
        Musica.Reproducir(3)
    Fin Al Iniciar

    Metodo BotonJugarNuevaPartida():
        BorrarAbsolutamenteTodosLosDatosDispositivo()
        MarcarComo("GameStarted", Si)
        MarcarComo("CurrentLevel", NivelPrimero)
        CargarEscena(NivelPrimero)
    Fin Metodo

    Metodo BotonGoToVillage(): // Viaje 2 segundos animado
        Jugador = EncontrarCuerpoDelPlayer()
        DeshabilitarMovimientoSubjetivo(Jugador)
        DesplazarCuerpoFisico(Jugador, DestinoVilla)
        ReproducirAnimacionSalto(Jugador)
        Esperar 2 Segundos
        ReactivarControles(Jugador)
    Fin Metodo

    Metodo Continuar() Y Metodo Salir() ...
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // ... [Headers setup]

    void Start()
    {
        if(PlayerPrefs.HasKey("GameStarted"))
        {
            if(PlayerPrefs.GetInt("GameStarted") == 1)
            {
                continueButton.SetActive(true);
            }
        }

        AudioManager.instance.PlayMusic(3);
    }

    public void GoToVillage()
    {
        StartCoroutine(VillageRoutine());
    }

    private IEnumerator VillageRoutine()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) yield break;

        player.stopMoving = true;

        if (villageTarget != null)
        {
            Vector3 dest = villageTarget.position;
            dest.z += 0.03f;
            player.charCon.Move(dest - player.transform.position);
        }

        if (player.anim != null)
            player.anim.SetTrigger("Jump");

        if (cameraController != null)
            cameraController.enabled = true;

        yield return new WaitForSeconds(2f);

        player.stopMoving = false;
    }

    public void NewGame()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("GameStarted", 1);
        PlayerPrefs.SetString("CurrentLevel", firstLevel);
        SceneManager.LoadScene(firstLevel);
    }
    
    // Continue(), QuitGame() ...
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start Nivel] --> B{¿PlayerPrefs.GameStarted == 1?}
    B -- Sí --> C[Activar Botón Continuar]
    B -- No --> D[Obviar]
    
    D --> E[Arrancar Musica del Menu Track 3]
    
    F[Click-> NewGame] --> G[Borrar Disco Completo]
    G --> H[Reparar Save File Basico First level]
    H --> I[Montar Escena Uno SceneManager.LoadScene]
    
    J[Click-> GoToVillage Botón] --> K[Inmovilizar Player con stopMoving]
    K --> L[Moverlo como un titere un poco en Z]
    L --> M[Trigger Jump Animator]
    M --> N[Esperar 2s con Yield Return]
    N --> P[Devolverle Vida al stopMoving = false]
```

## 6. Hipervínculos
- [[AudioManager]]
- [[PlayerController]]
- [[CameraController]]
