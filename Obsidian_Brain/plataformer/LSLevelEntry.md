# LSLevelEntry

## 1. Planeacion
Script que representa un punto de entrada a un nivel en el mapa de Selección de Nivel. Gestiona las condiciones de desbloqueo (basadas en cristales), la carga de la escena correspondiente y el guardado de la posición del jugador en el mapa para cuando regrese de jugar.

## 2. Algoritmo
1.  **Condición de Desbloqueo (Start)**: Verifica si el jugador posee la cantidad de cristales requerida (`crystalsRequired`) consultando el `LevelManager`. Activa o desactiva los elementos visuales del punto en el mapa según el resultado.
2.  **Persistencia de Posición (Start)**: Si el nombre de este nivel coincide con `"CurrentLevel"` en `PlayerPrefs`, teletransporta al jugador y a la cámara a esta posición para que el jugador empiece donde lo dejó.
3.  **Detección de Interacción (TriggerEnter/Exit)**:
    *   Al entrar, permite la carga del nivel (`canLoadLevel = true`) y pide al `LevelSelectController` mostrar el cuadro de información con el nombre del nivel y el requisito de entrada.
    *   Al salir, deshabilita la carga y oculta el cuadro.
4.  **Carga de Nivel (Update/LoadLevelCo)**:
    *   Si se presiona "Jump" y el nivel es accesible, inicia una corrutina de carga.
    *   La corrutina detiene al jugador, hace un fundido a negro (Fade), reproduce sonido y carga la escena después de una breve espera.
    *   Guarda el nombre del nivel en `PlayerPrefs` como el nuevo `"CurrentLevel"`.

## 3. Pseudocodigo
```text
Clase LSLevelEntry
    Variables levelName, displayName
    Variables crystalsRequired
    Variable levelUnlocked (Booleano)

    Inicio Metodo Start
        Si CristalesActuales < crystalsRequired Entonces
            levelUnlocked = FALSO
        Sino
            levelUnlocked = VERDADERO
        Fin Si

        Configurar visuales del mapa (Activo/Inactivo)

        Si este nivel fue el ultimo jugado Entonces
            Mover Jugador a esta posicion
            Snap de Cámara a esta posicion
        Fin Si
    Fin Metodo

    Inicio Metodo Update
        Si canLoadLevel Y se presiona Salto Entonces
            CargarNivel()
        Fin Si
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LSLevelEntry : MonoBehaviour
{
    public string levelName, displayName;
    public GameObject mapPointActive, mapPointInactive;
    private bool canLoadLevel, levelLoading;
    public int crystalsRequired;
    private bool levelUnlocked;

    void Start()
    {
        if(crystalsRequired > 0 && LevelManager.instance.currentCrystals < crystalsRequired)
        {
            levelUnlocked = false;
        } else
        {
            levelUnlocked = true;
        }

        mapPointActive.SetActive(levelUnlocked);
        mapPointInactive.SetActive(!levelUnlocked);

        if (PlayerPrefs.GetString("CurrentLevel") == levelName)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            player.charCon.Move(transform.position - player.transform.position);

            FindObjectOfType<CameraController>().SnapToTarget();

            LevelManager.instance.respawnPoint = transform.position;
        }
    }

    void Update()
    {
        if(canLoadLevel && Input.GetButtonDown("Jump") && !levelLoading)
        {
            levelLoading = true;
            StartCoroutine(LoadLevelCo());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            canLoadLevel = true;
            LevelSelectController.instance.ShowLevelInfoBox();
            LevelSelectController.instance.levelText.text = displayName;

            if(levelUnlocked)
            {
                LevelSelectController.instance.actionText.text = "Press Jump To Enter";
            } else
            {
                LevelSelectController.instance.actionText.text = crystalsRequired.ToString() + " Crystals required to unlock";
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "Player")
        {
            canLoadLevel = false;
            LevelSelectController.instance.HideLevelInfoBox();
        }
    }

    public IEnumerator LoadLevelCo()
    {
        FindObjectOfType<PlayerController>().stopMoving = true;
        UIController.instance.FadeToBlack();

        AudioManager.instance.PlaySFX(9);

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(levelName);
        PlayerPrefs.SetString("CurrentLevel", levelName);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Jugador entra en el Punto de Nivel] --> B[Mostrar InfoBox de Selección]
    B --> C{¿Nivel Desbloqueado?}
    C -->|Si| D[Permitir Cargar Nivel]
    C -->|No| E[Mostrar Cristales Requeridos]
    
    F[Presionar Botón de Salto] --> G{¿Puede Cargar?}
    G -->|Si| H[Efectos de Carga y Fade]
    H --> I[Guardar 'CurrentLevel' en PlayerPrefs]
    I --> J[Cargar Escena del Nivel]
```

## 6. Hipervinculos
- [[LevelSelectController]]
- [[LevelManager]]
- [[UIController]]
- [[PlayerController]]
- [[LSBridge]]
