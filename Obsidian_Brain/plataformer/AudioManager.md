# AudioManager

## 1. Planeacion
Este script es el encargado de toda la música y sonidos del modo plataforma. A diferencia de otros elementos, este director de sonido es "inmortal": no desaparece cuando cambias de nivel, lo que permite que la música siga sonando sin interrupciones molestas mientras viajas por diversos mundos. Su objetivo es centralizar todo al audio en un solo lugar para facilitar el control de volumen y la calidad sonora.

## 2. Algoritmo
1.  **Garantía de unicidad (Singleton)**: Al iniciar el juego, el script se asegura de ser el único jefe de sonido. Si detecta que ya existe otra copia de sí mismo (por ejemplo, al volver al menú), elimina al intruso para evitar ruidos duplicados o ecos.
2.  **Gestión de canciones**: Contiene una lista organizada de pistas musicales. Permite detener la música actual y encender una nueva con un solo comando, asegurando transiciones limpias.
3.  **Efectos de sonido (SFX)**: Administra los efectos cortos como saltos, golpes o recogida de monedas.
4.  **Dinamismo auditivo**: Para que los sonidos no se vuelvan monótonos, el script puede variar ligeramente el tono (grave o agudo) de forma aleatoria cada vez que suena un efecto, haciendo que el juego se sienta más orgánico y vivo.

## 3. Pseudocodigo
```pseint
Proceso AudioManager
    Definir JefeDeSonidoUnico
    Definir InventarioMusica, InventarioEfectos

    Al Iniciar:
        Si NoExisteJefeDeSonido Entonces
            VolverseJefeDeSonidoUnico()
            NoMorirAlCambiarDeNivel()
        Sino
            AutoEliminarse()
        FinSi
    Fin Al Iniciar

    Funcion PonerCancion(NumeroPista)
        PararTodasLasCancionesActuales()
        Tocar(InventarioMusica[NumeroPista])
    Fin Funcion

    Funcion PonerEfectoConVariedad(NumeroEfecto)
        Bocina <- InventarioEfectos[NumeroEfecto]
        Bocina.CambiarTonoAleatorio()
        Bocina.Reproducir()
    Fin Funcion
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private void Awake()
    {
        SetupInstance();
    }

    public void SetupInstance()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if(instance != this)
        {
            Destroy(gameObject);
        }
    }

    public AudioSource[] music;
    public AudioSource[] sfx;

    public void PlayMusic(int trackNumber)
    {
        StopMusic();
        if(trackNumber < music.Length)
        {
            music[trackNumber].Play();
        }
    }

    public void StopMusic()
    {
        foreach(AudioSource track in music)
        {
            track.Stop();
        }
    }

    public void PlaySFX(int soundToPlay)
    {
        if(soundToPlay < sfx.Length)
        {
            sfx[soundToPlay].Stop();
            sfx[soundToPlay].Play();
        }
    }

    public void PlaySFXPitched(int soundToPlay)
    {
        if(soundToPlay < sfx.Length)
        {
            sfx[soundToPlay].pitch = Random.Range(.8f, 1.2f);
            PlaySFX(soundToPlay);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del Juego"] --> B{"¿Ya hay un AudioManager?"}
    B -- "Sí" --> C["Eliminar copia extra"]
    B -- "No" --> D["Convertirse en el oficial e 'Inmortal'"]
    D --> E["Esperar órdenes de sonido"]
    E --> F["Reproducir música (detiene la anterior)"]
    E --> G["Reproducir efecto de sonido con tono variado"]
    G --> H["Salto o recogida de item suena natural"]
```

## 6. Hipervinculos
- (Invocado por [[PlayerController]], [[LevelManager]], [[DamagePlayer]])
