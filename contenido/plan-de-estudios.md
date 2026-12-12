# Plan de estudios — Carrera de Game Audio y Diseño Sonoro

> **Departamento:** Game Audio · **Responsable:** Dirección Académica
>
> **Cuerpo docente:** Profesor de Fundamentos del Sonido · Profesor de Sound Design · Profesor de Composición Musical · Profesor de Producción Musical · Profesor de Audio Interactivo · Profesor de Implementación Técnica de Audio. Intervienen como invitados el Profesor de Programación de Videojuegos, el Profesor especializado en Unreal Engine y el Profesor de Optimización y Rendimiento (Programación y Tecnología), el Profesor de Guion (Narrativa), el Profesor de Producción de Videojuegos (Producción y Gestión) y el Profesor de Desarrollo Profesional (Negocios e Industria)

## Para qué existe esta carrera

* El sonido no es decoración: comunica información de juego, construye el mundo, sostiene la emoción y da peso a cada acción. Esta carrera enseña a **diseñar, producir, implementar y mezclar** el audio de un videojuego
* **Aprender FMOD no equivale a comprender diseño sonoro**: las herramientas (Reaper, Wwise, FMOD, Unity, Unreal) se aprenden siempre a partir de los principios que hay detrás
* La diferencia con el audio lineal (cine, música grabada) atraviesa toda la carrera: en un juego **el sonido responde a lo que hace el jugador**, se repite cientos de veces, suena en un orden que nadie controla y comparte recursos con el resto del juego

## Perfil de ingreso

* **No hay requisitos obligatorios.** La carrera sirve para quien hace música o sonido, para quien viene del cine o el audiovisual, para quien programa o diseña juegos y quiere entender el audio, y para quien empieza de cero
* Lo único necesario es **escuchar con atención**, un par de auriculares cerrados o monitores, y ganas de grabar, probar y medir
* Al empezar se hace la [evaluación diagnóstica](evaluacion-diagnostica.md), que define la **ruta** de cada estudiante
* Si estudian varias personas juntas, cada una lleva su propio [registro de progreso](../plantillas/registro-progreso.md) y sus entregas en `entregas/<nombre>/` (ver [cómo entregar](../ENTREGAS.md)). Escuchar y criticar los trabajos de los demás es parte de la carrera

## Rutas según la experiencia previa

| Si venís de... | Qué te va a servir | Riesgo a cuidar | Qué reforzar |
|---|---|---|---|
| **Sin experiencia en audio** | Oído fresco de jugador | Frustrarse con la parte técnica; quedarse en la teoría | GA01 completa, ejercicios extra de grabación y edición; [diario de escucha](../plantillas/diario-de-escucha.md) diario |
| **Música** (composición, producción, interpretación) | Lenguaje musical, DAW, mezcla (GA03, GA08, GA13) | Pensar en temas lineales; ignorar la implementación y el diseño sonoro | GA04–GA07 y GA09 (implementación y middleware), GA06 (diseño sonoro) |
| **Sonido para cine o audiovisual** | Edición, foley, mezcla, diálogo (GA06, GA10, GA13) | Diseñar para una imagen fija; ignorar la repetición, la variación y la lógica | GA05–GA09 (sistemas, middleware, música adaptativa) |
| **Programación o desarrollo de juegos** | Implementación, scripting (GA05, GA12), optimización (GA14) | Saber disparar sonidos sin saber hacerlos ni mezclarlos | GA01, GA03, GA06 y GA13 con práctica de escucha diaria |
| **Game Design** | Feedback, game feel, ritmo de juego | Tratar el sonido como un efecto al final del desarrollo | GA01, GA06 y GA13 |

### Implementar con o sin programación

Varias materias tienen ejercicios con código (GA05, GA10, GA11, GA12). **No hace falta programar para ser diseñador de sonido**, pero sí entender qué necesita el código:

* **Sin código**:
  * **Unity Visual Scripting** (incluido en Unity) para los ejercicios de GA05 y GA10
  * **Blueprints** de Unreal Engine en GA11 y GA12
  * **Wwise** y **FMOD**: gran parte de la lógica de audio (variaciones, parámetros, estados, música interactiva) se resuelve dentro del middleware sin programar (GA07, GA09)
* **Con código**: C# en Unity y C++ en Unreal. Siguiendo la metodología de la academia, las resoluciones dan **pasos, decisiones a justificar, pseudocódigo y fragmentos**; la implementación completa está plegada al final, para abrir después de intentarlo
* **En dupla**: una persona diseña y produce el audio y otra lo integra, siempre que **cada una** documente sus decisiones
* Para profundizar en programación existe la carrera de **Programación de Videojuegos** de la academia; no es requisito para esta

## Perfil del egresado y competencias profesionales

Al terminar, cada estudiante podrá:

1. **Escuchar y analizar** el sonido de un juego con vocabulario técnico y criterio, separando hechos de preferencias
2. **Grabar, editar y procesar** sonido con calidad profesional
3. **Diseñar sonido** para personajes, armas, criaturas, ambientes e interfaz, con capas, variación e identidad
4. **Componer y producir** música para juegos con fundamentos de lenguaje musical
5. **Diseñar música adaptativa** (vertical, horizontal, transiciones, stingers) y documentarla en un mapa musical
6. **Implementar** audio en Unity y Unreal, con y sin middleware (Wwise y FMOD)
7. **Construir sistemas de audio** con lógica, parámetros y estados, con o sin programación
8. **Producir diálogo**: planillas, grabación, edición, implementación, subtítulos y localización
9. **Mezclar** un juego: buses, prioridades, loudness, accesibilidad
10. **Optimizar** el audio para cada plataforma (memoria, CPU, compresión) y hacer QA
11. **Trabajar en equipo** con diseño, programación, arte y narrativa, y defender sus decisiones con fundamentos
12. **Presentar** su trabajo en un reel con breakdowns y conocer el mercado profesional

## Estructura en niveles

Se avanza de nivel por **competencias demostradas** (proyecto de nivel aprobado), no solo por tiempo cursado.

| Nivel | Materias | Proyecto de nivel |
|---|---|---|
| **1 — Fundamentos** | GA00 a GA03 | **Rediseño sonoro** (sound replacement) de un video de gameplay de 30 a 60 segundos, con identidad sonora documentada y una pieza musical corta |
| **2 — Desarrollo de competencias** | GA04 a GA10 | **Minijuego 1**: audio completo (SFX, ambientes, UI, música adaptativa, al menos un diálogo) implementado en Unity con Wwise o FMOD |
| **3 — Producción y especialización** | GA11 a GA16 | **Minijuego 2**: con el otro middleware o en Unreal, con mezcla final, QA, optimización documentada y un reel inicial |
| **4 — Profesionalización** | GA17 | **Videojuego original en equipo**: identidad sonora completa, Audio Design Document, implementación, mezcla y postmortem |

## Materias, profesores y correlatividades

| Código | Materia | Profesor responsable | Clases | Correlativas |
|---|---|---|---|---|
| GA00 | [Evaluación diagnóstica](evaluacion-diagnostica.md) | Dirección Académica | 1 | — |
| GA01 | [Fundamentos de audio](fundamentos.md) | Profesor de Fundamentos del Sonido | 4 | — |
| GA02 | [Game Audio: industria y workflow](industria.md) | Profesor de Audio Interactivo | 2 | — |
| GA03 | [Lenguaje musical y composición para juegos](lenguaje-musical.md) | Profesor de Composición Musical | 3 | — |
| GA04 | [Unity y audio nativo](unity-audio.md) | Profesor de Implementación Técnica de Audio | 3 | GA01, GA02 |
| GA05 | [Programación y sistemas interactivos](programacion-audio.md) | Profesor de Implementación Técnica de Audio | 4 | GA04 |
| GA06 | [Producción sonora para videojuegos](produccion-sonora.md) | Profesor de Sound Design | 4 | GA01, GA02 |
| GA07 | [Wwise y Unity](wwise-unity.md) | Profesor de Audio Interactivo | 5 | GA04, GA06 |
| GA08 | [Música en escenas no lineales](musica-adaptativa.md) | Profesor de Composición Musical | 4 | GA03, GA07 |
| GA09 | [FMOD y Unity](fmod-unity.md) | Profesor de Audio Interactivo | 4 | GA07 |
| GA10 | [Diálogo, voces y localización](dialogo-vo.md) | Profesor de Sound Design | 2 | GA05, GA06 |
| GA11 | [Unreal Engine con Wwise y FMOD](unreal-middleware.md) | Profesor de Implementación Técnica de Audio | 3 | GA05, GA09 |
| GA12 | [Audio en Unreal: MetaSounds y C++](metasounds-cpp.md) | Profesor de Implementación Técnica de Audio | 3 | GA11 |
| GA13 | [Mezcla final, QA y accesibilidad](mezcla-final.md) | Profesor de Producción Musical | 2 | GA08, GA09 |
| GA14 | [Optimización y plataformas](optimizacion.md) | Profesor de Implementación Técnica de Audio | 1 | GA13 |
| GA15 | [Audio inmersivo, VR y AR](audio-inmersivo.md) | Profesor de Audio Interactivo | 1 | GA07 |
| GA16 | [Dirección sonora y profesión](direccion-sonora.md) | Profesor de Sound Design | 2 | GA13 |
| GA17 | [Proyecto integrador](trabajo-integrador.md) | Comité de profesores | 6 | Nivel 3 completo |
| — | 2 seminarios | Invitados | 2 | — |

**Total:** 54 clases de 3 horas + 2 seminarios → con 2 clases por semana, **≈ 7 meses**. Ver el [cronograma](cronograma.md).

## Mapa de correlatividades

```
Nivel 1   GA01 ──┐
          GA02 ──┴──► GA04 ──► GA05 ──┬──► GA10 (+ GA06)
          GA01 + GA02 ──► GA06 ───────┘
          GA03
Nivel 2   GA04 + GA06 ──► GA07 ──┬──► GA09
                                 ├──► GA08 (+ GA03)
                                 └──► GA15
Nivel 3   GA05 + GA09 ──► GA11 ──► GA12
          GA08 + GA09 ──► GA13 ──┬──► GA14
                                 └──► GA16
Nivel 4   Nivel 3 completo ──► GA17 (proyecto integrador)
```

## Relación con otras carreras de la academia

* **Game Design**: el audio como feedback y game feel (GA06, GA13) dialoga con el game feel y la UX de Game Design
* **Programación de Videojuegos**: GA05 y GA12 son el puente; la ruta con código usa C# en Unity y C++ en Unreal
* **Narrativa y Guion**: GA10 (diálogo y voces) se coordina con la producción narrativa (guiones de grabación, localización)
* **Pixel Art**: el sonido de interfaz y de animaciones (GA06) acompaña al arte; el proyecto integrador puede sumar a estudiantes de esa carrera
* **Producción y Dirección**: GA02 y GA17 introducen estimación, asset lists e hitos

## Modalidad

* Cada clase sigue la estructura institucional: objetivos, conocimientos previos, marco teórico, ejemplos en juegos reales, demostraciones, actividad práctica, errores frecuentes, bibliografía y criterios de evaluación
* **Práctica deliberada**: un ejercicio por clase y un [diario de escucha](../plantillas/diario-de-escucha.md) de 15 a 20 minutos diarios
* **Revisión entre pares**: cada entrega se escucha y se critica con la [plantilla de crítica sonora](../plantillas/critica-sonora.md). Se escucha **en contexto** (con la imagen o el juego) y **fuera de contexto**
* **Evaluación formativa**: devolución con fortalezas, errores, por qué son un problema y cómo corregirlos. Escala de 1 a 10 con [rúbricas](evaluacion.md)
* **Seguimiento**: [registro de progreso](../plantillas/registro-progreso.md) actualizado al final de cada materia
* Los ejemplos de la carrera no se limitan a juegos populares: se estudian también obras independientes y experimentales
