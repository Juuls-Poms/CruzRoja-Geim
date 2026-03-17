# BossBattleController

## 1. Planeacion
Controlador central de encuentros con jefes (Boss Battles). Gestiona el ciclo de vida del jefe durante el combate, incluyendo su barra de salud, cambios de posición (teletransporte) tras recibir daño, frecuencia de ataques escalonada por fases de salud y la activación de recompensas o salidas tras la victoria.

## 2. Algoritmo
1.  **Estado Inicial (Start)**: Configura la salud máxima, inicializa el HUD del jefe (Slider) y activa efectos visuales/música.
2.  **Lógica Ojo de Halcón (Update)**: El jefe siempre rota para mirar al jugador (solo en el eje Y) y maneja el contador de disparo.
3.  **Gestión de Daño (DamageBoss)**:
    *   Resta salud. Si queda salud, inicia la corrutina de re-posicionamiento (`SpawnCo`).
    *   Si la salud llega a cero, inicia el cierre del combate (`EndBattleCo`).
4.  **Reposicionamiento (SpawnCo)**:
    *   Desactiva al jefe temporalmente.
    *   Elige un punto de aparición aleatorio que no sea el mismo que el anterior.
    *   Mueve al jefe y lo reactiva con efectos de humo.
5.  **Fases de Ataque (ResetShotCounter)**: Ajusta la velocidad de disparo según el porcentaje de salud restante (más agresivo a menor salud).
6.  **Victoria (EndBattleCo)**: Desactiva al jefe, registra el desbloqueo de la siguiente área en `PlayerPrefs` y habilita la salida del nivel.

## 3. Pseudocodigo
```text
Clase BossBattleController
    Variables salud (Actual/Maxima)
    Variables spawnPoints (Arreglo)
    Variables tiemposDisparo (Fases 1, 2, 3)

    Inicio Metodo Start
        saludActual = saludMaxima
        slider.max = saludMaxima
        Reproducir Musica Boss
    Fin Metodo

    Inicio Metodo Update
        Si jefe activo Entonces
            Mirar hacia Player
            Restar tiempo al contador de disparo
            Si tiempo <= 0 Entonces
                Instanciar Proyectil
                Llamar ResetShotCounter()
            Fin Si
        Fin Si
    Fin Metodo

    Inicio Metodo DamageBoss
        saludActual = saludActual - 1
        Si saludActual <= 0 Entonces
            Ejecutar EndBattleCo()
        Sino
            Ejecutar SpawnCo()
        Fin Si
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossBattleController : MonoBehaviour
{
    public int maxHealth;
    private int currentHealth;
    public Slider healthSlider;

    public Transform[] spawnPoints;
    public GameObject bossObject;
    public float waitBeforeSpawn;
    private int lastSpawn;

    public GameObject smokeEffect;

    public GameObject theShot;
    public Transform shotPoint;

    public float timeBetweenShots1, timeBetweenShots2, timeBetweenShots3;
    private float shotCounter;

    public GameObject levelExit;
    public string areaToUnlock;

    void Start()
    {
        currentHealth = maxHealth;

        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;

        if (smokeEffect != null)
        {
            Instantiate(smokeEffect, bossObject.transform.position, bossObject.transform.rotation);
            AudioManager.instance.PlaySFX(1);
        }

        shotCounter = timeBetweenShots1;

        AudioManager.instance.PlayMusic(0);
    }

    void Update()
    {
        if(bossObject.activeSelf)
        {
            bossObject.transform.LookAt(PlayerController.instance.transform);
            bossObject.transform.rotation = Quaternion.Euler(0f, bossObject.transform.rotation.eulerAngles.y, 0f);

            shotCounter -= Time.deltaTime;
            if(shotCounter <= 0)
            {
                Instantiate(theShot, shotPoint.position, shotPoint.rotation);

                ResetShotCounter();
            }
        }
    }

    public void DamageBoss()
    {
        currentHealth--;
        if(currentHealth <= 0)
        {
            StartCoroutine(EndBattleCo());

            currentHealth = 0;
        } else
        {
            StartCoroutine(SpawnCo());
        }

        healthSlider.value = currentHealth;
    }

    IEnumerator SpawnCo()
    {
        bossObject.SetActive(false);

        if(smokeEffect != null)
        {
            Instantiate(smokeEffect, bossObject.transform.position, bossObject.transform.rotation);
            AudioManager.instance.PlaySFX(1);
        }

        yield return new WaitForSeconds(waitBeforeSpawn);

        int posSelect = Random.Range(0, spawnPoints.Length);
        int tracker = 0;
        while(posSelect == lastSpawn && tracker < 100)
        {
            posSelect = Random.Range(0, spawnPoints.Length);
            tracker++;
        }

        lastSpawn = posSelect;
        bossObject.transform.position = spawnPoints[posSelect].position;
        bossObject.SetActive(true);

        if (smokeEffect != null)
        {
            Instantiate(smokeEffect, bossObject.transform.position, bossObject.transform.rotation);
            AudioManager.instance.PlaySFX(1);
        }
    }

    void ResetShotCounter()
    {
        if(currentHealth > maxHealth * .5f)
        {
            shotCounter = timeBetweenShots1;
        } else if(currentHealth > maxHealth * .25f)
        {
            shotCounter = timeBetweenShots2;
        } else
        {
            shotCounter = timeBetweenShots3;
        }
    }

    IEnumerator EndBattleCo()
    {
        bossObject.SetActive(false);
        AudioManager.instance.PlaySFX(2);

        if (smokeEffect != null)
        {
            Instantiate(smokeEffect, bossObject.transform.position, bossObject.transform.rotation);
            AudioManager.instance.PlaySFX(1);
        }

        PlayerPrefs.SetInt(areaToUnlock + "_unlocked", 1);
        yield return new WaitForSeconds(1f);

        levelExit.SetActive(true);
        gameObject.SetActive(false);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Combate] --> B[Jefe Ataca]
    B --> C{¿Recibe Daño?}
    C -->|Si| D{¿Queda Salud?}
    D -->|Si| E[Desvanecer y Aparecer en otro Punto]
    E --> B
    D -->|No| F[Finalizar Combate]
    F --> G[Desbloquear Area y Salida]
    
    B --> H[Ataque: Disparo Proyectil]
    H --> I[Fase de Salud: Ajustar Cadencia]
```

## 6. Hipervinculos
- [[BossDamageController]]
- [[BossShot]]
- [[PlayerController]]
- [[AudioManager]]
- [[LevelExit]]
