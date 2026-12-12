# GA13 — Mezcla final, QA y accesibilidad

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Producción Musical · **Clases:** 2 · **Correlativas:** GA08, GA09
>
> **Objetivos de aprendizaje**
> * Diseñar la estructura de buses y prioridades de un juego
> * Usar ducking, sidechain y HDR para que lo importante se escuche siempre
> * Medir y ajustar el loudness y el rango dinámico
> * Hacer QA de audio y auditar la accesibilidad
>
> **Conocimientos previos:** GA08, GA09

## La mezcla de un juego

* En cine la mezcla se hace una vez. En un juego, la mezcla es un **conjunto de reglas** que se aplica en tiempo real
* Objetivos:
  * **Claridad**: lo importante para jugar siempre se escucha
  * **Emoción**: dinámica entre momentos tranquilos y momentos intensos
  * **Consistencia**: niveles coherentes en todo el juego y entre escenas
  * **Confort**: que no canse después de horas
* Herramientas: estructura de buses, prioridades, limitación de voces, ducking, snapshots/states, HDR, sidechain, ecualización dinámica

## Estructura de buses

```
Master
├── Music
│   ├── Music_Gameplay
│   └── Music_Cinematic
├── SFX
│   ├── Player       (propio, máxima prioridad de claridad)
│   ├── Enemies
│   ├── Weapons
│   ├── Foley
│   └── Environment
├── Ambience
├── Dialogue
│   ├── Story
│   └── Barks
├── UI
└── Reverbs (aux / sends)
    ├── Rev_Small
    ├── Rev_Medium
    └── Rev_Large
```

* Regla: los **sliders de opciones** (Master, Música, SFX, Diálogo) controlan buses o VCAs, nunca objetos sueltos
* La **reverb** se maneja con envíos (aux sends) desde los buses o desde zonas del mundo

## Prioridades y limitación de voces

* Cada plataforma tiene un límite práctico de **voces** (sonidos simultáneos). Aunque haya muchas, oír 200 sonidos a la vez es ruido
* Herramientas:
  * **Priority**: qué sobrevive cuando hay que cortar
  * **Voice limiting / Concurrency**: máximo N instancias de un sonido o grupo (ej. 4 impactos de bala a la vez)
  * **Virtual voices** (Wwise) / **virtualización** (FMOD): un sonido inaudible no consume CPU pero sigue "existiendo" y vuelve cuando debería oírse
  * **Distancia máxima**: más allá, no se reproduce
* Política según el tipo de sonido: *kill oldest*, *kill quietest*, *kill newest*, *virtualizar*

## Ducking, sidechain y HDR

* **Ducking**: bajar un bus cuando suena otro (música baja con diálogo). Parámetros: cuánto baja (dB), ataque, release
* **Sidechain dinámico**: un compresor en la música que reacciona a la señal de las explosiones
* **HDR Audio** (Wwise): define una "ventana" de rango dinámico que se mueve con el sonido más fuerte en cada momento; lo que queda por debajo de la ventana baja o se virtualiza. Simula cómo el oído se adapta a un disparo fuerte
* **Mezcla por estados** (*snapshots / states / sound mixes*): menú, pausa, cinemática, bajo el agua, baja vida, cámara lenta, foco en diálogo

## Loudness y rango dinámico

* Recomendación más usada como referencia: **Sony ASWG-R001** — alrededor de **−24 LUFS integrados (±2)** para juegos en consola/PC con medición de al menos 30 minutos de gameplay representativo, y alrededor de **−18 LUFS** para dispositivos portátiles/mobile; picos máximos ≈ **−1 dBTP**
* Medir **sesiones de juego reales** (no solo cinemáticas) con un medidor de loudness en el bus Master
* **Opciones de rango dinámico** para el jugador (presets *Home Theater / TV / Auriculares / Modo nocturno*):
  * *Home Theater*: rango amplio
  * *Night mode / TV*: compresión y limitación más fuertes en el Master
* Cinemáticas pre-renderizadas: mezclarlas al mismo loudness que el gameplay para que no haya saltos

## Formatos de salida

* **Estéreo**, **auriculares** (posible procesamiento binaural), **5.1 / 7.1**, **Dolby Atmos / audio espacial de plataforma** (Windows Sonic, Tempest 3D en PS5)
* El middleware se encarga del *downmix* según la configuración del jugador
* Probar siempre en **estéreo de TV** y **parlantes de notebook/celular**: es donde juega la mayoría

## QA de audio

* El **QA de audio** busca: sonidos faltantes, que no paran, que se repiten, desincronizados, con niveles incorrectos, que se cortan, que suenan en el lugar equivocado, problemas de memoria/CPU
* **Reporte de errores (bug report)**, formato sugerido:

```
Título: [AUDIO] Loop de motor sigue sonando al salir del auto
Build: 0.4.2 (PC)
Severidad: Alta
Pasos:
  1. Subir al auto en el nivel Ciudad
  2. Acelerar 5 segundos
  3. Bajar del auto con la tecla F
Resultado esperado: el motor hace fade out en 1 s
Resultado actual: el motor sigue sonando indefinidamente
Frecuencia: 10/10
Adjuntos: video, captura del Profiler (voces activas)
```

* **Severidades**: Bloqueante / Alta / Media / Baja / Cosmética
* Herramientas: profilers del middleware, **Unreal Insights**, **Unity Profiler** (módulo Audio), comandos de consola (`au.Debug.SoundCues`, `stat soundwaves` en Unreal)
* **Checklists por nivel**: cada zona con su lista de sonidos esperados

## Accesibilidad

* El audio puede **excluir** o **incluir** jugadores. Prácticas recomendadas:
  * **Sliders separados** de volumen (Master, Música, SFX, Diálogo, UI)
  * **Subtítulos** y **closed captions** con indicador de dirección
  * **Indicadores visuales** de sonido (ej. "visualizar efectos de sonido" en Fortnite: íconos en pantalla que muestran de dónde vienen pasos y disparos)
  * Opción **mono** (personas con audición en un solo oído)
  * **Sonidos de navegación de menú** y **lector de pantalla / narración de UI** (personas ciegas o con baja visión)
  * **Audio descriptivo** en cinemáticas
  * Evitar transmitir información **solo** por sonido (o solo por imagen)
  * Diseñar sonidos que se diferencien por **ritmo y timbre**, no solo por frecuencia (pérdida auditiva en agudos)
  * Rango dinámico reducido como opción
* Referencias: juegos como *The Last of Us Part II* (más de 60 opciones de accesibilidad, incluyendo audio) son un estándar de la industria

## Ejemplos resueltos

### Ejemplo resuelto: jerarquía en un combate
* Situación: 8 enemigos, explosiones, música en intensidad máxima y una línea de diálogo de la misión
* Prioridad: diálogo de misión > aviso de ataque enemigo > disparos del jugador > impactos > música > ambiente
* Reglas: el diálogo baja la música 6 dB y los impactos 3 dB; límite de 6 impactos simultáneos; los ambientes lejanos se virtualizan

### Ejemplo en un juego
* Muchos juegos de acción ofrecen un control de rango dinámico ("cine en casa", "auriculares", "televisor", "modo nocturno"): es la misma mezcla con otra compresión en el master

### Contraejemplo
* Llegar a −24 LUFS bajando solo el master: si las explosiones siguen tapando el diálogo, el número está bien y la mezcla no

## Errores frecuentes

* Mezclar cada sonido aislado y no el juego completo
* Todo fuerte: sin jerarquía ni rango dinámico
* Información de juego tapada por la música
* Medir el loudness de un solo momento y no de una sesión
* Opciones de audio sin sliders separados

## Actividades prácticas

* [Trabajos prácticos de GA13](../ejercicios/consignas/mezcla/README.md) · [Resoluciones](../ejercicios/resultados/mezcla/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Jerarquía clara (lo importante siempre se escucha)
* Loudness medido y dentro de una referencia justificada
* Reportes de QA reproducibles
* Opciones de accesibilidad auditadas
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* Sony ASWG-R001 (recomendación de loudness para juegos, publicada por el Audio Standards Working Group de Sony Interactive Entertainment) — buscar "ASWG-R001"
* [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/)
* [Can I Play That? — reseñas de accesibilidad](https://caniplaythat.com/)
* [Wwise — HDR Audio](https://www.audiokinetic.com/library/)
* GDC: *The Last of Us Part II* — charlas de accesibilidad

## Autoevaluación
1. ¿Qué diferencia hay entre limitar voces y virtualizarlas?
2. Diseñá la estructura de buses para un juego de carreras.
3. ¿Qué valor de loudness usarías como referencia para un juego de mobile? ¿Y para consola?
4. Escribí un bug report de audio con todos sus campos.
5. Nombrá 5 opciones de accesibilidad relacionadas con el audio.

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. **Limitar** corta o descarta voces cuando se supera el máximo; **virtualizar** deja de procesar el audio de una voz poco importante pero sigue su estado (tiempo, posición), y la vuelve a sonar si recupera prioridad.
2. Por ejemplo: Master → Music, Vehicles (Player_Engine, Player_Tyres, Opponents), Impacts, Ambience, Announcer, UI y un retorno de reverb.
3. Mobile: alrededor de **−18 a −16 LUFS**; consola y PC: alrededor de **−24 LUFS** (± 2), con picos ≤ −1 dBTP. Son referencias, no normas obligatorias.
4. Título, build, plataforma, severidad, pasos para reproducir, resultado esperado, resultado actual, frecuencia y adjuntos (video, captura del profiler).
5. Volúmenes separados por categoría, subtítulos, closed captions, visualización de sonidos, salida mono y control de rango dinámico (también: narración de menús).

</details>
