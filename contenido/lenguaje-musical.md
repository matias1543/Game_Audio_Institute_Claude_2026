# GA03 — Lenguaje musical y composición para juegos

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Composición Musical (con el Profesor de Producción Musical) · **Clases:** 3 · **Correlativas:** —
>
> **Objetivos de aprendizaje**
> * Leer y usar los elementos básicos del lenguaje musical: ritmo, altura, escalas, acordes y forma
> * Usar la tensión y la resolución con intención expresiva
> * Construir motivos y temas que se puedan reconocer, variar y repetir
> * Componer y producir una pieza corta pensada para funcionar en un juego
>
> **Conocimientos previos:** ninguno
>
> **Nota del departamento:** esta materia no busca formar compositores en tres clases, sino dar el vocabulario y las herramientas para **componer piezas simples** y para **trabajar con compositores**. Si ya componés, usala como repaso y concentrate en los ejercicios de motivo y forma, que preparan la música adaptativa de GA08. Si no tocás ningún instrumento, alcanza con un DAW o un editor de partituras gratuito

## Ritmo, tempo y métrica

* **Pulso**: la unidad regular que se siente al marcar el tiempo con el pie
* **Tempo**: velocidad del pulso, en BPM (pulsos por minuto). Referencias: 60–80 BPM calma, 90–120 caminar o explorar, 130–170 acción
* **Métrica (compás)**: cómo se agrupan los pulsos. 4/4 (el más común), 3/4 (vals, balanceo), 6/8 (dos pulsos divididos en tres: sensación de galope o de mar)
* **Duración de las figuras**: redonda, blanca, negra, corchea, semicorchea. En un DAW se ven como bloques en la grilla del piano roll
* **En juegos**: el tempo y la métrica se eligen pensando en la **cuantización** de las transiciones (GA07, GA08): un tema de 120 BPM en 4/4 tiene un compás cada 2 segundos, y la música solo puede cambiar en puntos de esa grilla
* Cálculo útil: **duración de un compás (s) = pulsos por compás × 60 / BPM**

## Altura: escalas, modos y tonalidad

* **Semitono y tono**: la distancia más chica del sistema occidental y su doble
* **Escala mayor**: tono, tono, semitono, tono, tono, tono, semitono (do mayor: do re mi fa sol la si)
* **Escala menor natural**: tono, semitono, tono, tono, semitono, tono, tono (la menor: la si do re mi fa sol)
* **Modos**: el mismo conjunto de notas empezando en otro grado produce colores distintos:

| Modo | Rasgo | Asociación frecuente (convención, no regla) |
|---|---|---|
| Jónico (mayor) | Estable, luminoso | Heroico, alegre |
| Dórico | Menor con la sexta mayor | Aventura melancólica, folk |
| Frigio | Menor con la segunda menor | Tensión, exotismo, peligro |
| Lidio | Mayor con la cuarta aumentada | Maravilla, magia, sueño |
| Mixolidio | Mayor con la séptima menor | Aventura relajada, rock |
| Eólico (menor natural) | Melancólico | Drama, tristeza |

* **Pentatónica**: cinco notas sin semitonos; suena consonante en casi cualquier combinación. Muy útil para música generativa o capas que se superponen
* Las asociaciones emocionales son **convenciones culturales**, no leyes: cambian entre culturas y se pueden subvertir

## Armonía: acordes, tensión y resolución

* **Acorde**: tres o más notas simultáneas. **Tríada** mayor (luminosa) y menor (sombría); **disminuida** (inestable)
* **Funciones**: en una tonalidad, el acorde del primer grado (**tónica**) da reposo; el del quinto (**dominante**) genera tensión que pide volver a la tónica; el del cuarto (**subdominante**) prepara
* Progresiones frecuentes: I–IV–V–I, I–V–vi–IV, i–VI–III–VII (menor)
* **Tensión y resolución** es la herramienta expresiva central: la música crea expectativas y decide cuándo cumplirlas
* **Pedal y drone**: una nota sostenida debajo de acordes que cambian. Da continuidad y es muy usada en ambientes musicales de juegos porque permite superponer capas sin choques

## Motivo, tema y forma

* **Motivo**: la idea musical más chica que se reconoce (unas pocas notas con un ritmo)
* **Tema**: una frase completa construida con motivos
* **Leitmotiv**: un motivo asociado a un personaje, lugar o idea, que reaparece transformado. Muy usado en juegos: *Undertale* (Toby Fox, 2015) es conocido por reutilizar y transformar sus motivos a lo largo de todo el juego
* **Variaciones de un motivo**: cambiar el ritmo, el modo (de mayor a menor), el tempo, la instrumentación, invertirlo o fragmentarlo. Es la base de la música adaptativa: el mismo material para exploración, combate y derrota
* **Forma**: cómo se organizan las secciones (A, B, A'; estrofa y estribillo). En juegos, la forma se piensa en **loops** y **segmentos** (GA08): la música tiene que poder repetirse sin cansar y sin un final evidente

## Timbre, instrumentación y producción

* **Timbre**: el color de un sonido; distingue una flauta de un violín en la misma nota
* **Registro**: grave, medio, agudo. Dejar espacio en el registro de las voces y de los sonidos de juego importantes (GA13)
* **Instrumentación como identidad**: elegir pocos instrumentos característicos construye la identidad sonora de un juego (por ejemplo, el uso del violonchelo solista en *Journey* de Austin Wintory, la primera banda sonora de videojuego nominada al Grammy)
* **Producción**: instrumentos virtuales (VST), samples, grabación propia; mezcla y masterización básicas (GA13)
* **Limitaciones como estilo**: el chiptune nació de las restricciones del hardware y hoy es una elección estética

## Componer para juegos: primeros principios

* La música **acompaña al jugador**, no a un espectador: no sabe cuánto va a durar una escena
* Pensar en **loops** con un punto de unión invisible (la última nota resuelve hacia la primera)
* Dejar **espacio** para los efectos y las voces: menos densidad en el registro medio
* Componer **material variable** (motivos que se pueden transformar) en lugar de una sola pieza cerrada
* Probar la música **con el juego** o con un video de gameplay, nunca solo en el DAW

## Ejemplos resueltos

### Ejemplo resuelto: duración y muestras
* 4/4 a 90 BPM: 4 × 60 / 90 = **2,667 s** por compás
* Un loop de 16 compases: **42,667 s** = 2.048.000 muestras a 48 kHz
* Si el archivo dura 42,7 s (unos 1.600 muestras de más), cada repetición se desfasa: después de 10 vueltas, la música está 0,33 s corrida respecto de las otras capas

### Ejemplo en un juego
* En muchos juegos de rol, el tema de un personaje aparece en la pantalla de título, en la exploración y en el combate final con otra instrumentación y tempo: el jugador lo reconoce aunque no se dé cuenta (leitmotiv)

### Contraejemplo
* Un loop que termina en la tónica con un acorde largo y un ritardando: cada repetición suena como un final y un nuevo comienzo

## Errores frecuentes

* Elegir tempo y métrica sin pensar en cómo se van a cuantizar las transiciones
* Loops con un final que "cierra" y delata la repetición
* Densidad constante en el registro medio, que tapa voces y efectos
* Asociaciones emocionales usadas como receta ("menor = triste") sin escuchar el resultado
* Temas sin motivos reconocibles, imposibles de variar

## Actividades prácticas

* [Trabajos prácticos de GA03](../ejercicios/consignas/lenguaje/README.md) · [Resoluciones](../ejercicios/resultados/lenguaje/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Uso correcto del vocabulario y de los cálculos (tempo, compás, duración)
* Motivos reconocibles y variaciones con intención
* Loop sin corte audible y con espacio para el resto del sonido del juego
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario

* [musictheory.net](https://www.musictheory.net/) — lecciones y ejercicios gratuitos de teoría musical
* [MuseScore](https://musescore.org/) (editor de partituras gratuito) y [LMMS](https://lmms.io/) (DAW gratuito)
* Phillips, W. — *A Composer's Guide to Game Music* (2014)
* Collins, K. — *Game Sound* (2008)
* Summers, T. — *Understanding Video Game Music* (2016)
* Kostka, S. y Payne, D. — *Tonal Harmony*
* Adler, S. — *The Study of Orchestration*
* Para escuchar y analizar: *Journey* (Austin Wintory), *Undertale* (Toby Fox), *Celeste* (Lena Raine), *FEZ* (Disasterpeace), *Hollow Knight* (Christopher Larkin)

## Autoevaluación

1. ¿Cuánto dura un compás de 4/4 a 90 BPM?
2. ¿Qué diferencia hay entre la escala mayor y el modo lidio?
3. ¿Por qué la pentatónica es útil para música que se superpone en capas?
4. ¿Qué función cumple el acorde de dominante?
5. ¿Qué es un leitmotiv y por qué es útil en música adaptativa?
6. Nombrá tres maneras de variar un motivo.

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. 4 × 60 / 90 = **2,667 s**.
2. El modo lidio tiene la **cuarta aumentada** (en fa lidio, si natural en lugar de si bemol); el resto es igual a la mayor. Suena más luminoso o "flotante".
3. Porque no tiene semitonos: casi cualquier combinación de sus notas suena consonante, así que capas que entran y salen en cualquier momento no chocan.
4. Genera tensión que pide resolver en la tónica: prepara el regreso. En un loop, terminar en la dominante invita a volver al principio.
5. Un motivo musical asociado a un personaje, lugar o idea. En música adaptativa sirve porque se puede variar (combate, derrota, victoria) manteniendo la identidad.
6. Por ejemplo: cambiar el ritmo, el modo, el tempo, el registro, la instrumentación, invertirlo o fragmentarlo.

</details>
