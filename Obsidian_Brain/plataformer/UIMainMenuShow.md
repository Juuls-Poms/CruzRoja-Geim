# UIMainMenuShow

## 1. Planeación
**Descripción Mínima:** Orquestador de la pantalla principal visual ("Tableros Físicos en Escena") que maneja interpolaciones de cámara y animador UI.
**Explicación Escrita:** Script atado a "Lienzos incrustados al mundo" o paneles gráficos del Hub de Menú que se revelan u ocultan cuando el Avatar entra/sale de su burbuja interactable. Realiza transiciones suaves mandando cuerdas al `targetAnimator` (Haciendo paneles "deslizarse" por la pantalla con strings). Lo verdaderamente especial es su apropiación forzosa del perfil de cámara `CameraController`; al cruzar el umbral extrae tu configuración de seguimiento base por defecto, la cachea internamente, y te reemplaza el Offset, el encuadre (Look Height Override) y la proximidad para regalarle al jugador un enfoque hiper cinemático perfecto al panel de Opciones/Botones. Al bajarse, resetea matemáticamente los settings como estaban para devolver un gamplay orgánico.

## 2. Algoritmo
1. **`Start`**: Apagado automático del renderizador si existe de primer orden. Captura del Game Object nativo `mainCamController`.
2. **`OnTriggerEnter`**:
   - Etiqueta "Player".
   - Guarda el Transform invasor en una variable `activePlayer` para evitar solapes o triggers falsos de salidas.
   - Pone vida al panel (True).
   - Impulsa el salto hacia el sub-estado del Animador Gráfico `MainMenu Ntr`.
   - Lee el `lookAtHeight`, `verticalLook` y el Vector Local `additionalOffset` del Script Central CameraController salvándolo. Los reemplaza al milímetro por sus variables Inspector `Override`.
3. **`OnTriggerExit`**:
   - Revisa si el desertor concuerda biológicamente con el invasor previo y es Player.
   - Manda dormir al Panel (`SetActive(false)`) simuladamente, y ordena a Unity que transicione el Animador hacia `MainMenu 2` despidiéndose formalmente.
   - Repone y purga las modificaciones de altura y offset en el Controlador Central insertando las Copias maestras guardadas. Invoca función forzosa parpadeante del script Central `SnapToTarget()` para ajustar instantáneos.

## 3. Pseudocódigo
```pseint
Proceso UIMainMenuShow
    Definir LienzoMagico, GestorCamaraCentral
    Definir CacheAlturaA, CacheAlturaB, CacheDesfaseVectorial
    
    Subproceso EnColisionCiega(Invasor)
        Si Invasor Es "Player" Entonces
            Registar(Invasor)
            LienzoMagico.Mostrar()
            LienzoMagico.Animar("Aparezco")
            
            CacheAlturaA <- GestorCamaraCentral.AlturaMira
            ... // Idem offset
            
            GestorCamaraCentral.AlturaMira <- AlteracionMíaParametrizadaA
            ... // Parametros forzosos
        FinSi
    Fin Subproceso

    Subproceso EnSalidaDeColision(Volatil)
        Si Volatil Es El Mismo Invasor Entonces
             BorrarlarIdentidad()
             LienzoMagico.Ocultar()
             LienzoMagico.Animar("Desaparezco")

             GestorCamaraCentral.AlturaMira <- CacheAlturaA
             ... // Regresar original
             
             GestorCamaraCentral.ResaltarYEncuadrarObjetivoParaLimpiar()
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using UnityEngine;

public class UIMainMenuShow : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject panelToShow;

    [Header("Animation")]
    public Animator targetAnimator;
    public string enterAnimation = "MainMenu Ntr";
    public string exitAnimation = "MainMenu 2";

    [Header("Camera Customization")]
    public float lookAtHeightOverride = 2.5f;
    public float verticalLookOverride = 0.5f;
    public Vector3 additionalOffsetOverride = new Vector3(0, 0, 5);
    
    private CameraController mainCamController;
    private float originalLookHeight;
    private float originalVertLook;
    private Vector3 originalAddOffset;
    
    private GameObject activePlayer;

    private void Start()
    {
        if (panelToShow != null) panelToShow.SetActive(false);
        mainCamController = FindObjectOfType<CameraController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            activePlayer = other.gameObject;

            if (panelToShow != null) panelToShow.SetActive(true);
            if (targetAnimator != null) targetAnimator.Play(enterAnimation);

            if (mainCamController != null)
            {
                originalLookHeight = mainCamController.lookAtHeightOffset;
                originalVertLook = mainCamController.verticalLookOffset;
                originalAddOffset = mainCamController.additionalOffset;

                mainCamController.lookAtHeightOffset = lookAtHeightOverride;
                mainCamController.verticalLookOffset = verticalLookOverride;
                mainCamController.additionalOffset = additionalOffsetOverride;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.gameObject == activePlayer)
        {
            activePlayer = null;

            if (panelToShow != null) panelToShow.SetActive(false);
            if (targetAnimator != null) targetAnimator.Play(exitAnimation);

            if (mainCamController != null)
            {
                mainCamController.lookAtHeightOffset = originalLookHeight;
                mainCamController.verticalLookOffset = originalVertLook;
                mainCamController.additionalOffset = originalAddOffset;
                
                mainCamController.SnapToTarget(); 
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Choque Caja/Trigger] --> B{¿Es Jugador?}
    B -- Sí --> C[Anclar ActivePlayer temporal]
    C --> D[Pintar UI Físico y Set Play Animations Ntr]
    D --> E[Llamar al CameraController Central]
    E --> F[Memoria Crítica: Cargar Antiguos Datos a Memory Cache]
    F --> G[Reemplazar Variables Variables Centrales de Altura y Profundidad forzosamente por Overrides]
    
    H[Jugador Camina Afuera/Exit] --> I{¿Es el mismo ActivePlayer Id?}
    I -- Sí --> J[Borrar Vínculo Local y Animar Salida]
    J --> K[Ocultar Componente General panelToShow]
    K --> L[Regresar Los Caches a Sus Respectivas Ubicaciones]
    L --> M[Refrescar Visualización Forzando CameraController.SnapToTarget]
```

## 6. Hipervínculos
- [[CameraController]]
