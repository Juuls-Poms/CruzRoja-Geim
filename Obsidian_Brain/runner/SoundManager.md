# SoundManager

## 1. Planeacion
Este script gestiona la reproducción de audio en el modo Runner. Sus funciones principales son: mantener la música de fondo en reproducción continua, activar efectos de sonido (FX) en respuesta a eventos del jugador (ej. saltos, colisiones), y optimizar el rendimiento mediante un sistema de Object Pooling para los efectos de sonido, evitando la instanciación y destrucción repetida de objetos.

## 2. Algoritmo
1.  **Inicialización**: El script obtiene referencias a su componente `AudioSource` para la música de fondo y al `Pooler` para los efectos de sonido.
2.  **Música de Fondo**: Si el audio está habilitado, la música principal se reproduce automáticamente en bucle al inicio del juego.
3.  **Reproducción de Efectos (FX)**:
    *   Cuando se solicita un efecto de sonido (ej. salto, colisión), el script verifica si el audio está habilitado.
    *   Si está habilitado, solicita un `GameObject` preconfigurado del `Pooler`.
    *   Configura el `AudioClip` y el volumen en el `AudioSource` del objeto obtenido y lo reproduce.
    *   Inicia una corrutina para desactivar y devolver el objeto al `Pooler` una vez que el sonido ha terminado de reproducirse.
4.  **Gestión del Pooler**: Los objetos de sonido se desactivan y se devuelven al `Pooler` para su reutilización, optimizando el rendimiento al evitar la creación y destrucción de objetos.

## 3. Pseudocodigo
```pseint
Proceso SoundManager
    Definir AudioHabilitado <- Verdadero
    Definir MusicaFondo, CatalogoDeEfectos

    Al Iniciar:
        Si AudioHabilitado Entonces
            ReproducirMusica(MusicaFondo, Bucle=Verdadero)
        FinSi
    Fin Al Iniciar

    Funcion AlNecesitarEfecto(TipoSonido, Volumen)
        Si AudioHabilitado Entonces
            Bocina <- PedirBocinaAlSistemaDeReciclaje()
            Bocina.Sonar(TipoSonido, Volumen)
            Esperar(TiempoDelSonido)
            Bocina.ApagarYGuardarEnElBaul()
        FinSi
    Fin Funcion
FinProceso
```

## 4. Codigo
```csharp
using System.Collections;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private bool activarAudio;
    [SerializeField] private AudioClip musicaFondo;
    public AudioClip colisionClip;
    public AudioClip itemClip;
    public AudioClip saltoClip;
    public AudioClip deslizarClip;
    public AudioClip uiClip;

    private AudioSource audioSource;
    private Pooler pooler;

    protected override void Awake()
    {
        base.Awake();
        audioSource = GetComponent<AudioSource>();
        pooler = GetComponent<Pooler>();
    }

    private void Start()
    {
        ReproducirMusicaDeFondo();
    }

    private void ReproducirMusicaDeFondo()
    {
        if (activarAudio == false) return;

        audioSource.clip = musicaFondo;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void ReproducirSonidoFX(AudioClip clip, float volume = 0.5f)
    {
        if (activarAudio == false) return;

        GameObject nuevoClip = pooler.ObtenerInstanciaDelPooler();
        AudioSource audioSource = nuevoClip.GetComponent<AudioSource>();
        nuevoClip.SetActive(true);
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.loop = false;
        audioSource.Play();
        StartCoroutine(CODesactivar(nuevoClip, clip.length));
    }

    private IEnumerator CODesactivar(GameObject obj, float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        obj.SetActive(false);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio SoundManager"] --> B["Encender música de fondo en bucle"]
    C["Acción del jugador (salto, recoger item)"] --> D{"¿El audio está encendido?"}
    D -- "Sí" --> E["Pedir 'bocina' prestada al sistema de reciclaje"]
    D -- "No" --> G["Ignorar sonido"]
    E --> H["Reproducir el sonido solicitado"]
    H --> I["¿Terminó de sonar?"]
    I -- "Sí" --> J["Apagar y devolver la bocina al baúl de reciclaje"]
```

## 6. Hipervinculos
- [[Singleton]]
- [[Pooler]]
- [[GameManager]]
- [[UIManager]]
- [[PlayerController]]
