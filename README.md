# Game Audio & Diseño Sonoro para Videojuegos

Carrera práctica para llevar el oficio del sonido y la música al mundo interactivo: diseño sonoro, implementación en motores (Unity y Unreal), middleware (Wwise y FMOD), música adaptativa, diálogo, mezcla, optimización, audio inmersivo y un proyecto final en equipo.

* **Duración:** 48 clases de 3 hs + 2 seminarios (≈ 6 meses, 2 clases por semana). Ver el [cronograma clase por clase](contenido/cronograma.md)
* **Nivel:** de inicial a intermedio. Quien no tiene base de audio empieza por la [nivelación](contenido/fundamentos.md); quien ya trabaja con sonido o música puede usarla como repaso
* **Requisitos:** ninguno obligatorio. Sirve para quien viene de la música o el audiovisual, para quien programa o diseña juegos y quiere entender el sonido, y para quien empieza de cero
* **Si estudian varias personas juntas:** cada una entrega en su propia carpeta (ver [cómo entregar](ENTREGAS.md)) y se escuchan y critican los trabajos entre sí
* **Herramientas:** Reaper, Unity, Unreal Engine, Audiokinetic Wwise, FMOD Studio, Git (todas con versiones gratuitas o de bajo costo para aprender)
* **Salida laboral:** Game Audio Designer, Sound Designer, Technical Sound Designer / Audio Implementer, Audio Programmer, compositor/a de música adaptativa, especialista en audio inmersivo, Dialogue/VO Designer

## Cómo usar este repositorio

```
contenido/                 teoría de cada módulo (Markdown)
ejercicios/consignas/      ejercicios por módulo (ejN.md)
ejercicios/resultados/     resoluciones de referencia (con código cuando corresponde)
assets/                    imágenes y audios de apoyo
ENTREGAS.md                cómo entregar tus ejercicios
```

* Cada módulo termina con **lecturas** y una **autoevaluación**
* [Cronograma](contenido/cronograma.md) · [Evaluación y rúbricas](contenido/evaluacion.md) · [Glosario](contenido/glosario.md) · [Bibliografía y recursos](contenido/bibliografia.md) · [Cómo entregar](ENTREGAS.md) · [Resoluciones](ejercicios/resultados/README.md)

## Programa


## Nivelación: Fundamentos de audio
* [Acústica básica](contenido/fundamentos.md#acústica-básica)
* [Psicoacústica](contenido/fundamentos.md#psicoacústica)
* [Audio digital](contenido/fundamentos.md#audio-digital)
* [Decibeles en la práctica](contenido/fundamentos.md#decibeles-en-la-práctica)
* [Reaper para game audio](contenido/fundamentos.md#reaper-para-game-audio)
* [Grabación de campo y foley](contenido/fundamentos.md#grabación-de-campo-y-foley)
* [Síntesis para diseño sonoro](contenido/fundamentos.md#síntesis-para-diseño-sonoro)
* [Procesamiento esencial](contenido/fundamentos.md#procesamiento-esencial)
* [Autoevaluación](contenido/fundamentos.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/fundamentos/README.md) · [Resoluciones](ejercicios/resultados/fundamentos/README.md)

## Módulo 1: Game Audio, industria y workflow
* [¿Qué es el Game Audio?](contenido/industria.md#qué-es-el-game-audio)
* [Medios lineales vs. interactivos](contenido/industria.md#medios-lineales-vs-interactivos)
* [Diegético y extradiegético](contenido/industria.md#diegético-y-extradiegético)
* [Roles del equipo de audio](contenido/industria.md#roles-del-equipo-de-audio)
* [Etapas de desarrollo](contenido/industria.md#etapas-de-desarrollo)
* [Del DAW al motor](contenido/industria.md#del-daw-al-motor)
* [Nomenclatura y organización](contenido/industria.md#nomenclatura-y-organización)
* [Identidad sonora y game feel](contenido/industria.md#identidad-sonora-y-game-feel)
* [El Audio Design Document](contenido/industria.md#el-audio-design-document)
* [Herramientas del oficio](contenido/industria.md#herramientas-del-oficio)
* [Estimación de trabajo](contenido/industria.md#estimación-de-trabajo)
* [Autoevaluación](contenido/industria.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/industria/README.md) · [Resoluciones](ejercicios/resultados/industria/README.md)

## Módulo 2: Unity y audio nativo
* [Instalación y proyecto de prueba](contenido/unity-audio.md#instalación-y-proyecto-de-prueba)
* [Audio Listener y Audio Source](contenido/unity-audio.md#audio-listener-y-audio-source)
* [Fuentes 2D y 3D](contenido/unity-audio.md#fuentes-2d-y-3d)
* [Atenuación y curvas](contenido/unity-audio.md#atenuación-y-curvas)
* [Spread, Doppler y filtros](contenido/unity-audio.md#spread-doppler-y-filtros)
* [Importación de clips](contenido/unity-audio.md#importación-de-clips)
* [Sonidos en animaciones](contenido/unity-audio.md#sonidos-en-animaciones)
* [Audio Random Container](contenido/unity-audio.md#audio-random-container)
* [La API de AudioSource](contenido/unity-audio.md#la-api-de-audiosource)
* [Audio en cinemáticas con Timeline](contenido/unity-audio.md#audio-en-cinemáticas-con-timeline)
* [Plugins de espacialización](contenido/unity-audio.md#plugins-de-espacialización)
* [Unity Profiler: audio](contenido/unity-audio.md#unity-profiler-audio)
* [Autoevaluación](contenido/unity-audio.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/unity/README.md) · [Resoluciones](ejercicios/resultados/unity/README.md)

## Módulo 3: Programación y sistemas interactivos
* [Lógica de programación para audio](contenido/programacion-audio.md#lógica-de-programación-para-audio)
* [C# mínimo para sonidistas](contenido/programacion-audio.md#c-mínimo-para-sonidistas)
* [Colisiones y triggers](contenido/programacion-audio.md#colisiones-y-triggers)
* [Variaciones y anti-repetición](contenido/programacion-audio.md#variaciones-y-anti-repetición)
* [Audio Mixer y snapshots](contenido/programacion-audio.md#audio-mixer-y-snapshots)
* [Remezcla vertical en Unity](contenido/programacion-audio.md#remezcla-vertical-en-unity)
* [Visual Scripting](contenido/programacion-audio.md#visual-scripting)
* [Git para audio](contenido/programacion-audio.md#git-para-audio)
* [Fades con corrutinas](contenido/programacion-audio.md#fades-con-corrutinas)
* [Sound Events con ScriptableObjects](contenido/programacion-audio.md#sound-events-con-scriptableobjects)
* [Audio Manager y pooling de fuentes](contenido/programacion-audio.md#audio-manager-y-pooling-de-fuentes)
* [Desacoplar con eventos de C#](contenido/programacion-audio.md#desacoplar-con-eventos-de-c)
* [Depurar audio visualmente](contenido/programacion-audio.md#depurar-audio-visualmente)
* [Autoevaluación](contenido/programacion-audio.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/programacion/README.md) · [Resoluciones](ejercicios/resultados/programacion/README.md)

## Módulo 4: Producción sonora para videojuegos
* [Del brief al asset](contenido/produccion-sonora.md#del-brief-al-asset)
* [Ambientes](contenido/produccion-sonora.md#ambientes)
* [SFX: capas y procesamiento](contenido/produccion-sonora.md#sfx-capas-y-procesamiento)
* [Loops perfectos](contenido/produccion-sonora.md#loops-perfectos)
* [Variaciones](contenido/produccion-sonora.md#variaciones)
* [Voces realistas y fantásticas](contenido/produccion-sonora.md#voces-realistas-y-fantásticas)
* [UI y feedback](contenido/produccion-sonora.md#ui-y-feedback)
* [Exportación por lotes](contenido/produccion-sonora.md#exportación-por-lotes)
* [Armas: cerca, medio y lejos](contenido/produccion-sonora.md#armas-cerca-medio-y-lejos)
* [Vehículos](contenido/produccion-sonora.md#vehículos)
* [Destrucción y físicas](contenido/produccion-sonora.md#destrucción-y-físicas)
* [Magia, sci-fi y lo que no existe](contenido/produccion-sonora.md#magia-sci-fi-y-lo-que-no-existe)
* [Librerías y licencias](contenido/produccion-sonora.md#librerías-y-licencias)
* [Organizar tu librería](contenido/produccion-sonora.md#organizar-tu-librería)
* [Autoevaluación](contenido/produccion-sonora.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/produccion/README.md) · [Resoluciones](ejercicios/resultados/produccion/README.md)

## Módulo 5: Wwise y Unity
* [¿Qué es un middleware?](contenido/wwise-unity.md#qué-es-un-middleware)
* [Integración](contenido/wwise-unity.md#integración)
* [Jerarquías y contenedores](contenido/wwise-unity.md#jerarquías-y-contenedores)
* [Eventos](contenido/wwise-unity.md#eventos)
* [Game Syncs: RTPC, Switches y States](contenido/wwise-unity.md#game-syncs-rtpc-switches-y-states)
* [SoundBanks](contenido/wwise-unity.md#soundbanks)
* [Música interactiva en Wwise](contenido/wwise-unity.md#música-interactiva-en-wwise)
* [Profiler](contenido/wwise-unity.md#profiler)
* [Positioning y atenuación](contenido/wwise-unity.md#positioning-y-atenuación)
* [Buses, auxiliares y reverb](contenido/wwise-unity.md#buses-auxiliares-y-reverb)
* [Wwise Spatial Audio en Unity](contenido/wwise-unity.md#wwise-spatial-audio-en-unity)
* [Callbacks: sincronizar el juego con la música](contenido/wwise-unity.md#callbacks-sincronizar-el-juego-con-la-música)
* [Trabajo en equipo con Wwise](contenido/wwise-unity.md#trabajo-en-equipo-con-wwise)
* [Autoevaluación](contenido/wwise-unity.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/wwise/README.md) · [Resoluciones](ejercicios/resultados/wwise/README.md)

## Módulo 6: Música en escenas no lineales
* [Música lineal vs. adaptativa](contenido/musica-adaptativa.md#música-lineal-vs-adaptativa)
* [Remezcla vertical](contenido/musica-adaptativa.md#remezcla-vertical)
* [Resecuenciación horizontal](contenido/musica-adaptativa.md#resecuenciación-horizontal)
* [Transiciones y stingers](contenido/musica-adaptativa.md#transiciones-y-stingers)
* [Componer para que funcione](contenido/musica-adaptativa.md#componer-para-que-funcione)
* [Mezcla adaptativa](contenido/musica-adaptativa.md#mezcla-adaptativa)
* [Otras técnicas](contenido/musica-adaptativa.md#otras-técnicas)
* [Trabajar con un compositor (o ser el compositor)](contenido/musica-adaptativa.md#trabajar-con-un-compositor-o-ser-el-compositor)
* [Orquestar para el loop](contenido/musica-adaptativa.md#orquestar-para-el-loop)
* [Autoevaluación](contenido/musica-adaptativa.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/musica/README.md) · [Resoluciones](ejercicios/resultados/musica/README.md)

## Módulo 7: FMOD y Unity
* [FMOD Studio vs. Wwise](contenido/fmod-unity.md#fmod-studio-vs-wwise)
* [Integración](contenido/fmod-unity.md#integración)
* [Eventos, pistas e instrumentos](contenido/fmod-unity.md#eventos-pistas-e-instrumentos)
* [Parámetros](contenido/fmod-unity.md#parámetros)
* [Bancos](contenido/fmod-unity.md#bancos)
* [Música en FMOD](contenido/fmod-unity.md#música-en-fmod)
* [Mezcla en el motor](contenido/fmod-unity.md#mezcla-en-el-motor)
* [Macros del evento](contenido/fmod-unity.md#macros-del-evento)
* [Callbacks: marcadores y pulsos](contenido/fmod-unity.md#callbacks-marcadores-y-pulsos)
* [Programmer Instruments y Audio Tables](contenido/fmod-unity.md#programmer-instruments-y-audio-tables)
* [Efectos y plugins](contenido/fmod-unity.md#efectos-y-plugins)
* [Scripting en FMOD Studio](contenido/fmod-unity.md#scripting-en-fmod-studio)
* [Autoevaluación](contenido/fmod-unity.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/fmod/README.md) · [Resoluciones](ejercicios/resultados/fmod/README.md)

## Módulo 8: Diálogo, voces y localización
* [El pipeline de diálogo](contenido/dialogo-vo.md#el-pipeline-de-diálogo)
* [La planilla de diálogo](contenido/dialogo-vo.md#la-planilla-de-diálogo)
* [Grabación y dirección](contenido/dialogo-vo.md#grabación-y-dirección)
* [Edición y procesamiento](contenido/dialogo-vo.md#edición-y-procesamiento)
* [Implementación de diálogo](contenido/dialogo-vo.md#implementación-de-diálogo)
* [Subtítulos](contenido/dialogo-vo.md#subtítulos)
* [Localización](contenido/dialogo-vo.md#localización)
* [Autoevaluación](contenido/dialogo-vo.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/dialogo/README.md) · [Resoluciones](ejercicios/resultados/dialogo/README.md)

## Módulo 9: Unreal Engine con Wwise y FMOD
* [El audio de Unreal](contenido/unreal-middleware.md#el-audio-de-unreal)
* [Blueprints para sonidistas](contenido/unreal-middleware.md#blueprints-para-sonidistas)
* [Atenuación, concurrencia y submixes](contenido/unreal-middleware.md#atenuación-concurrencia-y-submixes)
* [Wwise en Unreal](contenido/unreal-middleware.md#wwise-en-unreal)
* [FMOD en Unreal](contenido/unreal-middleware.md#fmod-en-unreal)
* [Source effects y Submix effects](contenido/unreal-middleware.md#source-effects-y-submix-effects)
* [Audio Modulation](contenido/unreal-middleware.md#audio-modulation)
* [Audio Gameplay Volumes](contenido/unreal-middleware.md#audio-gameplay-volumes)
* [Cinemáticas con Sequencer](contenido/unreal-middleware.md#cinemáticas-con-sequencer)
* [Depuración en Unreal](contenido/unreal-middleware.md#depuración-en-unreal)
* [Autoevaluación](contenido/unreal-middleware.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/unreal/README.md) · [Resoluciones](ejercicios/resultados/unreal/README.md)

## Módulo 10: Audio en Unreal, MetaSounds y C++
* [¿Qué es MetaSounds?](contenido/metasounds-cpp.md#qué-es-metasounds)
* [Grafos, entradas y triggers](contenido/metasounds-cpp.md#grafos-entradas-y-triggers)
* [Audio procedural](contenido/metasounds-cpp.md#audio-procedural)
* [Música con MetaSounds y Quartz](contenido/metasounds-cpp.md#música-con-metasounds-y-quartz)
* [Audio desde C++](contenido/metasounds-cpp.md#audio-desde-c)
* [Espacialización, oclusión y reverb](contenido/metasounds-cpp.md#espacialización-oclusión-y-reverb)
* [Análisis de audio para gameplay](contenido/metasounds-cpp.md#análisis-de-audio-para-gameplay)
* [MetaSound Builder](contenido/metasounds-cpp.md#metasound-builder)
* [Nodos propios en C++](contenido/metasounds-cpp.md#nodos-propios-en-c)
* [Sonido y física (Chaos)](contenido/metasounds-cpp.md#sonido-y-física-chaos)
* [Autoevaluación](contenido/metasounds-cpp.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/metasounds/README.md) · [Resoluciones](ejercicios/resultados/metasounds/README.md)

## Módulo 11: Mezcla final, QA y accesibilidad
* [La mezcla de un juego](contenido/mezcla-final.md#la-mezcla-de-un-juego)
* [Estructura de buses](contenido/mezcla-final.md#estructura-de-buses)
* [Prioridades y limitación de voces](contenido/mezcla-final.md#prioridades-y-limitación-de-voces)
* [Ducking, sidechain y HDR](contenido/mezcla-final.md#ducking-sidechain-y-hdr)
* [Loudness y rango dinámico](contenido/mezcla-final.md#loudness-y-rango-dinámico)
* [Formatos de salida](contenido/mezcla-final.md#formatos-de-salida)
* [QA de audio](contenido/mezcla-final.md#qa-de-audio)
* [Accesibilidad](contenido/mezcla-final.md#accesibilidad)
* [Autoevaluación](contenido/mezcla-final.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/mezcla/README.md) · [Resoluciones](ejercicios/resultados/mezcla/README.md)

## Módulo 12: Optimización y plataformas
* [¿Por qué optimizar el audio?](contenido/optimizacion.md#por-qué-optimizar-el-audio)
* [Compresión por plataforma](contenido/optimizacion.md#compresión-por-plataforma)
* [Memoria y streaming](contenido/optimizacion.md#memoria-y-streaming)
* [CPU](contenido/optimizacion.md#cpu)
* [Particularidades por plataforma](contenido/optimizacion.md#particularidades-por-plataforma)
* [Checklist de optimización](contenido/optimizacion.md#checklist-de-optimización)
* [Autoevaluación](contenido/optimizacion.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/optimizacion/README.md) · [Resoluciones](ejercicios/resultados/optimizacion/README.md)

## Módulo 13: Audio inmersivo, VR y AR
* [¿Por qué es distinto?](contenido/audio-inmersivo.md#por-qué-es-distinto)
* [HRTF y binaural](contenido/audio-inmersivo.md#hrtf-y-binaural)
* [Ambisonics](contenido/audio-inmersivo.md#ambisonics)
* [Herramientas](contenido/audio-inmersivo.md#herramientas)
* [Diseño para VR/AR](contenido/audio-inmersivo.md#diseño-para-vrar)
* [Rendimiento en VR](contenido/audio-inmersivo.md#rendimiento-en-vr)
* [Autoevaluación](contenido/audio-inmersivo.md#autoevaluación)
* [Ejercicios](ejercicios/consignas/inmersivo/README.md) · [Resoluciones](ejercicios/resultados/inmersivo/README.md)

## Módulo 14: Proyecto integrador
* [Parte 1: minijuegos de práctica](contenido/trabajo-integrador.md#parte-1-minijuegos-de-práctica)
* [Parte 2: videojuego original](contenido/trabajo-integrador.md#parte-2-videojuego-original)
* [Postmortem](contenido/trabajo-integrador.md#postmortem)
* [Seminarios](contenido/trabajo-integrador.md#seminarios)
* [Salida laboral y portfolio](contenido/trabajo-integrador.md#salida-laboral-y-portfolio)

## Anexos
* [Cronograma clase por clase](contenido/cronograma.md)
* [Evaluación y rúbricas](contenido/evaluacion.md)
* [Glosario](contenido/glosario.md)
* [Bibliografía y recursos](contenido/bibliografia.md)
