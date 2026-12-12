# GA07 — Wwise y Unity

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Audio Interactivo · **Clases:** 5 · **Correlativas:** GA04, GA06
>
> **Objetivos de aprendizaje**
> * Entender qué resuelve un middleware y cómo se integra con el motor
> * Organizar sonidos en contenedores y configurar Positioning y atenuación
> * Usar Game Syncs (Switches, RTPC, States) para que el audio responda al juego
> * Armar buses, auxiliares, música interactiva y SoundBanks, y medir con el Profiler
>
> **Conocimientos previos:** GA04, GA06
>
> **Nota del departamento:** la mayor parte de la lógica se resuelve dentro de Wwise, sin programar. Los ejercicios que llaman a Wwise desde C# tienen guía paso a paso y la alternativa de usar los componentes de la integración en el Inspector

## ¿Qué es un middleware?

* Un **middleware de audio** es un programa que se ubica entre el DAW y el motor del juego
* Permite al sonidista diseñar el **comportamiento** del sonido (variaciones, lógica, mezcla, música interactiva) **sin depender del programador** para cada cambio
* El programador solo dispara **eventos** y envía **valores**; el resto se decide en el middleware
* Los dos más usados en la industria: **Audiokinetic Wwise** y **FMOD Studio**
* Ventajas frente al audio nativo del motor:
  * Contenedores de variación y lógica musical avanzada
  * Mezcla en tiempo real conectada al juego (*live editing*)
  * Profiler para ver qué suena, cuántas voces hay y cuánta memoria/CPU usa
  * Compresión y gestión de memoria por plataforma

## Integración

1. Instalar el **Audiokinetic Launcher**
2. Desde el Launcher, instalar Wwise (con los paquetes de las plataformas necesarias)
3. En la pestaña **Unity** del Launcher, elegir el proyecto de Unity y hacer **Integrate Wwise into Project**
4. Se crea un proyecto de Wwise (`.wproj`) vinculado
5. En Unity aparece el menú **Wwise** y la ventana **Wwise Picker** (para arrastrar eventos a la escena)

**IMPORTANTE**
* Cerrá Unity antes de integrar y hacé un commit antes, por las dudas.
* La versión de Wwise y la de la integración tienen que coincidir.

## Jerarquías y contenedores

* En el **Project Explorer** de Wwise, la pestaña **Audio** tiene:
  * **Actor-Mixer Hierarchy** (en Wwise 2024 se unificó con *Containers*): sonidos y SFX
  * **Interactive Music Hierarchy**: música
  * **Master-Mixer Hierarchy**: los buses de mezcla
* Un **Sound SFX** es un objeto que contiene un archivo de audio
* **Contenedores**:

| Contenedor | Qué hace | Ejemplo |
|---|---|---|
| **Random Container** | Elige un hijo al azar (*Shuffle* evita repetir los últimos N) | Pasos, disparos |
| **Sequence Container** | Reproduce los hijos en orden | Recarga de arma: sacar cargador → poner → montar |
| **Switch Container** | Elige el hijo según un *Switch* o *State* | Pasos según superficie: pasto / madera / metal |
| **Blend Container** | Mezcla hijos según un RTPC con *crossfade* | Motor del auto: ralentí → medio → alto |
| **Actor-Mixer** | Agrupa objetos para aplicar propiedades en común (no afecta el ruteo) | Todos los sonidos del jugador |

* En cada objeto se pueden aleatorizar volumen, pitch y filtros con el botón **Randomizer**

## Eventos

* Un **Event** es lo que el juego llama. Contiene **acciones**: `Play`, `Stop`, `Pause`, `Set Switch`, `Set State`, `Set Voice Volume`, etc.
* Convención de nombres: `Play_Footstep`, `Stop_Amb_Forest`, `Play_UI_Confirm`
* En Unity podemos:
  * Usar el componente **AkEvent** (sin código), que se dispara con *Start*, *Trigger Enter*, *Destroy*, etc.
  * O llamarlo desde código con un campo `AK.Wwise.Event`:

```csharp
using UnityEngine;

public class PasosWwise : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event pasoEvento;
    [SerializeField] private AK.Wwise.Switch superficie;

    // Llamado desde un Animation Event
    public void Paso()
    {
        superficie.SetValue(gameObject);
        pasoEvento.Post(gameObject);
    }
}
```

* El `gameObject` que pasamos es el **emisor**: Wwise usa su posición para espacializar
* Todo objeto que emite sonido necesita un componente **AkGameObj** (se agrega solo al postear un evento)
* El **Listener** es el componente **AkAudioListener** (normalmente en la cámara)

## Game Syncs: RTPC, Switches y States

* **RTPC** (*Real-Time Parameter Control*): un valor numérico que el juego envía y que controla propiedades con curvas (volumen, pitch, filtros, efectos, blend)

```csharp
[SerializeField] private AK.Wwise.RTPC velocidadAuto;

void Update()
{
    velocidadAuto.SetValue(gameObject, rigidbody.linearVelocity.magnitude);
}
```

* **Switch**: valor discreto **por objeto** (este enemigo camina en pasto, aquel en metal)
* **State**: valor discreto **global** (el juego está en `Combate` o en `Exploración`; el jugador está `BajoElAgua`)
  * Los States pueden cambiar propiedades de buses y objetos: ideal para mezclas por situación
* Equivalentes por código (API directa):

```csharp
AkSoundEngine.SetState("EstadoJuego", "Combate");
AkSoundEngine.SetSwitch("Superficie", "Madera", gameObject);
AkSoundEngine.SetRTPCValue("Vida", 35f);
```

**IMPORTANTE**
* En Wwise 2024.1 o posterior la clase `AkSoundEngine` pasó a llamarse `AkUnitySoundEngine`. Los tipos `AK.Wwise.*` funcionan igual en ambas versiones.

## SoundBanks

* Un **SoundBank** es el paquete que el juego carga: contiene la información de eventos y (opcionalmente) los audios
* Desde Wwise 2022, la opción **Auto-Defined SoundBanks** crea bancos automáticamente por evento y simplifica mucho el trabajo
* Para proyectos chicos: un banco `Main` con todo. Para grandes: bancos por nivel o por personaje, para controlar memoria
* Después de cambios en Wwise, hay que **generar los SoundBanks** (`F7` o *Generate All*) para escucharlos en Unity
* Con **Live Editing** (*Remote > Connect* a Unity en Play) se ajustan volúmenes y curvas mientras se juega

## Música interactiva en Wwise

* Objetos de música:
  * **Music Segment**: un fragmento con tempo y compás definidos (y *Entry/Exit cues*)
  * **Music Track**: una pista dentro del segmento (puede ser *Random Step*, *Sequence Step* o *Switch*)
  * **Music Playlist Container**: ordena segmentos (secuencia, random, loops)
  * **Music Switch Container**: cambia de playlist según un State o Switch
* **Transiciones**: se definen en el *Transition Matrix* del Switch Container: desde dónde a dónde, en qué punto (*Next Bar*, *Next Beat*, *Next Cue*, *Immediate*), con o sin segmento de transición y con fades
* **Stingers**: fragmentos cortos que se disparan encima de la música con un **Trigger** y se cuantizan al pulso
* **Remezcla vertical**: varios Music Tracks en un segmento con volumen controlado por RTPC o State
* Lo desarrollamos a fondo en [Música en escenas no lineales](musica-adaptativa.md)

## Profiler

* Con Unity en Play, en Wwise: *Remote > Connect*
* Layout **Profiler** (`F6`):
  * **Capture Log**: todo lo que pasa (eventos, voces, errores)
  * **Advanced Profiler > Voices**: qué suena, por qué bus y con qué volumen
  * **Performance Monitor**: CPU, memoria, cantidad de voces
* Errores comunes que se ven ahí: eventos que no existen en el banco cargado, voces que nunca se detienen, emisores sin posición

## Positioning y atenuación

* En cada objeto (pestaña **Positioning**):
  * **Listener Relative Routing** + **3D Spatialization**: *None* (2D), *Position*, *Position + Orientation*
  * **Speaker Panning / 3D Spatialization Mix**
  * **Attenuation ShareSet**: curvas reutilizables por distancia para volumen, filtros (LPF/HPF), spread, focus, envíos auxiliares
  * **Cone attenuation**: atenuación según la orientación del emisor (un megáfono)
  * **Automation**: trayectorias para sonidos 2D/3D que se mueven solos (ej. pájaro volando alrededor)
* Las **ShareSets** se reutilizan: un cambio en "Attenuation_Weapons" afecta a todas las armas

## Buses, auxiliares y reverb

* **Audio Bus**: ruteo y mezcla (volumen, efectos, ducking automático con *Auto-ducking*)
* **Auxiliary Bus**: retorno para efectos (reverbs). Los objetos envían señal con:
  * **User-Defined Auxiliary Sends** (fijos en el objeto)
  * **Game-Defined Auxiliary Sends** (definidos por el juego según la zona)
* En Unity: componente **AkEnvironment** (zonas con collider que asignan un aux bus) y **AkEnvironmentPortal** (mezcla entre dos zonas en una puerta)

## Wwise Spatial Audio en Unity

* Sistema de **rooms y portals**: modela habitaciones y aberturas
  * **AkRoom**: un collider que define una habitación con su reverb (aux bus)
  * **AkRoomPortal**: una abertura (puerta, ventana) entre rooms; el sonido de otra habitación "sale" por el portal
  * **AkSurfaceReflector**: geometría para reflexiones tempranas y difracción (*Reflect*)
  * **AkSpatialAudioEmitter / Listener**: componentes en emisores y listener
* Resultado: oclusión, difracción y transmisión más realistas que con zonas simples

## Callbacks: sincronizar el juego con la música

* Wwise puede **avisarle al juego** cuándo pasa algo en la música (pulso, compás, marcador, fin):

```csharp
using UnityEngine;

public class SyncMusica : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event musica;

    void Start()
    {
        musica.Post(gameObject,
            (uint)(AkCallbackType.AK_MusicSyncBeat | AkCallbackType.AK_MusicSyncBar),
            AlRecibir);
    }

    void AlRecibir(object cookie, AkCallbackType tipo, AkCallbackInfo info)
    {
        if (tipo == AkCallbackType.AK_MusicSyncBeat)
            Debug.Log("Pulso");          // ej. hacer latir la UI
        else if (tipo == AkCallbackType.AK_MusicSyncBar)
            Debug.Log("Compás");
    }
}
```

* Usos: luces que laten con la música, enemigos que atacan a tempo, juegos de ritmo

## Trabajo en equipo con Wwise

* El proyecto se guarda en **Work Units** (`.wwu`, archivos XML): dividir por categoría (Player, Weapons, Music) para que varias personas trabajen sin conflictos
* Versionar los `.wwu` y los `Originals/` (audios fuente). **No** versionar `GeneratedSoundBanks/` si se generan en el build
* **ReaWwise**: extensión de Reaper que exporta y crea objetos en Wwise automáticamente desde el render
* **WAAPI** (*Wwise Authoring API*): automatizar tareas de Wwise con scripts (Python/JavaScript), por ejemplo importar 300 archivos y crear sus contenedores

## Ejemplos resueltos

### Ejemplo resuelto: elegir contenedor
| Sonido | Contenedor | Por qué |
|---|---|---|
| Pasos por superficie | Switch Container con Random Containers | La superficie elige el grupo; dentro, variación |
| Motor de auto | Blend Container con RTPC de RPM | Crossfade continuo entre capas |
| Recarga | Sequence Container | Partes en orden |
| Golpes | Random Container | Variación sin repetir |

### Ejemplo de código
```csharp
AkSoundEngine.SetSwitch("Surface", "Wood", gameObject);   // primero el switch
AkSoundEngine.PostEvent("Play_Footstep", gameObject);       // después el evento
```

### Contraejemplo
* Usar un State para la superficie de los pasos: el State es global y todos los personajes pasarían a sonar en madera

## Errores frecuentes

* Lógica de variación hecha en el motor cuando Wwise la resuelve mejor
* Eventos sin Stop (loops colgados)
* RTPC sin rango definido ni curvas revisadas
* SoundBanks gigantes que cargan todo al inicio
* No usar el Profiler hasta que algo falla

## Actividades prácticas

* [Trabajos prácticos de GA07](../ejercicios/consignas/wwise/README.md) · [Resoluciones](../ejercicios/resultados/wwise/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Jerarquía ordenada y nomenclatura consistente
* Game Syncs que responden al juego con precisión
* Mezcla con buses y estados
* Uso del Profiler para verificar voces y memoria
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Audiokinetic — Wwise Fundamentals (curso gratuito y certificación)](https://www.audiokinetic.com/learn/certifications/)
* [Wwise Unity Integration — documentación](https://www.audiokinetic.com/library/edge/?source=Unity&id=index.html)
* [Wwise 101 (certificación)](https://www.audiokinetic.com/learn/certifications/)

## Autoevaluación
1. ¿Qué contenedor usarías para pasos según superficie? ¿Y para el motor de un auto?
2. ¿Cuál es la diferencia entre un Switch y un State?
3. ¿Qué es un RTPC? Dá dos ejemplos.
4. ¿Qué pasa si cambiás algo en Wwise y no generás los SoundBanks?
5. ¿Qué componente de Unity define una habitación en Wwise Spatial Audio?
6. ¿Desde qué hilo llegan los callbacks y qué precauciones hay que tener?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. Pasos según superficie: **Switch Container**. Motor de un auto: **Blend Container** con un RTPC.
2. Un **Switch** es por objeto de juego (cada personaje pisa su superficie); un **State** es global y suele cambiar la mezcla de todo el juego (exploración, combate, pausa).
3. Un parámetro continuo que envía el juego y que controla propiedades en Wwise mediante curvas. Ejemplos: vida del jugador (filtro), RPM del motor (pitch y capas), fuerza del viento.
4. El juego sigue usando los bancos viejos: los cambios no se escuchan o aparecen errores de eventos que no existen.
5. **AkRoom** (con **AkRoomPortal** para las aberturas).
6. En la integración de Unity, el gestor de callbacks de Wwise los entrega en el hilo principal durante su actualización, así que se puede usar la API de Unity, pero llegan con un pequeño desfasaje respecto del audio. Precauciones: no hacer trabajo pesado en el callback, verificar que el objeto todavía exista y filtrar por tipo de callback.

</details>
