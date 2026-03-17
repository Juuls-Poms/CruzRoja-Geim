# UIController

## 1. Planeación
Este script actúa como el controlador maestro para los elementos de Interfaz de Usuario (UI) dentro del nivel. Gestiona el "fade" a pantalla negra (fundidos de entrada y salida), actualiza la visualización de la vida del jugador, rastrea estadísticas como monedas/cristales, y gestiona el sistema de pausa y transiciones hacia otras escenas (como el menú principal y la selección de niveles).

## 2. Algoritmo
1. **Manejo de Instancia (`Awake`)**: Se asigna a sí mismo en `instance` para que otros scripts lo accedan libremente.
2. **Ciclo `Update`**:
   - Ajusta suavemente (Mathf.MoveTowards) la opacidad de la pantalla (fadeScreen) para los fundidos.
   - Observa si el jugador pulsa la tecla `Escape` y llama a la lógica de Pausa.
3. **Control de Fundido (`FadeToBlack` / `FadeFromBlack`)**: 
   - Cambia las banderas lógicas (isFadingToBlack, isFadingFromBlack) encargadas de alterar la opacidad de la pantalla en `Update`.
4. **Actualización de Vida (`UpdateHealthDisplay`)**: 
   - Actualiza el texto con la vida actual en formato "x/Y".
   - Modifica el valor máximo y actual del Slider de la UI extrayéndolos del `PlayerHealthController`.
5. **Control de Pausa (`PauseUnpause`)**:
   - Activa o desactiva la pantalla de pausa.
   - Libera el candado al cursor del ratón.
   - Pone `Time.timeScale` a 0 para congelar el juego y a 1 para reanudar.
6. **Manejo de Escenas**:
   - `GoToMainMenu`: Reanuda el tiempo y carga el menú principal.
   - `GoToLevelSelect`: Reanuda el tiempo y carga el menú de selección de niveles.

## 3. Pseudocódigo (PSeInt)
```pseint
Algoritmo UIController_Logica
    // Ciclo de Bucle
    Mientras JuegoCorriendo Hacer
        Si isFadingToBlack Entonces
            pantallaOpacidad <- MoverHacia(pantallaOpacidad, 1, velocidad*Tiempo)
        FinSi
        Si isFadingFromBlack Entonces
            pantallaOpacidad <- MoverHacia(pantallaOpacidad, 0, velocidad*Tiempo)
        FinSi
        
        Si TeclaPresionada(Escape) Entonces
            PauseUnpause()
        FinSi
    FinMientras
    
    Funcion PauseUnpause()
        pantallaPausa.Activo <- NO pantallaPausa.Activo
        Si pantallaPausa.Activo Entonces
            MostrarCursor()
            Tiempo.Escala <- 0  // Congelar juego
        Sino
            OcultarCursor()
            Tiempo.Escala <- 1  // Reanudar
        FinSi
    FinFuncion

    Funcion UpdateHealthDisplay(salud)
        textoVida <- "Health: " + salud + "/" + MaxVida
        sliderVida.valor <- salud
    FinFuncion
FinAlgoritmo
```

## 4. Código (Chunks)
```csharp
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    // === CHUNK 1: Instancia y Referencias ===
    public static UIController instance;

    public Image fadeScreen;
    private bool isFadingToBlack, isFadingFromBlack;
    public float fadeSpeed = 2f;

    public Slider healthSlider;
    public TMP_Text healthText, timeText;
    public TMP_Text coinText, crystalText;

    public GameObject pauseScreen;
    public string mainMenu, levelSelect;

    private void Awake()
    {
        instance = this;
    }

    // === CHUNK 2: Ciclo Principal Update ===
    void Update()
    {
        if(isFadingToBlack)
        {
            fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b,
                Mathf.MoveTowards(fadeScreen.color.a, 1f, fadeSpeed * Time.deltaTime));
        }

        if(isFadingFromBlack)
        {
            fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b,
                Mathf.MoveTowards(fadeScreen.color.a, 0f, fadeSpeed * Time.deltaTime));
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            PauseUnpause();
        }
    }

    // === CHUNK 3: Controles de Fundido ===
    public void FadeToBlack()
    {
        isFadingToBlack = true;
        isFadingFromBlack = false;
    }

    public void FadeFromBlack()
    {
        isFadingToBlack = false;
        isFadingFromBlack = true;
    }

    // === CHUNK 4: Interfaz de Jugador ===
    public void UpdateHealthDisplay(int health)
    {
        healthText.text = "Health: " + health + "/" + PlayerHealthController.instance.maxHealth;
        healthSlider.maxValue = PlayerHealthController.instance.maxHealth;
        healthSlider.value = health;
    }

    // === CHUNK 5: Menús y Escenas ===
    public void PauseUnpause()
    {
        pauseScreen.SetActive(!pauseScreen.activeSelf);

        if(pauseScreen.activeSelf)
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
        } else
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 1f;
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenu);
    }

    public void GoToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSelect);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Awake] --> B[Establecer instance Singleton]
    C[Update] --> D{isFadingToBlack?}
    D -- Sí --> E[Interpolar Opacidad a 1]
    D -- No --> F{isFadingFromBlack?}
    F -- Sí --> G[Interpolar Opacidad a 0]
    C --> H{Pulsa Escape?}
    H -- Sí --> I[PauseUnpause]
    
    J[PauseUnpause] --> K[Alternar Menu Pausa]
    K --> L{Menu Activo?}
    L -- Sí --> M[Escala de tiempo = 0]
    L -- No --> N[Escala de tiempo = 1]

    O[UpdateHealthDisplay] --> P[Actualiza healthText]
    P --> Q[Actualiza maxValue de healthSlider]
    Q --> R[Actualiza value de healthSlider]
```

## 6. Hipervínculos
* [[PlayerHealthController]]
