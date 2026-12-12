# GA12 — Audio en Unreal: MetaSounds y C++

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Implementación Técnica de Audio (invitado: Profesor de Programación de Videojuegos) · **Clases:** 3 · **Correlativas:** GA11
>
> **Objetivos de aprendizaje**
> * Construir sonidos procedurales con MetaSounds
> * Sincronizar música y juego con Quartz
> * Controlar audio desde C++ (ruta con código) o Blueprints (ruta sin código)
> * Configurar espacialización, oclusión y reverb en tiempo real
>
> **Conocimientos previos:** GA11
>
> **Nota del departamento:** MetaSounds es un sistema visual: no requiere programar. El ejercicio de C++ tiene una alternativa equivalente con Blueprints; las resoluciones con código siguen la metodología de pasos, fragmentos e implementación plegada

## ¿Qué es MetaSounds?

* **MetaSounds** es el sistema de audio procedural de Unreal Engine 5
* Es un **grafo de procesamiento de señal** (DSP) que corre con precisión de muestra, parecido a Max/MSP, Pure Data o Reaktor, pero dentro del motor
* Reemplaza y supera a los Sound Cues:
  * Se puede **sintetizar** sonido (osciladores, ruido, envolventes, filtros)
  * Se pueden **reproducir y manipular** archivos (Wave Player)
  * Recibe **parámetros** y **triggers** desde el juego
  * Tiene **timing exacto** (ideal para música y secuencias)
* Tipos de asset:
  * **MetaSound Source**: lo que se reproduce (como un Sound Wave o un Sound Cue)
  * **MetaSound Patch**: un subgrafo reutilizable (como una función)
  * **MetaSound Preset**: una copia de un Source que solo cambia valores de entrada

## Grafos, entradas y triggers

* Todo MetaSound Source tiene:
  * Entrada **On Play** (trigger que arranca el grafo)
  * Salida **On Finished** (trigger que avisa que terminó: hay que conectarlo para que el sonido se libere)
  * Salida de audio (Mono o Stereo)
* **Inputs**: variables expuestas que el juego puede cambiar (`Float`, `Int`, `Bool`, `Trigger`, `Wave Asset`)
* **Triggers**: señales de evento con precisión de muestra (ej. `Trigger Repeat` para pulsos, `Trigger Random`, `Trigger Delay`)

**Ejemplo: pasos con variación**
```
On Play ──► Wave Player (Wave: Random Get [array de pasos])
                │ Pitch Shift ◄── Random Float (-0.5, 0.5) semitonos
                ▼
              Gain ◄── Random Float (0.8, 1.0)
                ▼
            Out Mono       On Finished ◄── Wave Player.On Finished
```

* Desde Blueprint:
  * `Spawn Sound Attached` (o un Audio Component) con el MetaSound
  * `Set Float Parameter` (nombre del input, valor)
  * `Execute Trigger Parameter` (nombre del trigger)

## Audio procedural

* Generar sonido **en tiempo real** en lugar de reproducir archivos:
  * **Viento**: ruido blanco/rosa → filtro pasa banda cuya frecuencia se modula con un LFO lento y con la velocidad del jugador
  * **Motor**: osciladores o granular sobre un loop, pitch y filtros controlados por RPM
  * **Lluvia**: muchos impulsos cortos aleatorios (`Trigger Random` + envolventes cortas + ruido filtrado) más un bed
  * **Interfaz**: blips sintéticos con frecuencia según el valor (más agudo al subir el volumen)
* Ventajas: memoria mínima, variación infinita, respuesta continua a parámetros
* Desventajas: más CPU, más difícil lograr realismo

## Música con MetaSounds y Quartz

* **Quartz** es el sistema de reloj musical de Unreal: permite programar sonidos **cuantizados** al tempo (próximo pulso, compás) desde Blueprint
* Con MetaSounds se pueden armar:
  * Secuenciadores (`Trigger Repeat` a un tempo dado + `Trigger Counter` + arrays de notas)
  * Remezcla vertical: varios Wave Players sincronizados con `Gain` controlado por un input `Intensidad`
  * Stingers cuantizados con Quartz
* En UE 5.4+ el plugin **Harmonix** suma herramientas de música interactiva (MIDI, *Music Clock*, sincronización con gameplay)

## Audio desde C++

* C++ da control total y mejor rendimiento. Es lo que usa un *Audio Programmer*
* Para usar audio en un módulo, agregar dependencias en el `.Build.cs`:

```csharp
PublicDependencyModuleNames.AddRange(new string[] {
    "Core", "CoreUObject", "Engine", "AudioMixer", "MetasoundEngine"
});
```

**Ejemplo: una puerta que suena al abrirse**
```cpp
// Puerta.h
#pragma once
#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "Puerta.generated.h"

class USoundBase;
class UAudioComponent;

UCLASS()
class MIJUEGO_API APuerta : public AActor
{
    GENERATED_BODY()

public:
    APuerta();

    UFUNCTION(BlueprintCallable)
    void Abrir(float Velocidad);

protected:
    UPROPERTY(EditAnywhere, Category = "Audio")
    TObjectPtr<USoundBase> SonidoApertura;   // puede ser un MetaSound

    UPROPERTY(VisibleAnywhere)
    TObjectPtr<UAudioComponent> Audio;
};
```

```cpp
// Puerta.cpp
#include "Puerta.h"
#include "Components/AudioComponent.h"

APuerta::APuerta()
{
    Audio = CreateDefaultSubobject<UAudioComponent>(TEXT("Audio"));
    RootComponent = Audio;
    Audio->bAutoActivate = false;
}

void APuerta::Abrir(float Velocidad)
{
    if (!SonidoApertura) return;

    Audio->SetSound(SonidoApertura);
    Audio->SetFloatParameter(TEXT("Velocidad"), Velocidad); // input del MetaSound
    Audio->Play();
}
```

* One-shot rápido:

```cpp
#include "Kismet/GameplayStatics.h"

UGameplayStatics::PlaySoundAtLocation(this, SonidoImpacto, GetActorLocation());
```

## Espacialización, oclusión y reverb

* **Espacialización**:
  * *Panning*: paneo por parlantes, barato
  * **HRTF / binaural**: simula cómo llega el sonido a cada oído. Ideal para auriculares y VR
  * Plugins de espacialización: **Steam Audio**, **Resonance Audio** (Google), **Meta XR Audio SDK**; Wwise y FMOD tienen sus propias opciones
* **Oclusión**: el sonido está detrás de una pared → se filtra y baja. Unreal la calcula con *traces* desde la atenuación (*Enable Occlusion*)
* **Obstrucción**: hay un obstáculo en el camino directo pero el sonido llega rodeándolo → se filtra el camino directo, no la reverb
* **Reverb en tiempo real**:
  * Zonas (Audio Volumes / Ak Reverb Volumes) con reverbs prediseñadas
  * **Convolución** con respuestas al impulso (IR) de espacios reales
  * Reverb **calculada por geometría** (Steam Audio, Wwise Reflect / Spatial Audio): más realista, más costosa
* **Ambisonics**: formato de audio esférico para ambientes inmersivos en VR

## Análisis de audio para gameplay

* El juego puede **reaccionar al audio**:
  * **Envelope Follower** (nodo de MetaSounds): sigue el volumen de una señal y la expone como salida
  * Salidas de MetaSound (*Output*) que se leen desde Blueprint con **Watch Output** (UE 5.3+)
  * Plugin **Audio Synesthesia**: análisis offline o en tiempo real (loudness, onsets, espectro) para animar luces o UI con la música
  * **Submix Analysis** (envelope, espectro) desde Blueprints
* Usos: luces que laten con la música, labios que se mueven con la voz (lip-flap simple), visualizadores

## MetaSound Builder

* Desde UE 5.4 la **MetaSound Builder API** permite **crear y modificar grafos en tiempo de ejecución** (desde Blueprint o C++)
* Útil para sistemas procedurales que arman sonidos según el contenido (ej. un instrumento que se configura según el objeto que lo produce)

## Nodos propios en C++

* Si falta un nodo, se puede programar uno en C++ (un módulo del plugin **MetasoundGraphCore / MetasoundFrontend**)
* Se define: entradas, salidas, y la función `Execute()` que procesa un bloque de muestras
* Es trabajo de *Audio Programmer*: requiere conocer DSP y la API de MetaSounds (ver la documentación y los nodos de ejemplo del motor)

## Sonido y física (Chaos)

* El sistema de física **Chaos** emite eventos de colisión, rotura y trayectoria
* Con **Chaos Destruction** se puede escuchar los eventos de rotura de *Geometry Collections* y disparar sonidos por tamaño y material
* Limitar con **Concurrency** para que una destrucción masiva no sature las voces

## Ejemplos resueltos

### Ejemplo resuelto: período del secuenciador
* 120 BPM → una negra dura 60 / 120 = **0,5 s**
* Semicorcheas (4 por negra): 0,5 / 4 = **0,125 s** → período del Trigger Repeat
* 16 pasos = 16 × 0,125 = **2 s** = un compás de 4/4

### Ejemplo de oclusión y obstrucción
* Radio en otra habitación con la puerta cerrada: **oclusión** (filtrar camino directo y reverb)
* Radio en la misma habitación detrás de una columna: **obstrucción** (filtrar solo el camino directo; la reverb de la habitación sigue igual)

### Contraejemplo
* Un MetaSound one-shot sin On Finished conectado: cada disparo deja una voz activa que nunca termina

## Errores frecuentes

* Grafos de MetaSounds ilegibles, sin comentarios ni entradas expuestas
* Procedural por moda, cuando un sample resolvía mejor
* Quartz usado para cosas que no requieren sincronía musical
* Oclusión que suena a filtro de un solo nivel

## Actividades prácticas

* [Trabajos prácticos de GA12](../ejercicios/consignas/metasounds/README.md) · [Resoluciones](../ejercicios/resultados/metasounds/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* MetaSounds con entradas expuestas y grafos legibles
* Sincronía con Quartz correcta
* Audio desde C++ o Blueprints sin fugas ni sonidos colgados
* Espacialización convincente
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Unreal Engine — MetaSounds](https://dev.epicgames.com/documentation/en-us/unreal-engine/metasounds-in-unreal-engine)
* [Unreal Engine — Quartz](https://dev.epicgames.com/documentation/en-us/unreal-engine/quartz-in-unreal-engine)
* [Steam Audio](https://valvesoftware.github.io/steam-audio/)
* [Meta XR Audio SDK](https://developers.meta.com/horizon/documentation/unity/meta-xr-audio-sdk-unity/)

## Autoevaluación
1. ¿Qué diferencia hay entre un MetaSound Source, un Patch y un Preset?
2. ¿Por qué hay que conectar On Finished?
3. Describí un grafo de viento procedural.
4. ¿Qué es Quartz y para qué sirve?
5. ¿Qué diferencia hay entre oclusión y obstrucción?
6. ¿Qué módulos hay que agregar al Build.cs para usar audio y MetaSounds desde C++?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. El **Source** es lo que se reproduce (tiene salidas de audio); el **Patch** es un subgrafo reutilizable dentro de otros grafos, como una función; el **Preset** es una copia de un Source que solo cambia los valores de entrada.
2. Porque avisa al motor que el sonido terminó; sin conectarlo, la voz queda activa (consumiendo recursos) y los one-shots se acumulan.
3. Ruido blanco → filtro pasa banda o pasa bajos cuya frecuencia varía con un LFO lento → volumen y frecuencia controlados por un input de intensidad (más intensidad = más volumen, filtro más abierto y LFO más rápido).
4. El sistema de Unreal para programar eventos con precisión de audio cuantizados a una grilla musical (pulso, compás): permite que un stinger o un evento de juego entre exactamente en tiempo.
5. **Oclusión**: el sonido está detrás de una barrera completa (otra habitación): se filtran el camino directo y la reverb. **Obstrucción**: hay un obstáculo en el camino directo, pero el sonido llega rodeándolo: se filtra solo el camino directo.
6. `AudioMixer` y `MetasoundEngine` (además de `Core`, `CoreUObject` y `Engine`).

</details>
