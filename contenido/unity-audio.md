# GA04 — Unity y audio nativo

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Implementación Técnica de Audio · **Clases:** 3 · **Correlativas:** GA01, GA02
>
> **Objetivos de aprendizaje**
> * Configurar Audio Listener y Audio Sources 2D y 3D
> * Ajustar atenuación, spread, Doppler, filtros y reverb
> * Importar clips con la configuración adecuada a cada plataforma
> * Disparar sonidos desde animaciones y usar el Audio Random Container
>
> **Conocimientos previos:** GA01, GA02
>
> **Nota del departamento:** esta materia no requiere programar: todo se configura en el editor. El código empieza en GA05

## Instalación y proyecto de prueba

* Instalamos **Unity Hub** y desde ahí una versión **Unity 6 LTS**
* Creamos un proyecto con la plantilla **3D (URP)**
* Para probar sonido necesitamos un **escenario de prueba** (*test level* o *sandbox*):
  * Un piso (`GameObject > 3D Object > Plane`)
  * Un personaje que se mueva: podemos usar el **Starter Assets – First Person** de la Asset Store
  * Algunos objetos con sonido: una fuente de agua, una radio, una puerta
* Organizamos el proyecto:

```
Assets/
  Audio/
    SFX/
    AMB/
    MUS/
    UI/
  Mixers/
  Scripts/
  Scenes/
```

## Audio Listener y Audio Source

* **Audio Listener**: son "los oídos" del juego. Normalmente está en la cámara principal
  * Solo puede haber **uno activo** por escena (si hay dos, Unity avisa en la consola)
* **Audio Source**: "un parlante" dentro del mundo. Se agrega a cualquier GameObject
* **Audio Clip**: el archivo de audio que reproduce la Audio Source

Propiedades principales del Audio Source:

| Propiedad | Para qué sirve |
|---|---|
| `AudioClip` | El sonido a reproducir |
| `Output` | A qué grupo del Audio Mixer va |
| `Play On Awake` | Suena apenas se activa el objeto |
| `Loop` | Repite el clip |
| `Priority` | 0 = más importante, 256 = menos. Si se acaban las voces, se cortan los de menor prioridad |
| `Volume` / `Pitch` | Volumen (0 a 1) y velocidad/altura |
| `Stereo Pan` | Paneo para sonidos 2D |
| `Spatial Blend` | 0 = 2D, 1 = 3D |
| `Reverb Zone Mix` | Cuánto le afectan las Reverb Zones |

## Fuentes 2D y 3D

* **2D** (`Spatial Blend = 0`): suena igual sin importar dónde esté. Se usa en música, UI, narración, ambientes de base
* **3D** (`Spatial Blend = 1`): se panea y atenúa según la posición del Listener. Se usa en todo lo que está en el mundo
* Valores intermedios: un sonido que se siente "cerca pero envolvente"

**IMPORTANTE**
* Un clip estéreo en una fuente 3D se espacializa peor. Para 3D usá clips **mono**, o activá *Force To Mono* en la importación.

## Atenuación y curvas

* La atenuación define cómo baja el volumen con la distancia
* `Min Distance`: hasta esta distancia el sonido suena al 100 %
* `Max Distance`: a partir de acá deja de atenuarse (según el modo, puede no llegar a 0)
* `Volume Rolloff`:
  * **Logarithmic**: realista, cae rápido cerca y lento lejos
  * **Linear**: fácil de controlar, llega a 0 exactamente en `Max Distance`
  * **Custom**: dibujás la curva a mano
* En el gráfico de *3D Sound Settings* también se pueden dibujar curvas para **Spatial Blend**, **Spread** y **Reverb Zone Mix** en función de la distancia

**Ejemplo:** una fuente de agua
* `Min Distance`: 2
* `Max Distance`: 25
* `Rolloff`: Custom, con una pequeña meseta hasta 5 metros y caída suave
* Además, una curva de Low Pass (componente **Audio Low Pass Filter** + curva en *3D Sound Settings*) para que de lejos suene más opaco

## Spread, Doppler y filtros

* **Spread** (0° a 360°): qué tan "ancho" se percibe el sonido en el campo estéreo. 0° = un punto; 180° = rodea al jugador
* **Doppler Level**: cambia el pitch con la velocidad relativa (un auto que pasa). 0 desactiva el efecto
* **Componentes de filtro** (se agregan al mismo GameObject):
  * `Audio Low Pass Filter`, `Audio High Pass Filter`
  * `Audio Echo Filter`, `Audio Distortion Filter`, `Audio Chorus Filter`
  * `Audio Reverb Filter` (reverb sobre esa fuente)
* **Audio Reverb Zone**: esferas en el mundo que aplican reverb a todo lo que el Listener escucha adentro. Útil para cuevas, baños, pasillos

## Importación de clips

Al seleccionar un clip en el *Project*, en el *Inspector* aparecen las opciones de importación:

| Opción | Recomendación |
|---|---|
| `Force To Mono` | Activar en SFX 3D |
| `Load In Background` | Para clips largos |
| `Load Type` | **Decompress On Load**: SFX cortos y frecuentes. **Compressed In Memory**: medianos. **Streaming**: música y ambientes largos |
| `Compression Format` | **PCM** (sin pérdida, pesado), **ADPCM** (bueno para SFX cortos con ruido), **Vorbis** (música, ambientes) |
| `Quality` | 70 % suele ser un buen punto de partida en Vorbis |
| `Sample Rate Setting` | *Preserve* u *Override* a 44.1/48 kHz; 22 kHz para sonidos muy opacos en mobile |

* Se pueden definir valores distintos por plataforma (PC, Android, iOS)

## Sonidos en animaciones

* Muchos sonidos tienen que estar **sincronizados con la animación**: pasos, golpes, ataques
* En la ventana **Animation** (o en la importación del clip de animación, pestaña *Events*) agregamos un **Animation Event** en el frame exacto
* El evento llama a una función pública de un script en el mismo objeto:

```csharp
using UnityEngine;

public class PasosAnimacion : MonoBehaviour
{
    [SerializeField] private AudioSource fuente;
    [SerializeField] private AudioClip[] pasos;

    // Esta función se llama desde el Animation Event "Paso"
    public void Paso()
    {
        AudioClip clip = pasos[Random.Range(0, pasos.Length)];
        fuente.pitch = Random.Range(0.95f, 1.05f);
        fuente.PlayOneShot(clip);
    }
}
```

* `PlayOneShot` permite que varios sonidos se superpongan en la misma fuente sin cortarse entre sí

## Audio Random Container

* Desde Unity 2023.2 (y en Unity 6) existe el asset **Audio Random Container** (`Create > Audio > Audio Random Container`)
* Permite, **sin código**:
  * Lista de clips con peso
  * Modo de reproducción: *Random*, *Shuffle* (sin repetir hasta agotar), *Sequential*
  * Aleatorización de **volumen** y **pitch** por disparo
  * **Trigger automático** con intervalo de tiempo (ideal para one-shots de ambiente)
  * Cantidad de reproducciones y modo de loop
* Se asigna en el campo `AudioClip` de un Audio Source como si fuera un clip

## La API de AudioSource

| Método / propiedad | Qué hace |
|---|---|
| `Play()` | Reproduce el clip asignado desde el principio (corta el anterior) |
| `PlayOneShot(clip, volumen)` | Reproduce un clip superpuesto, sin cortar |
| `PlayDelayed(segundos)` | Reproduce después de un tiempo |
| `PlayScheduled(dspTime)` | Reproduce en un instante exacto del reloj de audio |
| `SetScheduledEndTime(dspTime)` | Detiene en un instante exacto |
| `Stop()` / `Pause()` / `UnPause()` | Control |
| `isPlaying` | ¿Está sonando? |
| `time` / `timeSamples` | Posición de reproducción |
| `AudioSource.PlayClipAtPoint(clip, pos)` | Crea un objeto temporal que reproduce el clip en una posición (práctico, pero no permite rutearlo al mixer) |

* `AudioSettings.dspTime`: reloj del audio, imprescindible para música

## Audio en cinemáticas con Timeline

* **Timeline** (`Window > Sequencing > Timeline`) es el editor de cinemáticas de Unity
* Tiene **Audio Tracks**: se arrastran clips sobre la línea de tiempo, con fades y volumen por clip
* Cada Audio Track se asocia a un **Audio Source** (que puede ir a un grupo del mixer)
* Con Wwise o FMOD se usan sus propias pistas de Timeline (*Wwise Track*, *FMOD Event Track*)

## Plugins de espacialización

* En *Project Settings > Audio > Spatializer Plugin* se elige el espacializador (por defecto ninguno = paneo simple)
* Opciones: **Steam Audio**, **Meta XR Audio**, **Resonance Audio**
* En cada Audio Source, activar **Spatialize** para usarlo

## Unity Profiler: audio

* `Window > Analysis > Profiler`, módulo **Audio**:
  * Voces reproduciéndose, voces virtuales
  * Memoria de clips
  * CPU de DSP
* En **Audio Profiler** (vista detallada) se ve cada Audio Source y su volumen, distancia y grupo

## Ejemplos resueltos

### Ejemplo resuelto: configurar tres fuentes
| Fuente | Spatial Blend | Rolloff | Min / Max | Load Type |
|---|---|---|---|---|
| Música | 0 (2D) | — | — | Streaming |
| Fogata | 1 (3D) | Logarithmic | 2 / 20 | Compressed In Memory |
| Disparo | 1 (3D) | Logarithmic | 3 / 50 | Decompress On Load |

### Ejemplo en un juego
* Un personaje que camina sobre pasto y entra a un puente de madera: el Animation Event del paso pregunta qué superficie hay debajo y elige el sonido, así el cambio coincide exactamente con el pie

### Contraejemplo
* La cámara del controlador y la Main Camera por defecto, cada una con su Audio Listener: Unity avisa en la consola y el audio se calcula desde un solo listener (que puede no ser el que esperás)

## Errores frecuentes

* Dos Audio Listeners activos en la escena
* Música con Spatial Blend 3D, o fuentes del mundo en 2D
* Curvas de atenuación sin revisar (sonidos que se cortan o que se escuchan en todo el mapa)
* Usar el mismo Load Type para todos los clips
* Probar solo dentro del editor y no en una build

## Actividades prácticas

* [Trabajos prácticos de GA04](../ejercicios/consignas/unity/README.md) · [Resoluciones](../ejercicios/resultados/unity/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Fuentes 2D y 3D usadas con criterio
* Atenuación y efectos ajustados a la escena
* Importación justificada por tipo de sonido y plataforma
* Sonidos sincronizados con la animación
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Unity Manual — Audio](https://docs.unity3d.com/Manual/Audio.html)
* [Unity Manual — Audio Source](https://docs.unity3d.com/Manual/class-AudioSource.html)
* [Unity Manual — Audio Clip (importación)](https://docs.unity3d.com/Manual/class-AudioClip.html)

## Autoevaluación
1. ¿Qué pasa si hay dos Audio Listeners activos?
2. ¿Qué valor de Spatial Blend usarías para la música? ¿Y para una fogata?
3. Explicá la diferencia entre las curvas Logarithmic y Linear.
4. ¿Qué Load Type elegirías para un tema musical de 3 minutos?
5. ¿Para qué sirve un Animation Event?
6. ¿Qué ventaja tiene el Audio Random Container frente a un script propio?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. Unity muestra un aviso en la consola y solo usa uno; el audio puede escucharse desde la posición equivocada.
2. Música: **0** (2D). Fogata: **1** (3D).
3. **Logarithmic** baja rápido al principio y lento después, como el sonido real; **Linear** baja de forma pareja hasta 0 en la distancia máxima: menos realista, pero predecible y útil para controlar exactamente dónde deja de escucharse.
4. **Streaming**.
5. Para llamar a una función en un cuadro exacto de una animación: por ejemplo, el sonido del paso cuando el pie toca el piso.
6. Se configura en el editor sin código (aleatorio, sin repetición, variaciones de pitch y volumen, disparo automático) y lo puede ajustar alguien que no programa.

</details>
