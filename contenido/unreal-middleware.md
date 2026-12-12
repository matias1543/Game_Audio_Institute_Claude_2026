# GA11 — Unreal Engine con Wwise y FMOD

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Implementación Técnica de Audio (invitado: Profesor especializado en Unreal Engine) · **Clases:** 3 · **Correlativas:** GA05, GA09
>
> **Objetivos de aprendizaje**
> * Usar el audio nativo de Unreal con Blueprints
> * Configurar atenuación, concurrencia y submixes
> * Integrar Wwise y FMOD en Unreal
> * Usar Audio Modulation, Sequencer y las herramientas de depuración
>
> **Conocimientos previos:** GA05, GA09
>
> **Nota del departamento:** todo se puede resolver con **Blueprints**. El ejercicio de pasos tiene además una versión en C++ para quien quiera ir por la ruta con código

## El audio de Unreal

* Unreal Engine 5 tiene un motor de audio nativo muy completo (*Audio Mixer*)
* Assets principales:
  * **Sound Wave**: el archivo importado
  * **Sound Cue**: grafo de nodos para variaciones, mezclas, random, modulación (sistema clásico)
  * **MetaSound Source**: el sistema moderno de diseño sonoro procedural (lo vemos en [GA12](metasounds-cpp.md))
  * **Sound Attenuation**: configuración reutilizable de atenuación y espacialización
  * **Sound Class / Sound Submix / Sound Mix**: organización y mezcla
  * **Sound Concurrency**: cuántas instancias de un sonido pueden sonar a la vez
* **Escenario de prueba**: proyecto con plantilla *First Person* o *Third Person*, un mapa con zonas distintas (interior, exterior, cueva, agua)

## Blueprints para sonidistas

* **Blueprints** son el sistema de programación visual de Unreal
* Nodos de audio más usados:

| Nodo | Uso |
|---|---|
| `Play Sound 2D` | UI, música, sonidos sin posición |
| `Play Sound at Location` | One-shot en un punto del mundo |
| `Spawn Sound Attached` | Sonido pegado a un actor o hueso, devuelve un **Audio Component** |
| `Audio Component > Play / Stop / Fade In / Fade Out` | Control de un sonido continuo |
| `Set Float Parameter` / `Set Trigger Parameter` | Enviar valores a un MetaSound |

* Eventos típicos donde disparar audio:
  * `Event BeginPlay`, `Event Tick`
  * `On Component Begin Overlap` / `End Overlap` (triggers)
  * `Event Hit` (colisiones)
  * Input actions (teclas)
* **Anim Notifies**: en el editor de animación, una notificación *Play Sound* en el frame exacto (pasos, golpes). Se puede usar un *Anim Notify* personalizado para elegir la superficie con un *Line Trace* hacia abajo y el **Physical Material** del piso

## Atenuación, concurrencia y submixes

* **Sound Attenuation**: radio interno, distancia de caída, función de caída, espacialización (Panning o HRTF), *Air Absorption*, oclusión, *focus*, envíos a reverb
* **Reverb**: con **Audio Volumes** (zonas con reverb y ajustes de interior/exterior) o envíos a **Submix** con efectos
* **Sound Concurrency**: limita instancias (ej. máximo 6 disparos simultáneos; resolución *Stop Oldest*, *Stop Quietest*…)
* **Sound Class / Submix**: grupos para volumen (opciones del juego) y procesamiento
* **Sound Mix / Control Bus (Audio Modulation)**: cambios de mezcla por situación (pausa, bajo el agua)

## Wwise en Unreal

1. Con el **Audiokinetic Launcher**, pestaña Unreal, *Integrate Wwise into Project*
2. Se agrega el plugin al proyecto (`Plugins/Wwise`) y un proyecto de Wwise
3. En Unreal aparecen los **Wwise Browser** y los assets `AkAudioEvent`, `AkRtpc`, `AkSwitchValue`, `AkStateValue`
4. Desde Wwise 2022 en adelante el flujo recomendado es con **Auto-Defined SoundBanks** y generación desde el Wwise Browser

* Nodos/componentes:
  * **AkComponent**: emisor en un actor
  * `Post Event` / `Post Event at Location`
  * `Set RTPC Value`, `Set Switch`, `Set State`
  * **AkReverbVolume** / **AkSpatialAudioVolume**: reverb y *Spatial Audio* (rooms y portals)
  * **AkAmbientSound**: emisor fijo para ambientes
* **Wwise Spatial Audio** en Unreal: rooms, portals, difracción y transmisión. Muy útil para interiores
* El **Listener** de Wwise se asigna automáticamente al *Player Controller*

## FMOD en Unreal

1. Descargar **FMOD for Unreal** para la versión exacta del motor y copiarlo en `Plugins/FMODStudio`
2. En *Project Settings > FMOD Studio*: ruta a los bancos compilados
3. En FMOD Studio, *Build* genera los bancos; Unreal los importa como assets `FMODEvent`

* Nodos/componentes:
  * **FMOD Audio Component** (en un actor)
  * `Play Event 2D`, `Play Event at Location`, `Play Event Attached`
  * `Set Parameter` (en componente) / `Set Global Parameter by Name`
  * **FMOD Ambient Sound** (actor arrastrable al nivel)
  * Anim Notify **FMOD Play Event**
* **Live Update**: conectar FMOD Studio al juego en el editor (*Play In Editor*)

**IMPORTANTE**
* En un proyecto se usa **un solo** sistema principal: Wwise, FMOD o el audio nativo. Desactivá lo que no uses para evitar conflictos de listener y de memoria.

## Source effects y Submix effects

* **Source Effect Chains**: efectos aplicados a un sonido individual (EQ, filtro, bitcrusher, chorus…)
* **Submixes**: buses con efectos (reverb, compresión, EQ, delay). Un sonido envía a uno o más submixes
* **Submix Effect Presets**: reverb, convolución, dinámica multibanda, *Submix Effect Tap* (análisis)

## Audio Modulation

* Plugin **Audio Modulation**: sistema moderno de mezcla
  * **Control Bus**: un valor (0–1) que controla volumen, pitch, filtros de un grupo de sonidos
  * **Control Bus Mix**: un "snapshot" que mueve varios Control Buses a la vez (ej. *Mix_Pausa*)
  * **Modulation Generators**: LFOs y envolventes que modulan en el tiempo
  * **Parameter Patches**: combinan varios buses en un valor final
* Uso típico: sliders de opciones, estados de mezcla, ducking

## Audio Gameplay Volumes

* Plugin **Audio Gameplay Volume**: zonas que cambian el audio cuando el **listener** entra (reverb, filtro, submix sends, Control Bus Mix)
* Reemplazo moderno de los Audio Volumes clásicos, más flexible y componible

## Cinemáticas con Sequencer

* **Sequencer** es el editor de cinemáticas de Unreal
* **Audio Track**: sonidos sobre la línea de tiempo
* Eventos de Wwise/FMOD en Sequencer con sus pistas específicas (*Ak Audio Event Track*, *FMOD Event Track*)
* Sincronizar con **Event Tracks** para disparar lógica de audio en frames exactos

## Depuración en Unreal

* Comandos de consola (`` ` ``):
  * `au.Debug.Sounds 1`: lista de sonidos activos
  * `au.3dVisualize.Enabled 1`: dibuja los emisores en el mundo
  * `stat SoundWaves`, `stat SoundCues`, `stat Sounds`
  * `au.Debug.SoloSoundWave <nombre>`: escuchar solo un sonido
* **Unreal Insights**: perfilado de CPU y memoria (canal *Audio*)
* **Audio Insights** (UE 5.4+): herramienta dedicada para visualizar sonidos activos, submixes y voces

## Ejemplos resueltos

### Ejemplo resuelto: qué nodo usar
| Situación | Nodo | Por qué |
|---|---|---|
| Explosión en un punto | `Play Sound at Location` | Un one-shot que queda en el lugar |
| Pasos de un personaje | `Spawn Sound Attached` | Sigue al personaje mientras suena |
| Música | `Spawn Sound 2D` | No tiene posición |
| Motor de un auto | `Audio Component` en el actor | Loop que se controla con parámetros |

### Ejemplo en un juego
* Una Sound Concurrency de "máximo 5, detener el más viejo" en las armas evita que un grupo de enemigos disparando a la vez sature la mezcla

### Contraejemplo
* Usar `Play Sound at Location` para los pasos: el sonido queda donde se dio el paso mientras el personaje sigue corriendo

## Errores frecuentes

* Ignorar la concurrencia y saturar las voces
* Atenuaciones distintas para cada sonido en lugar de assets compartidos
* Mezclar audio nativo y middleware sin un criterio claro
* No probar en una build empaquetada

## Actividades prácticas

* [Trabajos prácticos de GA11](../ejercicios/consignas/unreal/README.md) · [Resoluciones](../ejercicios/resultados/unreal/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Blueprints claros y reutilizables
* Atenuación y concurrencia configuradas
* Integración del middleware funcionando
* Depuración documentada
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Unreal Engine — documentación de audio](https://dev.epicgames.com/documentation/en-us/unreal-engine/working-with-audio-in-unreal-engine)
* [Wwise Unreal Integration — documentación](https://www.audiokinetic.com/library/edge/?source=UE4&id=index.html)
* [FMOD for Unreal — documentación](https://www.fmod.com/docs/2.03/unreal/welcome.html)

## Autoevaluación
1. ¿Qué diferencia hay entre un Sound Cue y un MetaSound Source?
2. ¿Qué nodo usarías para un sonido que sigue a un personaje?
3. ¿Para qué sirve Sound Concurrency?
4. ¿Qué es un Control Bus Mix?
5. Nombrá dos componentes de Wwise y dos de FMOD para Unreal.
6. ¿Qué comando de consola muestra los sonidos activos?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. El **Sound Cue** es un grafo de nodos para combinar y variar samples (random, modulator, mezcla); el **MetaSound Source** es un sistema de procesamiento de audio programable con control preciso de tiempo, síntesis y parámetros.
2. `Spawn Sound Attached` (o un `Audio Component` en el personaje).
3. Para limitar cuántas instancias de un grupo de sonidos suenan a la vez y decidir qué hacer al superar el límite (detener el más viejo, el más bajo o no reproducir el nuevo).
4. Un conjunto de valores para varios Control Buses que se activa de una vez: funciona como un snapshot de mezcla (por ejemplo, la pausa).
5. Wwise: `AkComponent` y `AkSpatialAudioVolume` (también `AkAcousticPortal`). FMOD: `FMOD Audio Component` y `FMOD Ambient Sound`.
6. `au.Debug.Sounds 1` (también `stat SoundWaves` y `stat Sounds`).

</details>
