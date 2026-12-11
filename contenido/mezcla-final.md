# Mezcla final, QA y accesibilidad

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

## Videos y lecturas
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
