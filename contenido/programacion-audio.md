# GA05 — Programación y sistemas interactivos

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Implementación Técnica de Audio (invitado: Profesor de Programación de Videojuegos) · **Clases:** 4 · **Correlativas:** GA04
>
> **Objetivos de aprendizaje**
> * Entender la lógica de programación aplicada al audio: variables, condiciones, eventos
> * Construir sistemas de audio en Unity: zonas, impactos, variaciones, mixer y música en capas
> * Elegir entre C# y Visual Scripting según el problema
> * Versionar un proyecto de audio con Git y Git LFS
>
> **Conocimientos previos:** GA04
>
> **Nota del departamento:** no hace falta saber programar para cursarla: cada ejercicio tiene una **ruta sin código** con Visual Scripting. Siguiendo la metodología de la academia, las resoluciones dan pasos, decisiones a justificar, pseudocódigo y fragmentos; la implementación completa está plegada al final, para abrir después de intentarlo

## Lógica de programación para audio

* No hace falta ser programador para implementar audio, pero sí entender **cómo piensa un juego**
* Un juego corre en un **loop**: cada *frame* (≈ 60 veces por segundo) lee la entrada, actualiza el mundo y dibuja la pantalla
* El audio se dispara por:
  * **Eventos**: algo pasó una vez (saltó, abrió la puerta, murió el enemigo)
  * **Estados**: algo es verdad durante un tiempo (está bajo el agua, está en combate, está en el menú)
  * **Valores continuos**: algo cambia todo el tiempo (velocidad del auto, vida del jugador, distancia al enemigo)
* Herramientas básicas de lógica:
  * **Variables**: guardan un valor (`int`, `float`, `bool`, `string`)
  * **Condicionales**: `if / else`
  * **Ciclos**: `for`, `foreach`
  * **Funciones**: un bloque de código con nombre que se puede llamar muchas veces

**Ejemplo en pseudocódigo:**
```
cada frame:
    si el jugador se mueve y está en el piso:
        si pasó el tiempo de un paso:
            elegir un sonido de paso según la superficie
            reproducirlo
```

## C# mínimo para sonidistas

* Unity se programa en **C#**. Cada script es una **clase** que hereda de `MonoBehaviour`
* Funciones que Unity llama automáticamente:
  * `Awake()` / `Start()`: al inicio
  * `Update()`: cada frame
  * `OnTriggerEnter()`, `OnCollisionEnter()`: en colisiones
* `[SerializeField]` hace visible una variable privada en el Inspector para asignarle valores sin tocar código

```csharp
using UnityEngine;

public class Radio : MonoBehaviour
{
    [SerializeField] private AudioSource fuente;
    private bool encendida = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            encendida = !encendida;

            if (encendida)
                fuente.Play();
            else
                fuente.Stop();
        }
    }
}
```

* `Debug.Log("mensaje")` escribe en la consola: es la mejor herramienta para saber si tu código se está ejecutando

## Colisiones y triggers

* Un **Collider** define la forma física de un objeto
* Si marcamos `Is Trigger`, el collider no choca: detecta cuando algo **entra** o **sale**
* Para que funcione, al menos uno de los dos objetos tiene que tener un **Rigidbody** (o ser un *Character Controller*)

**Ejemplo: zona de ambiente**
```csharp
using UnityEngine;

public class ZonaAmbiente : MonoBehaviour
{
    [SerializeField] private AudioSource ambiente;

    private void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player"))
            ambiente.Play();
    }

    private void OnTriggerExit(Collider otro)
    {
        if (otro.CompareTag("Player"))
            ambiente.Stop();
    }
}
```

**Ejemplo: impacto según velocidad**
```csharp
private void OnCollisionEnter(Collision choque)
{
    float fuerza = choque.relativeVelocity.magnitude;
    if (fuerza < 0.5f) return;            // ignorar roces mínimos

    float volumen = Mathf.Clamp01(fuerza / 10f);
    fuente.PlayOneShot(golpe, volumen);
}
```

## Variaciones y anti-repetición

* Escuchar el mismo archivo una y otra vez genera el **efecto ametralladora**
* Técnicas:
  * Varios clips por sonido, elegidos al azar
  * **Random sin repetición**: no repetir el último
  * Pequeñas variaciones de **pitch** (±3–5 %) y **volumen** (±1–2 dB)
  * **Capas** combinadas al azar (ej. cuerpo + detalle + cola)

```csharp
private int ultimo = -1;

private AudioClip ElegirSinRepetir(AudioClip[] clips)
{
    if (clips.Length == 1) return clips[0];

    int indice;
    do { indice = Random.Range(0, clips.Length); }
    while (indice == ultimo);

    ultimo = indice;
    return clips[indice];
}
```

## Audio Mixer y snapshots

* El **Audio Mixer** (`Create > Audio Mixer`) es la consola de mezcla de Unity
* Estructura típica de grupos:

```
Master
├── Music
├── SFX
│   ├── Player
│   ├── Weapons
│   └── Environment
├── Ambience
├── Voice
└── UI
```

* Cada Audio Source manda su señal a un grupo (propiedad `Output`)
* En cada grupo se pueden agregar efectos: EQ, compresor, reverb (con *Send/Receive*), ducking (*Duck Volume*)
* **Exponer parámetros**: clic derecho en un valor (ej. volumen) > *Expose to script*. Así lo controlamos desde código, por ejemplo para el menú de opciones:

```csharp
using UnityEngine;
using UnityEngine.Audio;

public class OpcionesAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    // valor del slider: 0.0001 a 1
    public void SetVolumenMusica(float valor)
    {
        mixer.SetFloat("VolumenMusica", Mathf.Log10(valor) * 20f);
    }
}
```

* La fórmula `Log10(valor) * 20` convierte un slider lineal a **decibeles**
* **Snapshots**: fotos de la mezcla completa. Cambiamos entre ellas con un fundido:

```csharp
[SerializeField] private AudioMixerSnapshot normal;
[SerializeField] private AudioMixerSnapshot bajoElAgua;

public void Sumergirse()  => bajoElAgua.TransitionTo(0.5f);
public void Salir()       => normal.TransitionTo(0.5f);
```

## Remezcla vertical en Unity

* **Remezcla vertical**: varias capas de música sonando sincronizadas; cambiamos cuáles se escuchan
* En Unity nativo: varias Audio Sources con el mismo largo, iniciadas en el mismo instante con `PlayScheduled`

```csharp
[SerializeField] private AudioSource[] capas; // pads, bajo, percusión, melodía

void Start()
{
    double inicio = AudioSettings.dspTime + 0.1;
    foreach (var capa in capas)
    {
        capa.loop = true;
        capa.volume = 0f;
        capa.PlayScheduled(inicio);
    }
    capas[0].volume = 1f; // empezamos solo con pads
}

public void SetIntensidad(int nivel)
{
    for (int i = 0; i < capas.Length; i++)
        capas[i].volume = i <= nivel ? 1f : 0f; // en la práctica, con fundido
}
```

* `AudioSettings.dspTime` es el reloj del motor de audio: es mucho más preciso que `Time.time`
* Esto funciona, pero es limitado. En GA07 (Wwise) y GA09 (FMOD) vamos a ver herramientas pensadas para música

## Visual Scripting

* Unity incluye **Visual Scripting** (nodos en lugar de código)
* Se agrega con un componente **Script Machine** y un *Graph*
* Nodos útiles: `On Trigger Enter`, `Audio Source: Play`, `Audio Source: Play One Shot`, `Random Range`, `If`
* Útil para prototipar rápido o si el equipo ya lo usa. El código escala mejor en proyectos grandes

## Git para audio

* **Git** guarda versiones del proyecto y permite trabajar en equipo sin pisarse
* En proyectos de juego con audio usamos **Git LFS** (Large File Storage) para los archivos pesados

```bash
git lfs install
git lfs track "*.wav" "*.ogg" "*.bnk" "*.wem" "*.bank"
git add .gitattributes
```

* Archivo `.gitignore` para Unity: ignorar `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/`, `UserSettings/`
* Comandos básicos:

```bash
git status
git add .
git commit -m "Agrego pasos en pasto y madera"
git pull
git push
```

**IMPORTANTE**
* Commits chicos y frecuentes, con mensajes claros. Nunca subas la carpeta `Library/` de Unity.

## Fades con corrutinas

* Una **corrutina** es una función que puede "esperar" entre frames. Ideal para fundidos:

```csharp
using System.Collections;
using UnityEngine;

public static class AudioFades
{
    public static IEnumerator Fade(AudioSource fuente, float destino, float duracion)
    {
        float inicio = fuente.volume;
        float t = 0f;

        while (t < duracion)
        {
            t += Time.unscaledDeltaTime; // no se frena con la pausa
            fuente.volume = Mathf.Lerp(inicio, destino, t / duracion);
            yield return null;
        }
        fuente.volume = destino;
        if (destino == 0f) fuente.Stop();
    }
}

// Uso:  StartCoroutine(AudioFades.Fade(ambiente, 0f, 2f));
```

## Sound Events con ScriptableObjects

* Un **ScriptableObject** es un asset de datos. Sirve para definir "eventos de sonido" que el sonidista configura en el Inspector, sin tocar código (una versión casera de lo que hace un middleware):

```csharp
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(menuName = "Audio/Sound Event")]
public class SoundEvent : ScriptableObject
{
    public AudioClip[] clips;
    public AudioMixerGroup salida;
    [Range(0f, 1f)] public float volumen = 1f;
    [Range(0f, 0.3f)] public float variacionVolumen = 0.05f;
    [Range(0f, 0.3f)] public float variacionPitch = 0.05f;
    [Range(0f, 1f)] public float espacial = 1f;
    public float minDist = 1f, maxDist = 30f;

    private int ultimo = -1;

    public AudioClip Elegir()
    {
        if (clips.Length == 1) return clips[0];
        int i;
        do { i = Random.Range(0, clips.Length); } while (i == ultimo);
        ultimo = i;
        return clips[i];
    }

    public void Configurar(AudioSource s)
    {
        s.clip = Elegir();
        s.outputAudioMixerGroup = salida;
        s.volume = volumen * (1f - Random.Range(0f, variacionVolumen));
        s.pitch = 1f + Random.Range(-variacionPitch, variacionPitch);
        s.spatialBlend = espacial;
        s.minDistance = minDist;
        s.maxDistance = maxDist;
    }
}
```

## Audio Manager y pooling de fuentes

* Crear y destruir Audio Sources todo el tiempo genera basura de memoria. Un **pool** reutiliza un conjunto fijo:

```csharp
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia { get; private set; }

    [SerializeField] private int tamanioPool = 24;
    private readonly List<AudioSource> pool = new();

    void Awake()
    {
        if (Instancia != null) { Destroy(gameObject); return; }
        Instancia = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < tamanioPool; i++)
        {
            var go = new GameObject($"Voz_{i}");
            go.transform.SetParent(transform);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            pool.Add(s);
        }
    }

    public AudioSource Play(SoundEvent evento, Vector3 posicion)
    {
        AudioSource libre = pool.Find(s => !s.isPlaying);
        if (libre == null) return null; // limitación de voces simple

        libre.transform.position = posicion;
        evento.Configurar(libre);
        libre.Play();
        return libre;
    }
}

// Uso desde cualquier script:
// AudioManager.Instancia.Play(sonidoSalto, transform.position);
```

## Desacoplar con eventos de C#

* Que el código de gameplay **no dependa** del audio: el jugador "avisa" que saltó, y el audio escucha

```csharp
using System;
using UnityEngine;

public class Jugador : MonoBehaviour
{
    public static event Action<Vector3> OnSalto;

    void Saltar()
    {
        // ... lógica de salto ...
        OnSalto?.Invoke(transform.position);
    }
}

public class AudioJugador : MonoBehaviour
{
    [SerializeField] private SoundEvent salto;

    void OnEnable()  => Jugador.OnSalto += Sonar;
    void OnDisable() => Jugador.OnSalto -= Sonar;

    void Sonar(Vector3 pos) => AudioManager.Instancia.Play(salto, pos);
}
```

## Depurar audio visualmente

* Dibujar en la escena los radios de atenuación con **Gizmos**:

```csharp
void OnDrawGizmosSelected()
{
    var s = GetComponent<AudioSource>();
    if (s == null) return;
    Gizmos.color = Color.green;  Gizmos.DrawWireSphere(transform.position, s.minDistance);
    Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, s.maxDistance);
}
```

* Mostrar en pantalla valores de parámetros (vida, intensidad) con un `OnGUI` o un texto de UI de debug

## Ejemplos resueltos

### Ejemplo resuelto: evento, estado y valor continuo
| Del juego | Tipo | En audio |
|---|---|---|
| El jugador salta | Evento | Reproducir el sonido del salto |
| Está bajo el agua | Estado | Snapshot con low pass mientras dure |
| Velocidad del auto | Valor continuo | Parámetro de RPM del motor cada frame |

### Ejemplo de código: slider a decibeles
```csharp
public void CambiarVolumen(float lineal)   // 0 a 1 desde el slider
{
    float db = lineal > 0.0001f ? Mathf.Log10(lineal) * 20f : -80f;
    mezclador.SetFloat("VolumenMusica", db);
}
```

### Contraejemplo
* Iniciar cuatro stems con `Play()` en el mismo `Update`: cada uno empieza en un momento distinto del buffer de audio y quedan desfasados unos milisegundos (que se oyen como flanger)

## Errores frecuentes

* Copiar un sistema entero sin entender sus partes
* Crear y destruir Audio Sources en cada disparo, en lugar de reutilizarlas
* Fades que se pisan porque no se detiene la corrutina anterior
* Valores escritos en el código en lugar de expuestos en el Inspector para el sonidista
* Subir la carpeta `Library/` o audios sin Git LFS

## Actividades prácticas

* [Trabajos prácticos de GA05](../ejercicios/consignas/programacion/README.md) · [Resoluciones](../ejercicios/resultados/programacion/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Sistema que funciona, también en casos límite
* Parámetros ajustables por el sonidista sin tocar código
* Lógica clara (pseudocódigo o grafo legible)
* Sin sobreingeniería: la solución más simple que resuelve el problema
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Unity Learn — Junior Programmer](https://learn.unity.com/pathway/junior-programmer)
* [Unity Manual — Audio Mixer](https://docs.unity3d.com/Manual/AudioMixer.html)
* [Git LFS](https://git-lfs.com/)

## Autoevaluación
1. ¿Qué diferencia hay entre un evento, un estado y un valor continuo? Dá un ejemplo de cada uno.
2. ¿Qué necesita un trigger para detectar al jugador?
3. ¿Por qué usamos `Mathf.Log10(valor) * 20` en un slider de volumen?
4. ¿Por qué `AudioSettings.dspTime` es mejor que `Time.time` para música?
5. ¿Para qué sirve un pool de Audio Sources?
6. ¿Qué archivos de un proyecto de Unity nunca se suben a Git?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. **Evento**: algo que pasa en un instante (un disparo). **Estado**: una situación que dura (bajo el agua, en pausa). **Valor continuo**: un número que cambia todo el tiempo (velocidad, vida).
2. Un collider con *Is Trigger*, y que el jugador (o el trigger) tenga un Rigidbody; además, identificarlo (por ejemplo, con `CompareTag("Player")`).
3. Porque el mezclador trabaja en decibeles y el oído percibe el volumen de forma logarítmica: así el slider se siente parejo en todo su recorrido.
4. Porque es el reloj del sistema de audio, con precisión de muestra; `Time.time` avanza por frames y depende del framerate, así que no sirve para sincronizar música.
5. Para reutilizar un conjunto fijo de fuentes en lugar de crear y destruir objetos por cada sonido: menos basura de memoria y un límite natural de voces.
6. `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/` y las carpetas de builds.

</details>
