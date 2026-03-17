# PlayerHealthController

## 1. Planeacion
Este script es el corazón del sistema de vida del jugador en el modo de plataformas. Controla cuántos corazones le quedan al personaje y qué sucede cuando recibe daño. Para asegurar que el juego sea justo, el script otorga un breve momento de invulnerabilidad tras cada golpe, haciendo que el jugador parpadee visualmente para indicar que está protegido temporalmente antes de poder ser herido de nuevo.

## 2. Algoritmo
1.  **Gestión de salud**: Al iniciar, llena la vida del jugador al máximo. Cada vez que es golpeado por un enemigo o trampa, resta un corazón del total.
2.  **Protección tras daño (Invulnerabilidad)**:
    *   Al recibir un golpe, se activa un "escudo" invisible por un segundo.
    *   Durante este tiempo, el modelo 3D del personaje parpadea rápidamente (aparece y desaparece) como señal visual de protección.
3.  **Muerte y reaparición**: Si los corazones llegan a cero, el script avisa al sistema para que el jugador reaparezca instantáneamente en el último punto de control (Checkpoint).
4.  **Sincronización visual**: Envía actualizaciones constantes a la interfaz de usuario (UI) para que los corazones en pantalla reflejen siempre la salud real del jugador.

## 3. Pseudocodigo
```pseint
Proceso PlayerHealthController
    Definir VidaActual, TiempoInvencible <- 0

    Cada Frame:
        Si TiempoInvencible > 0 Entonces
            ReducirTiempoInvencible()
            HacerParpadearModelo3D()
            Si TiempoInvencible Termina Entonces
                DejarDeParpadear()
            FinSi
        FinSi
    Fin Cada Frame

    Subproceso RecibirDaño()
        Si No EsInvencible Entonces
            VidaActual <- VidaActual - 1
            TiempoInvencible <- 1 Segundo
            ActualizarCorazonesEnPantalla()
            
            Si VidaActual <= 0 Entonces
                ReiniciarDesdeCheckpoint()
            FinSi
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    public static PlayerHealthController instance;
    public int maxHealth;
    public float invincibilityLength = 1f;
    public GameObject[] modelDisplay;
    public float flashTime = .1f;

    private int currentHealth;
    private float invincCounter;
    private float flashCounter;

    private void Awake() { instance = this; }

    void Start() { FillHealth(); }

    void Update()
    {
        if(invincCounter > 0)
        {
            invincCounter -= Time.deltaTime;
            flashCounter -= Time.deltaTime;

            if(flashCounter <= 0)
            {
                flashCounter = flashTime;
                foreach(GameObject piece in modelDisplay)
                {
                    piece.SetActive(!piece.activeSelf);
                }
            }

            if(invincCounter <= 0)
            {
                foreach (GameObject piece in modelDisplay)
                {
                    piece.SetActive(true);
                }
            }
        }
    }

    public void DamagePlayer()
    {
        if (invincCounter <= 0)
        {
            invincCounter = invincibilityLength;
            currentHealth--;

            if (currentHealth <= 0)
            {
                LevelManager.instance.Respawn();
            } else
            {
                AudioManager.instance.PlaySFX(12);
            }

            UIController.instance.UpdateHealthDisplay(currentHealth);
        }
    }

    public void FillHealth()
    {
        currentHealth = maxHealth;
        if(UIController.instance != null) UIController.instance.UpdateHealthDisplay(currentHealth);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador recibe un golpe"] --> B{"¿Es invulnerable ahora?"}
    B -- "Sí" --> C["Ignorar el golpe"]
    B -- "No" --> D["Restar un corazón"]
    
    D --> E{"¿Le queda vida?"}
    E -- "No" --> F["Reaparecer en el Checkpoint"]
    E -- "Sí" --> G["Activar parpadeo e invulnerabilidad"]
    
    G --> H["Actualizar corazones en la pantalla"]
```

## 6. Hipervinculos
- [[LevelManager]]
- [[UIController]]
- [[AudioManager]]
- [[PlayerController]]
