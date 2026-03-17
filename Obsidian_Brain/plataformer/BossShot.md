# BossShot

## 1. Planeacion
Controla el comportamiento de los proyectiles disparados por el jefe durante el combate. Se encarga de la orientación inicial hacia el jugador, el movimiento constante y la gestión de impactos tanto con el escenario como con el personaje del jugador.

## 2. Algoritmo
1.  **Orientación (Start)**: Al ser instanciado, el proyectil rota automáticamente para mirar hacia la posición actual del jugador (con un ligero desplazamiento hacia arriba para apuntar al pecho/cabeza). Reproduce un sonido de disparo.
2.  **Movimiento (Update)**: Aplica una velocidad lineal constante a través de su `Rigidbody` en la dirección frontal del objeto.
3.  **Impacto (OnTriggerEnter)**:
    *   Si impacta con el `"Player"`, llama al `PlayerHealthController` para restar vida.
    *   Si impacta con cualquier objeto (incluyendo el suelo o paredes):
        *   Instancia un efecto visual de impacto.
        *   Destruye el proyectil para limpiar la escena.

## 3. Pseudocodigo
```text
Clase BossShot
    Variable moveSpeed (Velocidad)
    Variable theRB (Rigidbody)
    Variable impactEffect (Efecto Visual)

    Inicio Metodo Start
        MirarHacia(Jugador.Posicion + Offset)
        Reproducir Sonido Disparo
    Fin Metodo

    Inicio Metodo Update
        VelocidadRB = Frente * Velocidad
    Fin Metodo

    Inicio Metodo OnTriggerEnter (otro)
        Si otro.tag es "Player" Entonces
            DañarJugador()
        Fin Si
        
        Instanciar Impacto
        Destruir este Objeto
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossShot : MonoBehaviour
{
    public float moveSpeed;
    public Rigidbody theRB;

    public GameObject impactEffect;

    void Start()
    {
        transform.LookAt(PlayerController.instance.transform.position + Vector3.up);

        AudioManager.instance.PlaySFXPitched(0);
    }

    void Update()
    {
        theRB.linearVelocity = transform.forward * moveSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            PlayerHealthController.instance.DamagePlayer();
        }

        if(impactEffect != null)
        {
            Instantiate(impactEffect, transform.position, transform.rotation);
        }

        Destroy(gameObject);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Instancia de Proyectil] --> B[Mirar al Jugador]
    B --> C[Moverse en línea recta]
    C --> D{¿Colisión?}
    D -->|Con Player| E[Aplicar Daño a Player]
    E --> F[VFX de Impacto]
    D -->|Con Entorno| F
    F --> G[Destruir Proyectil]
```

## 6. Hipervinculos
- [[BossBattleController]]
- [[PlayerHealthController]]
- [[AudioManager]]
