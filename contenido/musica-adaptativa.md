# GA08 — Música en escenas no lineales

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Composición Musical (con el Profesor de Producción Musical) · **Clases:** 4 · **Correlativas:** GA03, GA07
>
> **Objetivos de aprendizaje**
> * Diferenciar música lineal y adaptativa
> * Componer en capas (remezcla vertical) y en segmentos (resecuenciación horizontal)
> * Diseñar transiciones y stingers musicales
> * Documentar el comportamiento de la música en un mapa musical
>
> **Conocimientos previos:** GA03 (lenguaje musical), GA07 (Wwise)
>
> **Nota del departamento:** quien no compone puede trabajar con material musical libre o en dupla con alguien que componga: lo que se evalúa es el **diseño adaptativo**. Quien compone tiene que demostrar que la pieza funciona en capas y segmentos, no solo como tema

## Música lineal vs. adaptativa

* **Música lineal**: tiene principio y fin fijos. En juegos se usa en cinemáticas, créditos y menús
* **Música adaptativa (o dinámica)**: cambia en respuesta a lo que pasa en el juego
* **Música interactiva**: el jugador la modifica directamente (juegos de ritmo, instrumentos en el mundo)
* Objetivo de la música adaptativa: acompañar la **intensidad** y la **narrativa** sin que se noten los cortes
* Las dos grandes técnicas son la **remezcla vertical** y la **resecuenciación horizontal**. Casi siempre se combinan

## Remezcla vertical

* También llamada *layering* o *vertical layering*
* La pieza se compone en **capas** que suenan juntas y en sincronía. Se suben o bajan según un parámetro

**Ejemplo: exploración → peligro → combate**

| Capa | Intensidad 0 | 1 | 2 | 3 |
|---|---|---|---|---|
| Pads / armonía | ✔ | ✔ | ✔ | ✔ |
| Bajo | | ✔ | ✔ | ✔ |
| Percusión ligera | | | ✔ | ✔ |
| Percusión pesada + melodía | | | | ✔ |

* **Ventajas**: transiciones suaves e instantáneas, mismo tempo y armonía
* **Limitaciones**: la pieza no puede cambiar de carácter radicalmente (misma tonalidad, mismo tempo)
* Implementación:
  * Wwise: varias pistas en un *Music Segment* + volumen por RTPC o States
  * FMOD: varias pistas en un evento + automatización de volumen por parámetro

## Resecuenciación horizontal

* La música se divide en **segmentos** que se encadenan según el juego
* Cambia la sección, no las capas: intro → loop A → transición → loop B → final
* Permite cambios grandes (otra tonalidad, otro tempo, otro estilo)
* Claves:
  * Cada segmento tiene **puntos de entrada y salida** claros
  * Las transiciones se **cuantizan**: se espera al próximo compás, pulso o marcador
  * Variantes del mismo loop para que no se repita igual (playlist aleatoria)

## Transiciones y stingers

* **Tipos de transición**:
  * **Corte cuantizado**: espera al próximo compás y cambia
  * **Crossfade**: un segmento baja mientras sube el otro
  * **Segmento de transición**: un puente compuesto especialmente (ej. un redoble que lleva al combate)
  * **Final dedicado**: un cierre que resuelve la pieza (victoria, derrota)
* **Stinger**: frase corta que se superpone a la música para marcar un evento (encontrar un tesoro, un enemigo aparece), sincronizada al pulso
* **Cuantización**: alinear el evento musical a la grilla rítmica (*Immediate, Next Beat, Next Bar, Next Cue, Exit Cue*)

**IMPORTANTE**
* Las colas de reverb y los *release* de los instrumentos tienen que sobrevivir al corte. Exportá cada segmento con su **cola** (*pre-entry* y *post-exit*) y dejá que el middleware las solape.

## Componer para que funcione

* Elegí **tempo y compás fijos** por zona, y mantenelos en todas las capas
* Armonía **modal o con pocos cambios** en lo que va a hacer loop por mucho tiempo
* Cada capa tiene que sonar bien **sola y combinada** con las demás
* Evitá melodías muy memorables en loops largos: cansan rápido. Dejalas para momentos clave
* Exportá desde el DAW:
  * Stems por capa, todos con la misma duración exacta y empezando en el mismo punto
  * Loops con la cola por separado o incluida según el middleware
  * Nomenclatura: `mus_bosque_explora_pads.wav`, `mus_bosque_explora_bajo.wav`
* Documentá el **mapa musical**: qué suena en cada zona y estado del juego, y cómo se conecta

**Ejemplo de mapa musical:**
```
Menú principal  → mus_menu (lineal, loop)
Bosque          → mus_bosque [capas 0-3 por "Peligro"]
   └─ enemigo detectado → stinger_alerta + Peligro = 2
   └─ combate           → transición en próximo compás a mus_combate
Combate         → mus_combate [playlist random A/B/C]
   └─ victoria          → mus_victoria (final) → vuelve a mus_bosque intensidad 0
```

## Mezcla adaptativa

* La mezcla también cambia en tiempo real:
  * **Ducking**: la música baja cuando hay diálogo
  * **Side-chain**: la música baja levemente con explosiones grandes
  * **Snapshots / States**: mezclas distintas para menú pausa, bajo el agua, cámara lenta, baja vida
  * **HDR audio** (Wwise) o **prioridades/limitación de voces**: los sonidos más importantes se escuchan y los demás ceden
* Regla de oro: la información de gameplay (peligro, daño, objetivo) nunca debe quedar tapada por la música

## Otras técnicas

* **Música generativa / procedural**: el sistema crea la música en tiempo real con reglas (escalas, patrones, probabilidades). Ejemplo: secuenciadores en MetaSounds, sistemas MIDI con instrumentos sampleados en el motor
* **MIDI en tiempo real**: el juego reproduce MIDI con un sampler interno (Wwise soporta MIDI con *Sampler* o *Synth One*; Unreal con Harmonix). Permite cambiar instrumentos, tempo o armonía al vuelo
* **Música diegética**: radios, músicos en el mundo, fiestas. Se espacializa y puede convertirse en extradiegética (transdiegética)
* **Leitmotiv y sistemas temáticos**: motivos asociados a personajes, lugares o ideas que reaparecen transformados
* **SFX musicales**: sonidos del juego afinados a la tonalidad y cuantizados al tempo (muy común en juegos como *Rez*, *Tetris Effect*, *Hi-Fi Rush*)
* **Silencio**: una herramienta. No toda la experiencia necesita música; el silencio hace que la música vuelva con fuerza

## Trabajar con un compositor (o ser el compositor)

* **Entregables** habituales:
  * Stems por capa, alineados y con la misma duración
  * Loops editados (o con indicación de entrada/salida y cola)
  * Metadata: **BPM, compás, tonalidad, compases de entrada y salida, puntos de cue**
  * Versiones: con/sin melodía, intensidad baja/media/alta, final corto y largo
  * Sesión del DAW o MIDI (si el contrato lo establece)
* **Comunicación**: mapa musical, capturas de gameplay, referencias, momentos clave del juego
* **Aspectos legales** (consultar siempre un profesional):
  * *Buyout* (cesión total de derechos) vs. licencia de uso
  * Derechos sobre el **soundtrack** comercial (Spotify, vinilos)
  * Registro en sociedades de gestión de autores, según el país

## Orquestar para el loop

* Evitar **ataques y colas largas** que crucen el punto de loop sin control
* Las **reverbs** pueden renderizarse por separado (*wet stem*) para controlarlas en el motor
* Pensar en **densidad**: con capas sumadas, la mezcla final puede saturar en graves; reservar el registro grave para una capa
* Instrumentos virtuales con humanización y variaciones de *round robin* para que los loops no suenen mecánicos

## Ejemplos resueltos

### Ejemplo resuelto: tabla de capas por intensidad
| Intensidad | Pads | Bajo | Percusión | Melodía |
|---|---|---|---|---|
| 0 (calma) | ✓ | | | |
| 1 (explorando) | ✓ | ✓ | | ✓ |
| 2 (peligro cerca) | ✓ | ✓ | ✓ | |
| 3 (combate) | ✓ | ✓ | ✓ | ✓ (variación) |
La melodía sale en intensidad 2: deja lugar a los avisos sonoros del peligro.

### Ejemplo en un juego
* En los juegos de plataformas, la música de un nivel bajo el agua suele ser la misma pieza con otra instrumentación y filtrada: al entrar y salir del agua se pasa de una versión a otra sin perder el compás

### Contraejemplo
* Un stinger en otra tonalidad que suena encima de la música en cualquier momento: en la mitad de los compases choca

## Errores frecuentes

* Componer un tema lineal y cortarlo después
* Capas que no funcionan solas (una capa que solo tiene sentido con todas las demás)
* Transiciones sin cuantizar que cortan a mitad de compás
* Stingers en otra tonalidad o tempo
* Música que reacciona a cada cambio mínimo y nunca respira

## Actividades prácticas

* [Trabajos prácticos de GA08](../ejercicios/consignas/musica/README.md) · [Resoluciones](../ejercicios/resultados/musica/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Composición que funciona en capas y segmentos
* Transiciones musicales y cuantizadas
* Adaptación a estados y parámetros del juego
* Mapa musical completo
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* Libro: *A Composer's Guide to Game Music* — Winifred Phillips
* Libro: *Writing Interactive Music for Video Games* — Michael Sweet
* [Wwise — Interactive Music (documentación)](https://www.audiokinetic.com/library/)
* [FMOD — Documentación de FMOD Studio](https://www.fmod.com/docs)

## Autoevaluación
1. Explicá la diferencia entre remezcla vertical y resecuenciación horizontal.
2. ¿Qué es un stinger y por qué se cuantiza?
3. ¿Qué restricciones de composición impone la remezcla vertical?
4. ¿Qué metadata tiene que acompañar a los stems de música?
5. ¿Qué es la música transdiegética? Dá un ejemplo.

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. **Vertical**: varias capas que suenan a la vez y se suben o bajan según el juego. **Horizontal**: se cambia de sección o de pieza en momentos definidos (por compás, por marcadores).
2. Una frase musical corta que se superpone a la música por un evento (descubrimiento, peligro). Se cuantiza para que entre en el pulso o el compás y suene como parte de la música.
3. Todas las capas comparten tempo, compás, tonalidad y duración, y tienen que funcionar solas y en cualquier combinación sin chocar armónicamente ni saturar el registro.
4. Tempo, compás, tonalidad, duración exacta, punto de entrada (pre-entry) y de salida (exit cue), si incluye cola, y qué capa o sección es.
5. Música que pasa de estar dentro del mundo a estar fuera (o al revés). Ejemplo: una canción que toca un personaje en escena y que después continúa como música de fondo cuando el jugador se aleja.

</details>
