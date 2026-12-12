# GA01 — Fundamentos de audio

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Fundamentos del Sonido · **Clases:** 4 · **Correlativas:** —
>
> **Objetivos de aprendizaje**
> * Entender el sonido como fenómeno físico y perceptivo (acústica y psicoacústica)
> * Manejar audio digital, decibeles y loudness con precisión
> * Editar y procesar en un DAW con un flujo de trabajo orientado a juegos
> * Grabar sonidos de campo y foley, y sintetizar sonidos simples
>
> **Conocimientos previos:** ninguno
>
> **Nota del departamento:** si nunca trabajaste con audio, esta materia es la base de todo lo demás: no la saltees. Si ya trabajás con sonido o música, usala como repaso y prestá atención a cómo cada concepto (dB, sample rate, fase, loudness) reaparece después en el motor y el middleware con otros nombres

## Acústica básica

* El **sonido** es una variación de presión que viaja por un medio (aire, agua, sólidos)
* Propiedades de una onda:
  * **Frecuencia** (Hz): ciclos por segundo. Percibida como **altura**. Rango audible ≈ 20 Hz a 20 kHz
  * **Amplitud**: cuánto varía la presión. Percibida como **sonoridad**
  * **Longitud de onda** (λ = velocidad / frecuencia). A 343 m/s, 100 Hz ≈ 3,4 m; 10 kHz ≈ 3,4 cm
  * **Fase**: en qué punto del ciclo está la onda. Dos señales iguales en contrafase se cancelan
  * **Timbre**: la combinación de armónicos y su envolvente
* **Velocidad del sonido**: ≈ 343 m/s en aire a 20 °C. En un juego esto explica el **retraso entre el destello y el trueno**, y por qué una explosión lejana se oye después de verla (algunos motores lo simulan)
* **Ley del inverso del cuadrado**: en campo libre, cada vez que se duplica la distancia el nivel cae ≈ **6 dB**. Es la base de la curva *Logarithmic* de los motores
* **Absorción del aire**: con la distancia se pierden más los agudos que los graves → por eso usamos low pass en función de la distancia
* **Reflexiones**:
  * **Sonido directo**: llega primero
  * **Reflexiones tempranas** (*early reflections*): primeros ≈ 50–80 ms, dan idea del tamaño y forma del espacio
  * **Cola de reverberación**: reflexiones densas que decaen. **RT60** = tiempo que tarda en caer 60 dB
* **Difracción**: el sonido "dobla" esquinas (más los graves). **Transmisión**: atraviesa paredes (perdiendo agudos)
* **Efecto Doppler**: cambio de frecuencia por movimiento relativo entre fuente y oyente

## Psicoacústica

* **Curvas de igual sonoridad** (Fletcher-Munson / ISO 226): el oído es más sensible entre 2 y 5 kHz. A bajo volumen percibimos menos graves y agudos
* **Enmascaramiento**: un sonido fuerte tapa a otros cercanos en frecuencia (y en el tiempo). Clave para la mezcla de juegos: si todo ocupa la misma banda, nada se entiende
* **Localización**:
  * **ITD** (diferencia interaural de tiempo): útil en graves
  * **ILD** (diferencia interaural de nivel): útil en agudos, por la sombra de la cabeza
  * **Pabellón auditivo (pinna)**: filtra según la elevación y adelante/atrás → base del **HRTF**
* **Efecto precedencia (Haas)**: localizamos según el primer frente de onda, aunque lleguen ecos más fuertes después (hasta ≈ 30–40 ms)
* **Habituación**: dejamos de prestar atención a sonidos constantes → los ambientes necesitan variación
* **Fatiga auditiva**: sonidos agudos y repetitivos cansan. Importa en juegos de muchas horas

## Audio digital

* **Muestreo**: tomar el valor de la señal muchas veces por segundo
  * **Sample rate**: 44.1 kHz (música), **48 kHz** (video y juegos), 96 kHz (diseño sonoro con mucho pitch shifting)
  * **Teorema de Nyquist**: se puede representar hasta la mitad del sample rate. Frecuencias por encima generan **aliasing**
* **Bit depth**: resolución de cada muestra
  * 16 bit ≈ 96 dB de rango dinámico; **24 bit** ≈ 144 dB; 32 bit float: prácticamente sin clipping interno
* **dBFS**: decibeles relativos a escala completa. 0 dBFS es el máximo; por encima hay **clipping**
* **True peak** (dBTP): estimación del pico real después de la conversión D/A. Dejar margen (≈ −1 dBTP)
* **Loudness (LUFS / LKFS)**: medida de sonoridad percibida, ponderada en frecuencia y en el tiempo
  * **Integrated**: promedio de toda la pieza
  * **Short-term** (3 s) y **Momentary** (400 ms)
  * **LRA** (Loudness Range): rango dinámico percibido
* **Formatos**: WAV/AIFF (sin compresión), FLAC (sin pérdida), Ogg Vorbis / Opus / MP3 / AAC (con pérdida), ADPCM (compresión simple, poca CPU)
* **Dither**: ruido muy bajo que se agrega al reducir bit depth (24 → 16) para evitar distorsión de cuantización
* **Latencia**: tiempo entre que algo ocurre y se escucha. En juegos depende del tamaño del buffer de audio del motor. Más de ≈ 50 ms empieza a notarse en acciones del jugador

## Decibeles en la práctica

| Cambio | Efecto |
|---|---|
| +6 dB | El doble de amplitud |
| +10 dB | Se percibe "el doble de fuerte" |
| +3 dB | El doble de potencia (sumar dos fuentes iguales no correlacionadas) |
| −∞ dB | Silencio (volumen 0) |

* Los sliders de volumen lineales (0 a 1) deben convertirse a dB: `dB = 20 · log10(valor)`
* En los middleware, el volumen de cada objeto suele estar en dB; los RTPC/parámetros dibujan curvas sobre esos dB

## Reaper para game audio

* **Reaper** es el DAW más usado en game audio: liviano, barato, muy configurable y con excelente render por lotes. Wwise incluye integración con Reaper (*ReaWwise*)
* Configuración inicial recomendada:
  * *Preferences > Audio > Device*: 48 kHz, buffer 256 para editar / 64–128 para grabar
  * *Project Settings*: 48 kHz, 24 bit
  * Activar *Snap* a la grilla de tiempo cuando se compone, desactivar para editar SFX
* Conceptos y atajos útiles:

| Concepto | Para qué |
|---|---|
| **Items** y **Takes** | Un item puede tener varias tomas; `T` cambia de take |
| **Regiones** (`Shift+R`) | Definen qué se exporta y con qué nombre |
| **Region Render Matrix** | Qué pista se exporta en cada región |
| **Wildcards** (`$region`, `$item`, `$track`, `$project`) | Nombre automático de archivos |
| **Subprojects** | Un proyecto dentro de otro (útil para SFX complejos reutilizables) |
| **Item FX / Take FX** | Efectos por item (no por pista) |
| **Dynamic Split** (`D`) | Corta automáticamente por transientes o silencios |
| **Batch File Converter** | Convertir y procesar muchos archivos a la vez |
| **Actions** (`?`) y **SWS Extension** | Automatizar tareas repetitivas |
| **ReaScript** (Lua/Python) | Scripts propios (ej. renombrar 500 archivos) |

* **Video en la línea de tiempo**: arrastrar un `.mp4` a una pista y abrir la ventana de video (`Ctrl+Shift+V`)
* Extensiones recomendadas: **SWS**, **ReaPack** (gestor de scripts: Lokasenna, X-Raym, MPL), **js_ReaScriptAPI**

## Grabación de campo y foley

* **Micrófonos**:
  * **Shotgun** (supercardioide/hipercardioide): foley y fuentes puntuales en exteriores
  * **Cardioide de condensador**: foley en estudio, voces
  * **Par estéreo** (XY, ORTF, MS): ambientes
  * **Contacto / piezo**: vibraciones de objetos (metales, superficies)
  * **Hidrófono**: bajo el agua
  * **Ambisonics** (primer orden o superior): ambientes 360° para VR
* **Grabadores** de campo: 24 bit / 48 o 96 kHz, preamps silenciosos, protección de viento (*dead cat*)
* **Buenas prácticas**:
  * Grabar a **96 kHz** lo que después se va a bajar de pitch (conserva información en agudos)
  * **Slate**: decir en voz qué se graba antes de cada toma
  * Grabar **muchas tomas** y variaciones: después se convierten en variaciones del juego
  * Grabar **room tone** (silencio del lugar) 30–60 s
  * Cuidar el nivel: picos alrededor de −12 dBFS dejan margen
* **Foley para juegos**:
  * **Pasos**: cada superficie (pasto, grava, madera, metal, agua, nieve) y cada tipo de calzado; caminar, correr, aterrizar, arrastrar
  * **Ropa / equipamiento** (*cloth / gear*): movimientos del personaje, mochila, armadura
  * **Manipulación de objetos** (*props*): agarrar, soltar, abrir, usar
* **Metadata**: nombrar y etiquetar los archivos (UCS — *Universal Category System* es el estándar más usado para librerías)

## Síntesis para diseño sonoro

* **Sustractiva**: oscilador rico en armónicos → filtro → envolvente. Base de la mayoría de sintes (UI, sci-fi, zumbidos)
* **FM** (modulación de frecuencia): timbres metálicos, campanas, láseres, sonidos retro
* **Aditiva**: suma de senoidales. Tonos puros, UI
* **Granular**: fragmenta audio en granos de pocos ms y los reordena. Texturas, ambientes, transformaciones de voces, motores
* **Wavetable**: recorre tablas de ondas. Sonidos evolutivos (Serum, Vital)
* **Física / modelado**: simula objetos (cuerdas, tubos, impactos). Base de mucho audio procedural
* **Ruido**: blanco, rosa, marrón; filtrado da viento, lluvia, fuego, vapor
* Envolvente **ADSR** (Attack, Decay, Sustain, Release) y **LFO** (oscilador de baja frecuencia para modular)
* Sintes gratuitos recomendados: **Vital**, **Surge XT**, **Dexed** (FM)

## Procesamiento esencial

| Proceso | Uso en game audio |
|---|---|
| **EQ** | Limpiar graves innecesarios (HPF), separar capas, dar carácter |
| **Compresión** | Densidad, control de picos, pegar capas |
| **Limitador** | Proteger picos al exportar |
| **Saturación / distorsión** | Agresividad, presencia en parlantes chicos |
| **Transient shaper** | Más "punch" o más suave |
| **Pitch shift / time stretch** | Cambiar tamaño, crear variaciones |
| **Reverb / delay** | Espacio (en general lo pone el juego, no el asset) |
| **Gate / expander** | Limpiar ruido de grabaciones |
| **De-noise / de-click** (iZotope RX, etc.) | Restauración |
| **Convolución** | Reverbs reales y procesos creativos con cualquier IR |
| **Vocoder / formant** | Voces robóticas y criaturas |

## Ejemplos resueltos

### Ejemplo resuelto: distancia y nivel
* Una explosión mide 110 dB a 1 m. ¿Cuánto llega a 32 m? 1 → 2 → 4 → 8 → 16 → 32 son **5 duplicaciones** → 110 − 5 × 6 = **80 dB**
* El mismo cálculo explica por qué en el juego la curva de atenuación no puede ser lineal: los primeros metros bajan mucho más que los últimos

### Ejemplo resuelto: slider a decibeles
| Valor del slider | dB |
|---|---|
| 1 | 0 |
| 0,5 | −6 |
| 0,25 | −12 |
| 0,1 | −20 |
| 0,01 | −40 |
Un slider lineal conectado directo a un volumen en dB hace que casi todo el recorrido suene igual y el final caiga de golpe.

### Ejemplo en un juego
* En los juegos de disparos competitivos, los pasos enemigos suelen tener mucho contenido en medios y agudos: son las frecuencias que mejor sobreviven al enmascaramiento de las explosiones (fuertes en graves)

### Contraejemplo
* Normalizar todos los SFX a 0 dBFS de pico: un clic de interfaz y una explosión terminan sonando con la misma fuerza percibida o al revés

## Errores frecuentes

* Confundir dBFS con dB SPL, o volumen percibido con nivel de pico
* Grabar con niveles demasiado altos (clipping) o demasiado bajos (ruido al subir la ganancia)
* Procesar de más: EQ y compresión en todo, sin saber qué problema se resuelve
* Exportar con silencio al principio, que retrasa el sonido en el juego
* Escuchar siempre en el mismo sistema (solo auriculares o solo parlantes)

## Actividades prácticas

* [Trabajos prácticos de GA01](../ejercicios/consignas/fundamentos/README.md) · [Resoluciones](../ejercicios/resultados/fundamentos/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Cálculos correctos de acústica, decibeles y audio digital
* Grabaciones limpias, sin clipping ni ruido evitable
* Edición precisa (cortes, fades, sin clics)
* Procesamiento justificado por un problema o una intención
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Reaper — Manual de usuario](https://www.reaper.fm/userguide.php)
* [Kenny Gioia — tutoriales de Reaper (YouTube, "REAPER Mania")](https://www.youtube.com/@REAPERMania)
* [Universal Category System (UCS)](https://universalcategorysystem.com/)
* [Vital](https://vital.audio/) y [Surge XT](https://surge-synthesizer.github.io/) (sintes gratuitos)
* Libro: *The Sound Effects Bible* — Ric Viers
* Libro: *Designing Sound* — Andy Farnell

## Autoevaluación
1. Si duplicás la distancia a una fuente puntual en campo libre, ¿cuánto baja el nivel?
2. ¿Por qué conviene grabar a 96 kHz algo que vas a bajar dos octavas?
3. ¿Qué diferencia hay entre dBFS, dBTP y LUFS?
4. Explicá qué es el enmascaramiento y dá un ejemplo en un juego de disparos.
5. ¿Qué información usa el cerebro para saber si un sonido está adelante o atrás?
6. ¿Qué wildcard de Reaper usarías para que cada región se exporte con su nombre?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. Baja **6 dB**.
2. Porque al bajar dos octavas la frecuencia se divide por 4: lo que estaba entre 20 y 48 kHz (que solo se capta a 96 kHz) baja al rango audible y aporta detalle. Grabado a 48 kHz, ese contenido no existe y el resultado suena opaco.
3. **dBFS**: nivel de muestra respecto del máximo digital (0 dBFS). **dBTP**: pico real entre muestras, después de reconstruir la señal (puede superar el pico de las muestras). **LUFS**: sonoridad percibida, ponderada por frecuencia y en el tiempo.
4. Un sonido tapa a otro de frecuencias parecidas y más débil. Ejemplo: en un tiroteo, las explosiones (graves y medios) tapan los pasos de un enemigo si los pasos no tienen contenido agudo propio.
5. Diferencias de tiempo y de nivel entre los oídos (izquierda-derecha) y, sobre todo, los cambios en el espectro que producen el pabellón de la oreja, la cabeza y el torso (la HRTF); también, mover la cabeza.
6. `$region`.

</details>
