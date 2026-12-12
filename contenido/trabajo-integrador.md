# GA17 — Proyecto integrador

> **Departamento:** Game Audio · **Responsable:** Comité de profesores (Game Director, Profesor de Sound Design, Profesor de Composición Musical, Profesor de Audio Interactivo, Game Producer, QA / Game User Researcher) · **Clases:** 6 · **Correlativas:** Nivel 3 completo
>
> **Objetivos**
> * Integrar todo lo aprendido en el audio completo de un **videojuego original** hecho en equipo
> * Demostrar criterio: decisiones sonoras justificadas por la experiencia del juego, los pilares y la evidencia de las pruebas
> * Terminar un proyecto con alcance realista
>
> **Modalidad:** en equipo interdisciplinario (Programación, Arte, Game Design, Narrativa, QA y Audio). Puede sumarse a estudiantes de otras carreras de la academia. Si no hay equipo, se puede hacer el audio completo de un juego de código abierto o de una game jam con licencia que lo permita. El estudiante ocupa el rol de **Sound Designer / Audio Lead** y documenta su aporte

## Proyectos de nivel previos

| Nivel | Proyecto | Entregables |
|---|---|---|
| 1 | **Rediseño sonoro** de un video de gameplay (30 a 60 s) | Sesión del DAW o stems, video con el audio nuevo, identidad sonora en una página, una pieza musical corta en loop |
| 2 | **Minijuego 1** con Wwise o FMOD en Unity | Asset list, todos los SFX, ambientes, UI y música adaptativa, al menos un diálogo, proyecto del middleware ordenado, video de 1 a 2 minutos |
| 3 | **Minijuego 2** con el otro middleware o en Unreal | Lo mismo que el nivel 2, más plan de mezcla, medición de loudness, reporte de QA, presupuesto de memoria y un reel inicial |

* Para los minijuegos se pueden usar proyectos de ejemplo de Unity o Unreal, o juegos de game jams con licencia abierta

## El videojuego original

### Entregables de audio

1. **Audio Design Document** (ver [plantilla](../plantillas/audio-design-document.md))
   * Identidad sonora, pilares y referencias
   * Mapa musical (zonas, estados, transiciones)
   * Estructura de mezcla (buses, snapshots o states, prioridades)
   * Lista de eventos y parámetros que tiene que llamar programación
2. **Asset list** en planilla con estado de cada sonido (ver [plantilla](../plantillas/lista-de-assets.csv))
3. **Proyecto de middleware** (Wwise o FMOD) ordenado y con nomenclatura consistente
4. **Implementación** en el motor, versionada en Git (con LFS)
5. **Build jugable** del juego
6. **Video de portfolio** (gameplay con audio final, 2 a 3 minutos) y un **breakdown** donde explicás tus decisiones
7. **Postmortem** (ver [plantilla](../plantillas/postmortem.md))
8. **Defensa oral** de 15 minutos ante el comité

### Etapas (con revisión del comité en cada una)

| Semana | Etapa | Entregable | Revisión |
|---|---|---|---|
| 1 | Concepto | Equipos, concepto del juego, identidad sonora, pilares y referencias | Game Director + Producer |
| 2 | Preproducción | Audio Design Document y asset list priorizada | Audio Interactivo |
| 3 | Prototipo | Prototipo jugable con audio temporal (placeholders) | Comité |
| 4 | Producción | Producción de assets e implementación | Sound Design |
| 5 | Música y mezcla | Música adaptativa y primera mezcla | Composición Musical |
| 6 | QA | Testing, corrección de errores y optimización | QA / User Research |
| 7 | Cierre técnico | Mezcla final, loudness, build y video | Comité |
| 8 | Defensa | Presentación, postmortem y devolución | Comité completo |

### Modo Comité de Profesores

En la defensa, cada profesor presenta: evaluación, problemas detectados, riesgos, alternativas y recomendaciones. El Game Director y el Game Producer sintetizan las conclusiones considerando la visión creativa y la viabilidad. Los profesores pueden discrepar entre sí; las discrepancias se explican, no se fuerzan acuerdos.

### Checklist antes de entregar

* [ ] La identidad sonora y los pilares están escritos y el juego los respeta
* [ ] No hay sonidos que se repitan de forma evidente
* [ ] No hay sonidos que queden sonando cuando no deberían (loops colgados)
* [ ] Las transiciones de música son cuantizadas y sin cortes
* [ ] Los diálogos y la información de gameplay se entienden siempre
* [ ] El menú de opciones tiene sliders de volumen (Master, Música, SFX, Voces) y subtítulos
* [ ] La mezcla está en un rango de loudness razonable (referencia: ≈ −24 LUFS en PC y consola, ≈ −18 LUFS en mobile; ver [GA13](mezcla-final.md))
* [ ] El proyecto compila y el build funciona en otra computadora
* [ ] El repositorio no contiene carpetas generadas (`Library/`, `Intermediate/`, `Saved/`, `GeneratedSoundBanks/` si se regeneran)
* [ ] Están los créditos de librerías y las licencias de los sonidos usados

### Testing de audio

* Jugar el juego **completo** al menos una vez solo escuchando
* Probar casos extremos: muchos enemigos a la vez, pausar en medio de una transición, morir durante un stinger
* Revisar el **profiler** (Wwise, FMOD o Unreal Insights): cantidad de voces, memoria, CPU
* Probar en **auriculares, parlantes de notebook y monitores**
* Registrar los problemas con la [plantilla de reporte de bug de audio](../plantillas/reporte-bug-audio.md)

### Preparación para publicación

* Configurar compresión por plataforma
* Revisar el peso total del audio en el build
* Créditos de librerías y licencias de sonidos usados
* Página del juego (itch.io, Steam) con video y capturas

## Seminarios

1. **Audio inmersivo y VR**: binaural, ambisonics, Steam Audio y Meta XR Audio SDK; diseño para experiencias en primera persona (con invitados de la industria)
2. **Industria y portfolio**: cómo armar un reel de Game Audio, cómo presentarse a estudios, freelance o relación de dependencia, game jams como experiencia (complementa [GA16](direccion-sonora.md))

## Evaluación

* Ver la [rúbrica del proyecto integrador](evaluacion.md#rúbrica-del-proyecto-integrador)
