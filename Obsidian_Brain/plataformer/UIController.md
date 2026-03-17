# UIController

## 1. Planeacion
Este script es el panel de control visual para el modo plataforma. Se encarga de mostrarte cuánta vida te queda, cuántas monedas has recolectado y de oscurecer la pantalla cuando entras o sales de un nivel. También es el responsable de detener el tiempo cuando presionas la tecla de escape, permitiéndote pausar el juego para tomar un respiro o volver al menú principal.

## 2. Algoritmo
1.  **Vigilancia de estados**: El script revisa constantemente si debe oscurecer o aclarar la pantalla (efecto Fade) para dar una transición suave entre escenas.
2.  **Control de salud**: Recibe información del jugador y actualiza la barra de vida (Slider) y el texto numérico en pantalla para que sepas exactamente cuánto daño has recibido.
3.  **Sistema de pausa**: Cuando presionas la tecla Escape, el script detiene el reloj del juego (poniendo la velocidad de tiempo en cero) y muestra el menú de pausa, liberando también el cursor del mouse para que puedas seleccionar opciones.
4.  **Navegación**: Proporciona los botones necesarios para viajar rápidamente al menú principal o a la pantalla de selección de niveles, asegurándose siempre de restablecer el tiempo antes de cambiar de escena.

## 3. Pseudocodigo
```pseint
Proceso UIController
    Definir PantallaNegra, BarraVida, TextoVida
    Definir MenuPausa, EscenaMenu, EscenaNiveles

    Al Iniciar:
        GuardarReferenciaPropia()
    Fin Al Iniciar

    Cada Frame (Update):
        ProcesarEfectoOscurecimiento()
        Si PresionaTecla(Escape) Entonces
            AlternarPausa()
        FinSi
    Fin Cada Frame

    Funcion ActualizarVida(ValorVida)
        AjustarSlider(ValorVida)
        ActualizarTexto(ValorVida)
    Fin Funcion

    Funcion AlternarPausa()
        InvertirVisibilidad(MenuPausa)
        Si MenuPausaVisible Entonces
            PonerTiempoEnCero()
        Sino
            PonerTiempoNormal()
        FinSi
    Fin Funcion
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public static UIController instance;

    private void Awake()
    {
        instance = this;
    }

    public Image fadeScreen;
    private bool isFadingToBlack, isFadingFromBlack;
    public float fadeSpeed = 2f;

    public Slider healthSlider;
    public TMP_Text healthText, timeText;
    public TMP_Text coinText, crystalText;
    public GameObject pauseScreen;
    public string mainMenu, levelSelect;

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

    public void UpdateHealthDisplay(int health)
    {
        healthText.text = "Health: " + health + "/" + PlayerHealthController.instance.maxHealth;
        healthSlider.maxValue = PlayerHealthController.instance.maxHealth;
        healthSlider.value = health;
    }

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
    A["Pantalla del Juego (Nivel)"] --> B{"¿Presionó Escape?"}
    B -- "Sí" --> C["Congelar tiempo y mostrar menú de pausa"]
    B -- "No" --> D["Seguir jugando"]
    C --> E["Opción: Continuar"]
    C --> F["Opción: Salir al Menú"]
    E --> D
    F --> G["Restablecer tiempo y cargar menú"]
    D --> H["Actualizar vida si el jugador recibe daño"]
    D --> I["Oscurecer pantalla si el nivel termina"]
```

## 6. Hipervinculos
- [[PlayerHealthController]]
- [[LevelManager]]
