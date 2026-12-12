# GA09 — FMOD y Unity

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Audio Interactivo · **Clases:** 4 · **Correlativas:** GA07
>
> **Objetivos de aprendizaje**
> * Comparar FMOD y Wwise y elegir según el proyecto
> * Crear eventos con pistas, instrumentos y parámetros
> * Implementar música adaptativa y callbacks
> * Mezclar en el motor con buses, VCAs, snapshots y sidechain
>
> **Conocimientos previos:** GA07
>
> **Nota del departamento:** como en Wwise, la mayor parte de la lógica se resuelve dentro de FMOD Studio. Los ejercicios con C# tienen guía y alternativa con los componentes de la integración (Studio Event Emitter, Studio Parameter Trigger)

## FMOD Studio vs. Wwise

| | FMOD Studio | Wwise |
|---|---|---|
| Interfaz | Parecida a un DAW (pistas, línea de tiempo) | Basada en jerarquías y propiedades |
| Curva de aprendizaje | Más amable para músicos y sonidistas | Más empinada, muy potente |
| Música | Dentro de los eventos, con marcadores y regiones | Jerarquía musical dedicada |
| Licencia | Gratis para presupuestos chicos (Indie), consultar condiciones vigentes | Gratis por debajo de cierto presupuesto, consultar condiciones vigentes |
| Uso en la industria | Muy común en indies y AA | Muy común en AAA y AA |

* Conceptualmente son iguales: **eventos**, **parámetros**, **bancos**, **buses**, **snapshots**. Lo que cambia es el flujo de trabajo
* Saber los dos te hace mucho más empleable

## Integración

1. Descargar **FMOD Studio** y el paquete **FMOD for Unity** desde [fmod.com](https://www.fmod.com/download) (requiere cuenta) o la Asset Store
2. Importar el paquete en Unity
3. Se abre el **Setup Wizard**: vincular el proyecto de FMOD Studio (`.fspro`) o los bancos compilados
4. En Unity:
   * Reemplazar el **Audio Listener** de la cámara por **FMOD Studio Listener**
   * Desactivar el audio nativo de Unity si no se usa (*Project Settings > Audio > Disable Unity Audio*)
5. En FMOD Studio: **File > Build** (`F7`) genera los bancos que lee Unity

**IMPORTANTE**
* La versión de FMOD Studio y la del plugin de Unity tienen que ser la misma (al menos mayor y menor, ej. 2.03.x).

## Eventos, pistas e instrumentos

* Un **Event** es una línea de tiempo (o una acción sin línea de tiempo) con pistas
* **Instrumentos** que se colocan en las pistas:
  * **Single Instrument**: un archivo
  * **Multi Instrument**: varios archivos, elige uno (aleatorio o secuencial). Equivalente al Random Container
  * **Scatterer Instrument**: dispara sonidos al azar en el tiempo y en el espacio. Ideal para one-shots de ambiente
  * **Event Instrument**: un evento dentro de otro (anidado)
  * **Command Instrument**, **Programmer Instrument**, etc.
* **Modulators**: *Random* (variación de pitch/volumen), *AHDSR*, *Autopitch*, *LFO*
* Los eventos pueden ser **2D** o **3D**: los 3D tienen un **Spatializer** en la pista master del evento, con su atenuación

Desde Unity:

```csharp
using UnityEngine;
using FMODUnity;

public class Disparo : MonoBehaviour
{
    [SerializeField] private EventReference disparoEvento;

    public void Disparar()
    {
        RuntimeManager.PlayOneShot(disparoEvento, transform.position);
    }
}
```

* Sin código: el componente **Studio Event Emitter** con *Play Event* en `Object Start`, `Trigger Enter`, `Collision Enter`, etc.

## Parámetros

* Equivalente a los RTPC/Switches/States de Wwise
* Tipos:
  * **Continuo**: rango numérico (velocidad, vida)
  * **Discreto**: valores enteros
  * **Etiquetado (Labeled)**: valores con nombre (`Pasto`, `Madera`, `Metal`)
  * **Built-in**: los calcula FMOD solo (distancia, dirección, elevación, velocidad)
* Alcance: **local** (por instancia de evento) o **global** (para todo el juego)
* Los parámetros se usan para: automatizar volumen/efectos, mover el *playhead*, condicionar instrumentos y transiciones

```csharp
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class MotorAuto : MonoBehaviour
{
    [SerializeField] private EventReference motorEvento;
    private EventInstance motor;

    void Start()
    {
        motor = RuntimeManager.CreateInstance(motorEvento);
        RuntimeManager.AttachInstanceToGameObject(motor, gameObject);
        motor.start();
    }

    void Update()
    {
        float rpm = CalcularRPM();
        motor.setParameterByName("RPM", rpm);
    }

    void OnDestroy()
    {
        motor.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        motor.release();
    }

    float CalcularRPM() => 1500f; // reemplazar por la lógica del auto
}
```

* Parámetro global:

```csharp
RuntimeManager.StudioSystem.setParameterByName("Peligro", 2f);
```

**IMPORTANTE**
* Toda `EventInstance` creada con `CreateInstance` debe liberarse con `release()`. Si no, queda ocupando memoria.

## Bancos

* El **Master Bank** (y su `.strings.bank`) es obligatorio: contiene la estructura de mezcla
* Se pueden crear bancos por nivel o tipo de contenido y asignar eventos a cada uno
* En Unity, *FMOD > Edit Settings* define qué bancos se cargan al inicio; otros se cargan con **Studio Bank Loader** o código

## Música en FMOD

* La música se arma **dentro de un evento** usando la línea de tiempo:
  * **Tempo markers** definen tempo y compás
  * **Loop regions** hacen loop de una sección
  * **Destination markers** y **Transition markers / regions**: saltan a otra sección cuando se cumple una condición de parámetro
  * **Quantization**: las transiciones esperan al próximo pulso o compás
  * **Transition timelines**: un puente que se reproduce al saltar
* **Remezcla vertical**: varias pistas con automatización de volumen sobre un parámetro `Intensidad`
* **Stingers**: un *Event Instrument* o instrumento con cuantización disparado por un parámetro

## Mezcla en el motor

* Ventana **Mixer** (`Ctrl+2`): buses, VCAs, efectos, sends a buses de retorno (reverb)
* **VCAs**: controlan el volumen de grupos sin afectar el ruteo. Ideales para el menú de opciones:

```csharp
FMOD.Studio.VCA vcaMusica = RuntimeManager.GetVCA("vca:/Musica");
vcaMusica.setVolume(0.5f);
```

* **Snapshots**: cambian la mezcla; se disparan como un evento (instrumento de snapshot) o desde código
* **Live Update**: *File > Connect to Game* para mezclar con el juego corriendo
* **Profiler**: grabación de sesiones con voces, CPU y memoria

## Macros del evento

* En el panel **Event Macros**:
  * **Max Instances** y **Stealing** (*Oldest*, *Quietest*, *Virtualize*, *None*): limitación de voces por evento
  * **Cooldown**: tiempo mínimo entre disparos del mismo evento
  * **Priority**: importancia para la virtualización
  * **Pitch** y **Volume** del evento completo
  * **Persistent**: el evento sigue vivo aunque la línea de tiempo termine (útil para eventos controlados solo por parámetros)

## Callbacks: marcadores y pulsos

* FMOD puede avisar al juego cuando la línea de tiempo pasa por un **marcador** o un **pulso**:

```csharp
using System;
using System.Runtime.InteropServices;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class SyncFMOD : MonoBehaviour
{
    [SerializeField] private EventReference musica;
    private EventInstance instancia;
    private EVENT_CALLBACK callback;

    // Datos compartidos entre el hilo de audio y Unity
    private static int ultimoPulso;
    private static string ultimoMarcador = "";

    void Start()
    {
        callback = new EVENT_CALLBACK(AlRecibir);
        instancia = RuntimeManager.CreateInstance(musica);
        instancia.setCallback(callback,
            EVENT_CALLBACK_TYPE.TIMELINE_BEAT | EVENT_CALLBACK_TYPE.TIMELINE_MARKER);
        instancia.start();
    }

    [AOT.MonoPInvokeCallback(typeof(EVENT_CALLBACK))]
    static FMOD.RESULT AlRecibir(EVENT_CALLBACK_TYPE tipo, IntPtr evento, IntPtr parametros)
    {
        if (tipo == EVENT_CALLBACK_TYPE.TIMELINE_BEAT)
        {
            var b = (TIMELINE_BEAT_PROPERTIES)Marshal.PtrToStructure(
                parametros, typeof(TIMELINE_BEAT_PROPERTIES));
            ultimoPulso = b.beat;
        }
        else if (tipo == EVENT_CALLBACK_TYPE.TIMELINE_MARKER)
        {
            var m = (TIMELINE_MARKER_PROPERTIES)Marshal.PtrToStructure(
                parametros, typeof(TIMELINE_MARKER_PROPERTIES));
            ultimoMarcador = m.name;
        }
        return FMOD.RESULT.OK;
    }

    void Update()
    {
        // Leer acá (hilo principal) los valores que dejó el callback
    }

    void OnDestroy()
    {
        instancia.setCallback(null);
        instancia.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        instancia.release();
    }
}
```

**IMPORTANTE**
* Los callbacks llegan desde el **hilo de audio**: no se puede tocar objetos de Unity desde ahí. Guardar el dato y usarlo en `Update`.

## Programmer Instruments y Audio Tables

* Un **Programmer Instrument** es un "hueco" en el evento que el código llena con un sonido en tiempo de ejecución
* Con **Audio Tables** (tablas de archivos por clave) se usa para diálogo: el evento `event:/VO/Dialogo` es único, y el código le pasa la clave `VO_Q01_MERCHANT_003`
* Ver [Diálogo, voces y localización](dialogo-vo.md)

## Efectos y plugins

* Efectos incluidos: EQ, compresor, limitador, reverb, delay, chorus, flanger, distorsión, *Transceiver* (envía audio entre eventos), *Convolution Reverb*, *Multiband Dynamics*
* Plugins de terceros: Steam Audio, Meta XR Audio, Resonance Audio
* **Sidechain**: un compresor en el bus de música con sidechain desde el bus de diálogo

## Scripting en FMOD Studio

* FMOD Studio tiene una consola de **JavaScript** (*Window > Console*) y scripts en la carpeta `Scripts/` del proyecto
* Permiten automatizar: crear eventos desde archivos, renombrar, asignar bancos

## Ejemplos resueltos

### Ejemplo resuelto: parámetro local vs. global
| Parámetro | Tipo | Por qué |
|---|---|---|
| `RPM` del auto | Local | Cada auto tiene sus RPM |
| `Hora` (día/noche) | Global | Es la misma para todo el mundo |
| `Distancia al jefe` | Local | Depende de cada instancia |
| `Intensidad` de la música | Global | Hay una sola música |

### Ejemplo de código
```csharp
var motor = FMODUnity.RuntimeManager.CreateInstance("event:/Vehicle/Engine");
motor.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(gameObject));
motor.start();
// cada frame: motor.setParameterByName("RPM", rpmActual);
// al destruir:
motor.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
motor.release();
```

### Contraejemplo
* Crear una instancia nueva del motor en cada frame sin liberarla: miles de instancias en memoria en un minuto

## Errores frecuentes

* Instancias de eventos que nunca se liberan
* Parámetros sin rango ni curvas pensadas
* Bancos sin organizar (todo en Master)
* Callbacks de música usados para lógica que no necesita sincronía

## Actividades prácticas

* [Trabajos prácticos de GA09](../ejercicios/consignas/fmod/README.md) · [Resoluciones](../ejercicios/resultados/fmod/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Eventos bien construidos y parámetros con rango y curvas
* Música adaptativa sincronizada
* Mezcla con VCAs y snapshots
* Gestión correcta de instancias y bancos
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [FMOD Studio — documentación](https://www.fmod.com/docs)
* [FMOD for Unity — documentación](https://www.fmod.com/docs/2.03/unity/welcome.html)
* Tutoriales oficiales en el canal de YouTube de FMOD

## Autoevaluación
1. ¿Qué instrumento usarías para one-shots de ambiente aleatorios?
2. ¿Qué diferencia hay entre un parámetro local y uno global?
3. ¿Qué pasa si no llamás a `release()` en una EventInstance?
4. ¿Para qué sirven las VCAs?
5. ¿Qué macro del evento usarías para que un disparo no suene más de 6 veces a la vez?
6. ¿Cómo se hace una transición musical cuantizada en FMOD?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. El **Scatterer Instrument**.
2. Un parámetro **local** pertenece a cada instancia de un evento (las RPM de cada auto); uno **global** es único para todo el proyecto (la hora del día).
3. La instancia queda en memoria aunque haya terminado: se acumulan instancias (pérdida de memoria) y pueden agotarse los recursos de voces.
4. Para controlar el volumen de varios buses o eventos a la vez, como un fader de usuario (por ejemplo, los sliders de música y efectos del menú).
5. **Max Instances** = 6, con el modo de *Stealing* adecuado (por ejemplo, *Oldest*).
6. Con **transition regions** o **transition markers** cuantizados (al compás o al pulso) en la línea de tiempo, activados por un parámetro; opcionalmente con una **transition timeline** para el pasaje.

</details>
