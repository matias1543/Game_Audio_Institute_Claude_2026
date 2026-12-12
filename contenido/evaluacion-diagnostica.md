# GA00 — Evaluación diagnóstica

> **Departamento:** Game Audio · **Responsable:** Dirección Académica · **Duración:** 1 clase (3 h) + tarea domiciliaria
>
> **Objetivo:** conocer el punto de partida real de cada estudiante en escucha, audio técnico, música, diseño sonoro e implementación, sin suponer nada por la experiencia previa: hacer música, sonido para cine o programar no equivale a saber hacer audio para juegos. **No se aprueba ni se desaprueba.**
>
> **Materiales:** auriculares, un celular o grabador, y un editor de audio ([Reaper](https://www.reaper.fm/) tiene evaluación gratuita; [Audacity](https://www.audacityteam.org/) es gratis)

## Cómo se usa

* Respondé **sin buscar** información: lo que no sabés es justamente lo que nos interesa
* Guardá **todo**. Al terminar la carrera se repiten las partes A y C y se comparan los resultados
* Las respuestas de referencia están en la [resolución](../ejercicios/resultados/diagnostico/ej1/README.md). **No las mires antes de responder**
* Registrá el resultado en tu [registro de progreso](../plantillas/registro-progreso.md)

## Parte A — Autoevaluación (0 a 4)

0 = nunca lo escuché · 1 = me suena · 2 = lo puedo explicar · 3 = lo apliqué alguna vez · 4 = lo aplico con criterio

| Área | Tema | 0–4 |
|---|---|---|
| Acústica | Frecuencia, amplitud, longitud de onda, ley de la inversa del cuadrado | |
| Audio digital | Frecuencia de muestreo, profundidad de bits, dBFS, loudness (LUFS) | |
| Edición | DAW, cortes, fades, normalización, exportación por lotes | |
| Grabación | Micrófonos, grabación de campo, foley | |
| Procesamiento | EQ, compresión, reverb, pitch shifting | |
| Música | Escalas, acordes, ritmo, forma, motivos | |
| Diseño sonoro | Capas, variaciones, diseñar lo que no existe | |
| Interactividad | Audio lineal vs. interactivo, diegético, anti-repetición | |
| Implementación | Audio Source, eventos, parámetros, estados | |
| Middleware | Wwise, FMOD | |
| Música adaptativa | Remezcla vertical, resecuenciación horizontal, stingers | |
| Mezcla | Buses, ducking, prioridades, rango dinámico | |
| Programación | Variables, condiciones, funciones, C# o Blueprints | |
| Plataformas | Compresión, memoria, streaming | |

## Parte B — Preguntas conceptuales (45 min)

1. ¿Qué diferencia hay entre el sonido de una película y el de un videojuego? Nombrá al menos tres.
2. Un sonido de pasos se escucha 2.000 veces en una partida. ¿Qué problema aparece y cómo lo resolverías?
3. ¿Qué significa que un sonido sea **diegético**? Dá un ejemplo de un juego.
4. Si un sonido está a 80 dB a 1 metro, ¿aproximadamente cuánto mide a 2 metros en campo libre?
5. ¿Qué tiene que hacer la música cuando el jugador pasa de explorar a combatir? ¿Qué podría salir mal?
6. ¿Qué es más importante que se escuche siempre: la música, un diálogo o el aviso de que un enemigo ataca? ¿Por qué?
7. ¿Para qué sirve un middleware de audio como Wwise o FMOD?
8. ¿Qué crees que te va a costar más de esta carrera y por qué?

## Parte C — Práctica (domiciliaria, 2 a 3 h)

1. **Mapa sonoro (20 min):** sentate 10 minutos en un lugar con los ojos cerrados y anotá todos los sonidos que escuchás. Clasificalos: cerca o lejos, continuos o puntuales, naturales o humanos
2. **Grabación (40 min):** con el celular, grabá **5 sonidos distintos de una misma acción** (por ejemplo, 5 golpes sobre materiales distintos, o 5 maneras de cerrar una puerta). Exportalos como archivos separados, recortados y sin silencio al principio
3. **Diseño (45 min):** con tus grabaciones o sonidos libres, armá el sonido de **un objeto que no existe** (una puerta mágica, un arma de energía, una criatura pequeña). Entregá el archivo y una línea que explique qué capas usaste
4. **Escucha de un juego (20 min):** elegí 2 minutos de un video de gameplay y anotá todos los sonidos que escuchás. ¿Cuáles te dan información para jugar? ¿Cuáles construyen el mundo? ¿Cuáles cuentan una emoción?

## Parte D — Lectura sonora (15 min)

En clase, se reproduce un fragmento de un juego **sin imagen**. Escribí:
* ¿Qué está pasando?
* ¿Dónde estamos?
* ¿Qué siente el personaje?

## Interpretación

| Resultado | Qué significa | Ajuste |
|---|---|---|
| Parte A ≤ 1 en acústica, audio digital y edición | Punto de partida de quien empieza en audio | Ritmo normal; GA01 completa; diario de escucha diario; ejercicios extra de edición |
| C1 con pocos sonidos o sin clasificar | Falta entrenamiento de escucha | Foco en el diario de escucha y GA01 (psicoacústica) |
| C2 con clics, silencios o ruido | Falta técnica de edición y grabación | Ejercicios extra de GA01 (Reaper, grabación) |
| C3 de una sola capa | Esperable antes de GA06 | Usarlo como "antes" en el portfolio |
| B2, B5 o B6 sin respuesta | Falta noción de audio interactivo | Esperable antes de GA02 y GA05 |
| Parte A ≥ 3 en música | Experiencia musical | Avanzar rápido en GA03; foco en implementación (GA04–GA09) |
| Parte A ≥ 3 en programación | Experiencia técnica | Avanzar rápido en GA05; **no** usar ese tiempo para saltear escucha, grabación y diseño sonoro |
| Sin experiencia en programación | — | Ruta sin código en GA05, GA10, GA11 y GA12 (Visual Scripting, Blueprints, middleware) |

* Registrar los resultados en el [registro de progreso](../plantillas/registro-progreso.md)
