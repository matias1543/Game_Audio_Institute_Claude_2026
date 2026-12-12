# GA14 — Optimización y plataformas

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Implementación Técnica de Audio (invitado: Profesor de Optimización y Rendimiento) · **Clases:** 1 · **Correlativas:** GA13
>
> **Objetivos de aprendizaje**
> * Elegir compresión, calidad y carga por tipo de sonido y plataforma
> * Manejar memoria, streaming y CPU
> * Medir con los profilers y armar un presupuesto de audio
>
> **Conocimientos previos:** GA13

## ¿Por qué optimizar el audio?

* El audio compite por los mismos recursos que el resto del juego:
  * **Memoria (RAM)**: los sonidos cargados ocupan lugar
  * **CPU**: decodificar, mezclar, aplicar efectos y espacializar cuesta
  * **Disco / descarga**: el tamaño del juego importa (especialmente en mobile y consolas portátiles)
  * **I/O**: el streaming desde disco compite con texturas y niveles
* El equipo técnico suele darle al audio un **presupuesto** (*budget*): ej. 150 MB de memoria y 5 % de CPU en consola, o 40 MB en mobile

## Compresión por plataforma

| Códec | Calidad | Costo de CPU | Uso típico |
|---|---|---|---|
| **PCM** | Perfecta | Mínimo | Sonidos muy cortos y críticos en latencia |
| **ADPCM** | Media (≈ 4:1) | Bajo | SFX cortos y frecuentes |
| **Vorbis** | Alta (ajustable) | Medio | Música, ambientes, diálogo |
| **Opus** | Muy alta a bitrate bajo | Medio | Diálogo, música, mobile (soportado por Wwise y FMOD) |
| **Códecs de hardware** (ATRAC9 en PlayStation, XMA en Xbox) | Alta | Muy bajo (decodifica el hardware) | Consolas |

* Regla práctica: **cortos y frecuentes** → poco costo de CPU (PCM/ADPCM); **largos** → mucha compresión + streaming
* **Sample rate por asset**: un sonido grave o filtrado puede bajarse a 24 o 32 kHz sin pérdida audible
* Configurar **por plataforma**: en Wwise con *Conversion Settings* (ShareSets), en FMOD con *Platform Encoding*, en Unity con overrides de importación, en Unreal con *Compression Quality* y *Platform Settings*

## Memoria y streaming

* **Cargado en memoria** (*decompress on load / in memory*): latencia cero, ocupa RAM
* **Streaming**: se lee del disco mientras suena. Ocupa poca RAM, pero tiene latencia de inicio
  * Solución: **prefetch / zero-latency** (Wwise) — cargar el principio en memoria y streamear el resto
* **Gestión de bancos**: cargar y descargar bancos por nivel o zona (no todo el juego al inicio)
* Wwise: **Media pools**, *Auto-Defined SoundBanks* con carga por evento; FMOD: *Load Sample Data* bajo demanda

## CPU

* Factores que más consumen:
  * Cantidad de **voces físicas** simultáneas
  * **Efectos en tiempo real** (reverbs de convolución, pitch shifters, espacializadores HRTF)
  * **Decodificación** de formatos comprimidos
  * **Cálculo de oclusión / ray tracing** de audio
* Estrategias:
  * Limitar voces y virtualizar lo inaudible
  * Reverbs en **buses** (una reverb para todos), no una por objeto
  * Espacialización HRTF solo para lo importante; *panning* simple para el resto
  * Actualizar parámetros (RTPC) solo cuando cambian, no en cada frame si no hace falta
  * Oclusión con **frecuencia de actualización** reducida
* **Profiling**: medir antes de optimizar. Profilers de Wwise y FMOD, Unity Profiler (Audio), Unreal Insights

## Particularidades por plataforma

* **PC**: gran variedad de hardware y salidas. Probar con distintas configuraciones de audio de Windows y auriculares
* **Consolas** (PlayStation, Xbox, Nintendo Switch):
  * Códecs de hardware, audio 3D de plataforma (Tempest 3D, Windows Sonic / Dolby Atmos)
  * **Requisitos de certificación** de cada fabricante (ej. comportamiento del audio al suspender, al desconectar auriculares, al cambiar de usuario). Se obtienen al ser desarrollador registrado
  * Switch / portátiles: presupuestos de memoria y CPU más ajustados
* **Mobile (iOS / Android)**:
  * Parlante del teléfono: casi nada de graves por debajo de ≈ 200 Hz → los sonidos importantes deben tener contenido en medios
  * Muchos juegan **sin sonido**: el juego tiene que funcionar sin audio (redundancia visual)
  * Respetar el **modo silencio** y la **música del usuario** (iOS: *audio session category*; Android: *audio focus*)
  * Pausar el audio al pasar a segundo plano
  * Latencia variable en Android
  * Tamaño de descarga muy sensible
* **Web (WebGL / WebGPU)**:
  * El navegador no permite reproducir audio **hasta que el usuario interactúa** (política de autoplay)
  * Usar formatos soportados por todos los navegadores y bancos pequeños
* **VR / AR**: ver [Audio inmersivo](audio-inmersivo.md). Prioridad absoluta a la espacialización y a la latencia baja

## Checklist de optimización

* [ ] Cada asset tiene códec y sample rate adecuados a su uso
* [ ] Música, ambientes largos y diálogo están en streaming (con prefetch si hace falta)
* [ ] Los bancos se cargan y descargan por zona
* [ ] Hay límites de voces por grupo y global
* [ ] Las reverbs están en buses
* [ ] No hay instancias de eventos sin liberar (memory leaks)
* [ ] El Profiler muestra CPU y memoria dentro del presupuesto en el peor caso (combate grande)
* [ ] El tamaño total del audio en el build está documentado

## Ejemplos resueltos

### Ejemplo resuelto: memoria de un banco
* 40 disparos de 0,4 s, mono, 48 kHz, 16 bit = 40 × 0,4 × 48.000 × 2 bytes ≈ **1,5 MB** en PCM
* En ADPCM (≈ 3,5 veces menos): ≈ **0,44 MB**, con muy poco costo de CPU al decodificar
* Una música de 3 minutos estéreo en PCM ocupa ≈ 34,6 MB: por eso va en streaming y comprimida

### Ejemplo en un juego
* En los juegos web, la música empieza en la pantalla de título después del primer clic: los navegadores no permiten reproducir audio antes de una interacción

### Contraejemplo
* Comprimir en Vorbis un disparo de arma automática que suena 15 veces por segundo: el costo de decodificar se multiplica y el ahorro de memoria es mínimo

## Errores frecuentes

* Misma configuración para todas las plataformas
* Streaming de sonidos cortos y frecuentes
* Optimizar sin medir
* Recortar calidad en lo que el jugador más escucha

## Actividades prácticas

* [Trabajos prácticos de GA14](../ejercicios/consignas/optimizacion/README.md) · [Resoluciones](../ejercicios/resultados/optimizacion/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Decisiones de compresión y carga justificadas
* Presupuesto de memoria y voces medido
* Mejoras documentadas antes y después
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Wwise — Conversion Settings y Optimización](https://www.audiokinetic.com/library/)
* [FMOD — Platform Specifics y Performance](https://www.fmod.com/docs)
* [Unity — Audio Clip import settings](https://docs.unity3d.com/Manual/class-AudioClip.html)
* [Unreal — Audio optimization / Sound Concurrency](https://dev.epicgames.com/documentation/en-us/unreal-engine/working-with-audio-in-unreal-engine)

## Autoevaluación
1. ¿Qué códec elegirías para un disparo de arma automática en consola? ¿Y para la música en mobile?
2. ¿Qué es el prefetch y qué problema resuelve?
3. Nombrá 3 estrategias para bajar el uso de CPU de audio.
4. ¿Qué tenés que tener en cuenta en un juego mobile respecto al parlante del teléfono?
5. ¿Por qué un juego web no puede reproducir música apenas se carga?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. Disparo automático en consola: **ADPCM** (o PCM) en memoria, porque se decodifica casi sin CPU y suena muchas veces. Música en mobile: **Vorbis u Opus** en streaming, con un bitrate moderado.
2. Cargar en memoria el comienzo de un archivo en streaming y leer el resto del disco. Resuelve la latencia inicial: el sonido empieza al instante aunque el resto venga del disco.
3. Limitar y virtualizar voces, usar reverbs en buses auxiliares en lugar de efectos por objeto, y elegir códecs livianos para sonidos frecuentes (también: bajar la cantidad de efectos en tiempo real).
4. Que casi no reproduce graves: los sonidos que dependen del grave pierden información, así que hay que asegurar contenido en medios; además, respetar el modo silencio y pausar al pasar a segundo plano.
5. Porque los navegadores bloquean la reproducción de audio hasta que el usuario interactúa con la página (un clic o una tecla).

</details>
