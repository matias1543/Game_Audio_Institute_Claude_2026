# GA02 — Game Audio: industria y workflow

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Audio Interactivo · **Clases:** 2 · **Correlativas:** —
>
> **Objetivos de aprendizaje**
> * Diferenciar el audio lineal del interactivo y sus consecuencias de diseño
> * Conocer los roles de un equipo de audio y las etapas de desarrollo
> * Organizar el trabajo: nomenclatura, asset list, Audio Design Document y estimación
> * Relacionar la identidad sonora con el game feel y la experiencia buscada
>
> **Conocimientos previos:** ninguno

## ¿Qué es el Game Audio?

* **Game Audio** es todo el sonido de un videojuego: efectos (SFX), ambientes, música, voces y sonidos de interfaz (UI)
* A diferencia del cine, el sonido **no se fija a una línea de tiempo**: se dispara, cambia y se mezcla según lo que hace el jugador
* Un buen trabajo de Game Audio tiene tres patas:
  * **Creación**: diseñar y producir los sonidos (lo que ya sabés hacer en un DAW)
  * **Implementación**: decidir *cuándo*, *dónde* y *cómo* suena cada cosa dentro del juego
  * **Mezcla**: que todo conviva y comunique, en tiempo real y en cualquier situación
* El sonido en un juego no es decoración: **informa** (te están disparando desde la izquierda), **da feedback** (el golpe conectó) y **construye emoción** (la música sube en el combate)

**IMPORTANTE**
* Un sonido espectacular que se dispara mal suena peor que un sonido correcto bien implementado. En esta carrera vamos a pasar tanto tiempo en el motor como en el DAW.

## Medios lineales vs. interactivos

| | Medio lineal (cine, TV, publicidad) | Medio interactivo (videojuegos, VR, instalaciones) |
|---|---|---|
| Duración | Fija | Indefinida: el jugador puede quedarse 10 segundos o 2 horas en un lugar |
| Orden de los eventos | Siempre el mismo | Depende de las decisiones del jugador |
| Punto de escucha | Lo decide el editor | Lo maneja el jugador con la cámara |
| Mezcla | Se renderiza una vez | Se calcula en tiempo real, en cada frame |
| Entrega | Un archivo final (stems, mezcla) | Cientos o miles de assets + la lógica que los une |
| Repetición | Cada sonido suena una vez | Un paso puede sonar 10.000 veces: hacen falta variaciones |

* Pensar en interactivo significa pensar en **sistemas**: no "el sonido de la puerta", sino "cómo suenan *todas* las puertas, abiertas por cualquiera, a cualquier velocidad, en cualquier superficie"

## Diegético y extradiegético

* **Diegético**: el sonido existe dentro del mundo del juego y los personajes lo podrían escuchar (pasos, una radio en la escena, disparos)
* **Extradiegético** (o no diegético): solo lo escucha el jugador (la música de fondo, los sonidos del menú, la voz del narrador)
* **Zonas grises**, muy comunes en videojuegos:
  * **Transdiegético**: un sonido que cruza la frontera. Ejemplo: una radio en el juego que de golpe pasa a ser la banda sonora y suena "limpia" y a pantalla completa
  * **Sonidos de interfaz espacializados**: un marcador de objetivo que suena en 3D, aunque no exista en el mundo
  * **Feedback de juego**: el "ding" al subir de nivel no es diegético, pero está pegado a un evento del mundo

**Ejemplo:** en un juego de terror, el latido del corazón del personaje es diegético (está en su cuerpo) pero se mezcla como si estuviera "dentro de la cabeza" del jugador, sin espacializar.

## Roles del equipo de audio

* **Audio Director**: define la identidad sonora, aprueba el trabajo y coordina con dirección de arte y diseño
* **Sound Designer / Game Audio Designer**: crea los assets de SFX, ambientes y foley
* **Technical Sound Designer / Audio Implementer**: lleva los sonidos al motor y arma la lógica (middleware, scripts, Blueprints)
* **Audio Programmer**: programa sistemas a medida (oclusión, herramientas, integración, optimización)
* **Compositor/a**: escribe la música, *pensada* para que se pueda fragmentar y adaptar
* **Dialogue / VO Designer**: casting, grabación, edición e implementación de voces y localización
* **Mixer / QA de audio**: escucha el juego completo buscando errores, niveles y repeticiones

* En estudios chicos o indies **una sola persona** hace casi todo esto. Por eso la carrera cubre los roles de creación y técnicos.

## Etapas de desarrollo

1. **Concepto / preproducción**: se define la identidad sonora, referencias, mood boards sonoros, prototipos de sonido sobre gameplay capturado
2. **Prototipo / vertical slice**: un nivel o pedazo del juego con calidad final. El audio demuestra la propuesta
3. **Producción**: se crean e implementan la mayoría de los assets. Aparecen las **asset lists** (listas de sonidos necesarios)
4. **Alpha**: el juego está completo en contenido, con errores. Se ajusta la implementación
5. **Beta**: contenido cerrado, se pule y se mezcla
6. **Gold / lanzamiento**: versión final. Mezcla final y loudness verificado
7. **Live / post-lanzamiento**: parches, DLC, actualizaciones de temporada

**IMPORTANTE**
* El audio suele llegar tarde a la producción. Pedí capturas de gameplay, builds y acceso al motor lo antes posible.

## Del DAW al motor

El flujo de trabajo típico de un asset:

```
Brief / asset list
   ↓
Grabación / librerías / síntesis
   ↓
Edición y diseño en el DAW (Reaper)
   ↓
Exportación por lotes con nomenclatura (WAV 48 kHz / 24 bit)
   ↓
Middleware (Wwise / FMOD) o importación directa al motor
   ↓
Lógica: eventos, parámetros, variaciones
   ↓
Prueba en el juego (build o editor) → feedback → vuelta al DAW
```

* **Formato de trabajo recomendado:** WAV, 48 kHz, 24 bit. El motor o el middleware se encargan de comprimir (Vorbis, ADPCM, Opus) según la plataforma
* **Mono vs. estéreo:** todo lo que se va a espacializar en 3D se exporta en **mono**. Ambientes de fondo, música y UI pueden ser estéreo
* **Sin silencios innecesarios** al principio del archivo: generan latencia percibida
* **Normalización consistente** dentro de cada familia de sonidos

## Nomenclatura y organización

* En un juego hay miles de archivos. Un nombre bien puesto ahorra horas
* Formato sugerido: `categoría_subcategoría_descripción_variación`

**Ejemplo:**
```
sfx_player_footstep_grass_01.wav
sfx_player_footstep_grass_02.wav
sfx_weapon_pistol_shot_01.wav
amb_forest_day_loop.wav
mus_combat_layer_drums.wav
ui_menu_confirm_01.wav
vo_npc_merchant_greeting_01.wav
```

* Reglas:
  * Siempre en minúsculas y sin espacios, acentos ni ñ
  * Números de variación con dos dígitos (`_01`, `_02`…)
  * La misma convención en el DAW, el middleware y el motor
* Una **asset list** (planilla) relaciona cada sonido con: nombre, descripción, evento del juego, estado (pendiente / en curso / implementado / aprobado) y responsable

## Identidad sonora y game feel

* La **identidad sonora** es el conjunto de decisiones que hacen que un juego suene a sí mismo y no a otro
* Se define en preproducción con:
  * **Palabras clave** (3 a 5): ej. *orgánico, oxidado, melancólico*
  * **Referencias** de otros juegos, películas y música (qué sí y qué no)
  * **Paleta de fuentes**: qué tipo de materiales sonoros se usan (grabaciones reales, sintes analógicos, instrumentos étnicos, chiptune)
  * **Reglas**: ej. "la magia nunca usa sintes, solo voces y cuerdas procesadas"
* **Game feel / juice**: el audio es una gran parte de la sensación de "respuesta" de un juego
  * Latencia mínima entre input y sonido
  * Sonidos con ataque claro para acciones del jugador
  * Recompensa sonora proporcional a la importancia (una moneda vs. un jefe derrotado)
  * Coherencia: el mismo tipo de acción suena con la misma familia sonora
* **Lenguaje de feedback**: el jugador aprende qué significa cada sonido. Si un sonido de "peligro" se usa también para algo neutro, se rompe el lenguaje

## El Audio Design Document

* Documento vivo que describe **cómo va a sonar el juego y cómo funciona el sistema de audio**. Plantilla sugerida:

```
1. Visión
   - Identidad sonora, palabras clave, referencias
2. Alcance
   - Plataformas, formatos de salida, idiomas, presupuesto de memoria/CPU
3. Herramientas y pipeline
   - DAW, middleware, motor, control de versiones, nomenclatura
4. Categorías de sonido
   - Jugador, enemigos, armas, entorno, UI, música, diálogo
   - Por cada una: descripción, reglas, cantidad estimada de assets
5. Música
   - Estilo, instrumentación, mapa musical, técnica adaptativa
6. Diálogo
   - Cantidad de líneas, personajes, procesamiento, localización
7. Mezcla
   - Estructura de buses, estados, prioridades, loudness objetivo
8. Accesibilidad
9. Eventos y parámetros que expone programación
10. Cronograma e hitos
```

## Herramientas del oficio

| Área | Herramientas habituales |
|---|---|
| DAW | Reaper, Nuendo, Pro Tools, Ableton Live, Cubase, Logic Pro |
| Edición / restauración | iZotope RX, SpectraLayers |
| Middleware | Wwise, FMOD Studio (también CRIWARE ADX, Elias en algunos estudios) |
| Motores | Unity, Unreal Engine, Godot, motores propios |
| Gestión de librerías | Soundly, Soundminer, BaseHead, Media Explorer de Reaper |
| Plugins de diseño | Krotos (Reformer, Dehumaniser), Kilohearts, Soundtoys, FabFilter, GRM Tools |
| Control de versiones | Git + LFS, Perforce (muy usado en estudios grandes), Plastic SCM / Unity Version Control |
| Gestión de tareas | Jira, Trello, HacknPlan, Notion, Google Sheets |

* No hace falta tenerlas todas: Reaper + Wwise/FMOD + Unity/Unreal + Git cubren lo necesario para empezar (todos tienen versiones gratuitas o de bajo costo para aprender)

## Estimación de trabajo

* Saber **cuánto tiempo lleva** un asset es clave para presupuestar y planificar
* Referencias orientativas (varían mucho según calidad y experiencia):

| Tipo de asset | Tiempo aproximado |
|---|---|
| SFX simple de UI (familia de 10) | 2–4 hs |
| SFX complejo con capas (arma con 8 variaciones) | 4–8 hs |
| Ambiente completo de una zona (bed + one-shots + emisores) | 1–2 días |
| Minuto de música lineal terminada | 1–3 días |
| Minuto de música adaptativa con capas y transiciones | 2–5 días |
| Implementación de un sistema (pasos por superficie) | 0,5–2 días |

* Sumar siempre tiempo de **implementación, revisiones y testing** (al menos un 30–50 % extra)
* Un **asset list** bien hecho es la base de cualquier presupuesto

## Ejemplos resueltos

### Ejemplo resuelto: nomenclatura
* `sfx_sword_hit_metal_03`: categoría (sfx) · objeto (sword) · acción (hit) · material (metal) · variación (03)
* `amb_cave_drip_02` · `mus_forest_combat_loop` · `ui_menu_confirm_01` · `vo_guard_alert_04`

### Ejemplo en la industria
* En un equipo grande, la persona que diseña el sonido entrega los archivos y otra (Technical Sound Designer) los implementa en el middleware, arma la lógica y verifica en el juego; en un equipo chico, una sola persona hace todo

### Contraejemplo
* `Golpe espada FINAL v2 (bueno).wav`: con espacios, sin categoría y sin número de variación; nadie sabe cuál es el último

## Errores frecuentes

* Pensar el audio de un juego como la banda sonora de una película
* Nombres de archivo inconsistentes que hacen imposible encontrar o reemplazar sonidos
* Asset lists sin prioridad ni estado
* Estimaciones sin contar variaciones, iteraciones e implementación
* Dejar el audio para el final del desarrollo

## Actividades prácticas

* [Trabajos prácticos de GA02](../ejercicios/consignas/industria/README.md) · [Resoluciones](../ejercicios/resultados/industria/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Análisis que separa información de juego, mundo y emoción
* Asset list completa, priorizada y con nomenclatura consistente
* Comprensión de roles, etapas y entregables
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [GDC Vault — charlas de audio (filtrar por "Audio")](https://gdcvault.com/)
* [Game Audio Learning Portal (Wwise Learning)](https://www.audiokinetic.com/learn/certifications/)
* Libro: *The Game Audio Tutorial* — Richard Stevens & Dave Raybould
* Libro: *A Composer's Guide to Game Music* — Winifred Phillips

## Autoevaluación
1. ¿Qué diferencia a un medio interactivo de uno lineal en cuanto a la mezcla?
2. Dá un ejemplo de sonido transdiegético.
3. ¿Qué hace un Technical Sound Designer que no hace un Sound Designer?
4. ¿Por qué los sonidos 3D se exportan en mono?
5. Escribí el nombre de archivo para la tercera variación de un golpe de espada contra metal.
6. ¿Qué secciones tiene un Audio Design Document?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. En un medio lineal la mezcla se hace una vez y es igual para todos; en uno interactivo se arma en tiempo real según lo que hace el jugador, así que hay que prever combinaciones, prioridades y reglas.
2. Una canción que suena en una radio dentro del juego y que, al alejarse, continúa como música de fondo (o al revés).
3. Implementa: arma la lógica en el middleware o el motor (eventos, parámetros, estados), conecta el audio con el juego, optimiza y depura; el Sound Designer se concentra en crear los sonidos.
4. Porque el motor los ubica en el espacio: si vinieran en estéreo, la imagen de la grabación se mezclaría con la posición en el juego (y algunos motores no los espacializan bien).
5. `sfx_sword_hit_metal_03`.
6. Visión e identidad sonora, referencias, pilares, lista de assets, implementación técnica (middleware, buses, voces), música, diálogo, mezcla, presupuesto y cronograma.

</details>
