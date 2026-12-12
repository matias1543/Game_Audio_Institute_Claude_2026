# Carrera de Game Audio y Diseño Sonoro

**Departamento de Game Audio** — Instituto de Artes, Tecnología y Producción de Videojuegos.

Formación integral en audio para videojuegos: fundamentos de audio, lenguaje musical, diseño sonoro, implementación en Unity y Unreal, middleware (Wwise y FMOD), programación de sistemas de audio, música adaptativa, diálogo, mezcla, optimización, audio inmersivo y dirección sonora, con un proyecto integrador evaluado por un comité de profesores.

> Aprender FMOD no equivale a comprender diseño sonoro: cada herramienta se aprende a partir de los principios que hay detrás. En un juego, el sonido **responde a lo que hace el jugador**.

* **Duración:** 54 clases de 3 hs + 2 seminarios (≈ 7 meses, 2 clases por semana) · [Cronograma](contenido/cronograma.md)
* **Estructura:** 4 niveles con proyecto de nivel; 18 materias con correlatividades · [Plan de estudios](contenido/plan-de-estudios.md)
* **Perfil de ingreso:** abierto, sin requisitos. Sirve para quien hace música o sonido, quien viene del cine, quien programa o diseña juegos, o quien empieza de cero: la [evaluación diagnóstica](contenido/evaluacion-diagnostica.md) define la [ruta de cada estudiante](contenido/plan-de-estudios.md#rutas-según-la-experiencia-previa)
* **Herramientas:** Reaper, Unity, Unreal Engine, Audiokinetic Wwise, FMOD Studio, Git (todas con versiones gratuitas o de bajo costo para aprender). **No hace falta programar**: los ejercicios con código tienen ruta con Visual Scripting, Blueprints o el middleware
* **Salida laboral:** Sound Designer, Technical Sound Designer / Audio Implementer, Audio Programmer, compositor de música adaptativa, Dialogue / VO Designer, especialista en audio inmersivo, Audio Lead

## Cómo usar este repositorio

```
contenido/                 plan de estudios y teoría de cada materia
ejercicios/consignas/      trabajos prácticos por materia (ejN.md)
ejercicios/resultados/     resoluciones de referencia (modo examen: intentá primero)
plantillas/                plantillas profesionales (Audio Design Document, asset list, mapa musical, plan de mezcla...)
assets/                    material de apoyo
ENTREGAS.md                cómo entregar
```

* Cada materia indica **departamento, profesor responsable, correlativas, objetivos y conocimientos previos**, y termina con errores frecuentes, actividades, criterios de evaluación, bibliografía y autoevaluación
* [Plan de estudios](contenido/plan-de-estudios.md) · [Cronograma](contenido/cronograma.md) · [Evaluación y rúbricas](contenido/evaluacion.md) · [Glosario](contenido/glosario.md) · [Bibliografía](contenido/bibliografia.md) · [Plantillas](plantillas/README.md) · [Resoluciones](ejercicios/resultados/README.md) · [Cómo entregar](ENTREGAS.md)

## Otras carreras de la academia

* [Game Design](https://github.com/matias1543/Game_Design_Institute_Claude_2026) · [Desarrollo y Programación de Videojuegos](https://github.com/matias1543/Game_Programming_Institute_Claude_2026) · [Pixel Art para Videojuegos](https://github.com/matias1543/Pixel_Art_Game_Institute_Claude_2026) · [Narrativa y Guion para Videojuegos](https://github.com/matias1543/Narrative_Design_Institute_Claude_2026)

## Programa


## Nivel 1 — Fundamentos

### [GA00 Evaluación diagnóstica](contenido/evaluacion-diagnostica.md)
* [Cómo se usa](contenido/evaluacion-diagnostica.md#cómo-se-usa)
* [Parte A — Autoevaluación (0 a 4)](contenido/evaluacion-diagnostica.md#parte-a--autoevaluación-0-a-4)
* [Parte B — Preguntas conceptuales (45 min)](contenido/evaluacion-diagnostica.md#parte-b--preguntas-conceptuales-45-min)
* [Parte C — Práctica (domiciliaria, 2 a 3 h)](contenido/evaluacion-diagnostica.md#parte-c--práctica-domiciliaria-2-a-3-h)
* [Parte D — Lectura sonora (15 min)](contenido/evaluacion-diagnostica.md#parte-d--lectura-sonora-15-min)
* [Interpretación](contenido/evaluacion-diagnostica.md#interpretación)
* [Trabajos prácticos](ejercicios/consignas/diagnostico/README.md) · [Resoluciones](ejercicios/resultados/diagnostico/README.md)

### [GA01 Fundamentos de audio](contenido/fundamentos.md)
* [Acústica básica](contenido/fundamentos.md#acústica-básica)
* [Psicoacústica](contenido/fundamentos.md#psicoacústica)
* [Audio digital](contenido/fundamentos.md#audio-digital)
* [Decibeles en la práctica](contenido/fundamentos.md#decibeles-en-la-práctica)
* [Reaper para game audio](contenido/fundamentos.md#reaper-para-game-audio)
* [Grabación de campo y foley](contenido/fundamentos.md#grabación-de-campo-y-foley)
* [Síntesis para diseño sonoro](contenido/fundamentos.md#síntesis-para-diseño-sonoro)
* [Procesamiento esencial](contenido/fundamentos.md#procesamiento-esencial)
* [Trabajos prácticos](ejercicios/consignas/fundamentos/README.md) · [Resoluciones](ejercicios/resultados/fundamentos/README.md)

### [GA02 Game Audio: industria y workflow](contenido/industria.md)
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
* [Trabajos prácticos](ejercicios/consignas/industria/README.md) · [Resoluciones](ejercicios/resultados/industria/README.md)

### [GA03 Lenguaje musical y composición para juegos](contenido/lenguaje-musical.md)
* [Ritmo, tempo y métrica](contenido/lenguaje-musical.md#ritmo-tempo-y-métrica)
* [Altura: escalas, modos y tonalidad](contenido/lenguaje-musical.md#altura-escalas-modos-y-tonalidad)
* [Armonía: acordes, tensión y resolución](contenido/lenguaje-musical.md#armonía-acordes-tensión-y-resolución)
* [Motivo, tema y forma](contenido/lenguaje-musical.md#motivo-tema-y-forma)
* [Timbre, instrumentación y producción](contenido/lenguaje-musical.md#timbre-instrumentación-y-producción)
* [Componer para juegos: primeros principios](contenido/lenguaje-musical.md#componer-para-juegos-primeros-principios)
* [Trabajos prácticos](ejercicios/consignas/lenguaje/README.md) · [Resoluciones](ejercicios/resultados/lenguaje/README.md)

## Nivel 2 — Desarrollo de competencias

### [GA04 Unity y audio nativo](contenido/unity-audio.md)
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
* [Trabajos prácticos](ejercicios/consignas/unity/README.md) · [Resoluciones](ejercicios/resultados/unity/README.md)

### [GA05 Programación y sistemas interactivos](contenido/programacion-audio.md)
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
* [Trabajos prácticos](ejercicios/consignas/programacion/README.md) · [Resoluciones](ejercicios/resultados/programacion/README.md)

### [GA06 Producción sonora para videojuegos](contenido/produccion-sonora.md)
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
* [Trabajos prácticos](ejercicios/consignas/produccion/README.md) · [Resoluciones](ejercicios/resultados/produccion/README.md)

### [GA07 Wwise y Unity](contenido/wwise-unity.md)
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
* [Trabajos prácticos](ejercicios/consignas/wwise/README.md) · [Resoluciones](ejercicios/resultados/wwise/README.md)

### [GA08 Música en escenas no lineales](contenido/musica-adaptativa.md)
* [Música lineal vs. adaptativa](contenido/musica-adaptativa.md#música-lineal-vs-adaptativa)
* [Remezcla vertical](contenido/musica-adaptativa.md#remezcla-vertical)
* [Resecuenciación horizontal](contenido/musica-adaptativa.md#resecuenciación-horizontal)
* [Transiciones y stingers](contenido/musica-adaptativa.md#transiciones-y-stingers)
* [Componer para que funcione](contenido/musica-adaptativa.md#componer-para-que-funcione)
* [Mezcla adaptativa](contenido/musica-adaptativa.md#mezcla-adaptativa)
* [Otras técnicas](contenido/musica-adaptativa.md#otras-técnicas)
* [Trabajar con un compositor (o ser el compositor)](contenido/musica-adaptativa.md#trabajar-con-un-compositor-o-ser-el-compositor)
* [Orquestar para el loop](contenido/musica-adaptativa.md#orquestar-para-el-loop)
* [Trabajos prácticos](ejercicios/consignas/musica/README.md) · [Resoluciones](ejercicios/resultados/musica/README.md)

### [GA09 FMOD y Unity](contenido/fmod-unity.md)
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
* [Trabajos prácticos](ejercicios/consignas/fmod/README.md) · [Resoluciones](ejercicios/resultados/fmod/README.md)

### [GA10 Diálogo, voces y localización](contenido/dialogo-vo.md)
* [El pipeline de diálogo](contenido/dialogo-vo.md#el-pipeline-de-diálogo)
* [La planilla de diálogo](contenido/dialogo-vo.md#la-planilla-de-diálogo)
* [Grabación y dirección](contenido/dialogo-vo.md#grabación-y-dirección)
* [Edición y procesamiento](contenido/dialogo-vo.md#edición-y-procesamiento)
* [Implementación de diálogo](contenido/dialogo-vo.md#implementación-de-diálogo)
* [Subtítulos](contenido/dialogo-vo.md#subtítulos)
* [Localización](contenido/dialogo-vo.md#localización)
* [Trabajos prácticos](ejercicios/consignas/dialogo/README.md) · [Resoluciones](ejercicios/resultados/dialogo/README.md)

## Nivel 3 — Producción y especialización

### [GA11 Unreal Engine con Wwise y FMOD](contenido/unreal-middleware.md)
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
* [Trabajos prácticos](ejercicios/consignas/unreal/README.md) · [Resoluciones](ejercicios/resultados/unreal/README.md)

### [GA12 Audio en Unreal: MetaSounds y C++](contenido/metasounds-cpp.md)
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
* [Trabajos prácticos](ejercicios/consignas/metasounds/README.md) · [Resoluciones](ejercicios/resultados/metasounds/README.md)

### [GA13 Mezcla final, QA y accesibilidad](contenido/mezcla-final.md)
* [La mezcla de un juego](contenido/mezcla-final.md#la-mezcla-de-un-juego)
* [Estructura de buses](contenido/mezcla-final.md#estructura-de-buses)
* [Prioridades y limitación de voces](contenido/mezcla-final.md#prioridades-y-limitación-de-voces)
* [Ducking, sidechain y HDR](contenido/mezcla-final.md#ducking-sidechain-y-hdr)
* [Loudness y rango dinámico](contenido/mezcla-final.md#loudness-y-rango-dinámico)
* [Formatos de salida](contenido/mezcla-final.md#formatos-de-salida)
* [QA de audio](contenido/mezcla-final.md#qa-de-audio)
* [Accesibilidad](contenido/mezcla-final.md#accesibilidad)
* [Trabajos prácticos](ejercicios/consignas/mezcla/README.md) · [Resoluciones](ejercicios/resultados/mezcla/README.md)

### [GA14 Optimización y plataformas](contenido/optimizacion.md)
* [¿Por qué optimizar el audio?](contenido/optimizacion.md#por-qué-optimizar-el-audio)
* [Compresión por plataforma](contenido/optimizacion.md#compresión-por-plataforma)
* [Memoria y streaming](contenido/optimizacion.md#memoria-y-streaming)
* [CPU](contenido/optimizacion.md#cpu)
* [Particularidades por plataforma](contenido/optimizacion.md#particularidades-por-plataforma)
* [Checklist de optimización](contenido/optimizacion.md#checklist-de-optimización)
* [Trabajos prácticos](ejercicios/consignas/optimizacion/README.md) · [Resoluciones](ejercicios/resultados/optimizacion/README.md)

### [GA15 Audio inmersivo, VR y AR](contenido/audio-inmersivo.md)
* [¿Por qué es distinto?](contenido/audio-inmersivo.md#por-qué-es-distinto)
* [HRTF y binaural](contenido/audio-inmersivo.md#hrtf-y-binaural)
* [Ambisonics](contenido/audio-inmersivo.md#ambisonics)
* [Herramientas](contenido/audio-inmersivo.md#herramientas)
* [Diseño para VR/AR](contenido/audio-inmersivo.md#diseño-para-vrar)
* [Rendimiento en VR](contenido/audio-inmersivo.md#rendimiento-en-vr)
* [Trabajos prácticos](ejercicios/consignas/inmersivo/README.md) · [Resoluciones](ejercicios/resultados/inmersivo/README.md)

### [GA16 Dirección sonora y profesión](contenido/direccion-sonora.md)
* [Visión sonora](contenido/direccion-sonora.md#visión-sonora)
* [El audio entre disciplinas](contenido/direccion-sonora.md#el-audio-entre-disciplinas)
* [Roles y formas de trabajo](contenido/direccion-sonora.md#roles-y-formas-de-trabajo)
* [Portfolio y reel](contenido/direccion-sonora.md#portfolio-y-reel)
* [Pruebas y entrevistas](contenido/direccion-sonora.md#pruebas-y-entrevistas)
* [Trabajos prácticos](ejercicios/consignas/direccion/README.md) · [Resoluciones](ejercicios/resultados/direccion/README.md)

## Nivel 4 — Profesionalización

### [GA17 Proyecto integrador](contenido/trabajo-integrador.md)
* [Proyectos de nivel previos](contenido/trabajo-integrador.md#proyectos-de-nivel-previos)
* [El videojuego original](contenido/trabajo-integrador.md#el-videojuego-original)
* [Seminarios](contenido/trabajo-integrador.md#seminarios)

## Anexos
* [Plan de estudios y correlatividades](contenido/plan-de-estudios.md)
* [Cronograma clase por clase](contenido/cronograma.md)
* [Evaluación y rúbricas](contenido/evaluacion.md)
* [Glosario](contenido/glosario.md)
* [Bibliografía y recursos](contenido/bibliografia.md)
* [Plantillas](plantillas/README.md)
