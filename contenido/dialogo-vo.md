# Diálogo, voces y localización

## El pipeline de diálogo

* En un juego narrativo puede haber **decenas de miles de líneas** de voz, en varios idiomas. Es una producción en sí misma
* Etapas:

```
Guion (narrativa)
   ↓
Planilla de líneas (ID, personaje, texto, contexto, intención, duración máxima)
   ↓
Casting y dirección de voces
   ↓
Sesiones de grabación
   ↓
Selección de tomas (circle takes) → edición → procesamiento
   ↓
Exportación con ID → implementación (middleware / motor)
   ↓
Subtítulos + localización (traducción, regrabación, lip-sync)
   ↓
QA de diálogo
```

## La planilla de diálogo

* Es la **fuente de verdad** del diálogo. Columnas típicas:

| Columna | Ejemplo |
|---|---|
| `line_id` | `VO_Q01_MERCHANT_003` |
| `personaje` | Mercader |
| `texto` | "¿Otra vez vos? Pasá, pasá." |
| `contexto` | El jugador vuelve a la tienda por segunda vez |
| `intención / emoción` | Fastidiado pero amable |
| `tipo` | Diálogo / bark / esfuerzo / narración |
| `procesamiento` | Ninguno / radio / casco / telepatía |
| `max_duracion` | Para lip-sync o timing de cinemática |
| `estado` | Escrito / grabado / editado / implementado |

* **Barks**: líneas cortas y reactivas que el sistema dispara solo ("¡Recargando!", "¡Lo veo!", "Mmm, ¿qué fue eso?"). Necesitan **muchas variaciones** por situación
* **Esfuerzos (efforts)**: respiraciones, golpes, saltos, dolor, muerte. Se graban en sesiones separadas

## Grabación y dirección

* **Sala** tratada y silenciosa; micrófono de condensador cardioide a 15–30 cm, filtro anti-pop
* Mismo setup (mic, distancia, preamp) en todas las sesiones del mismo personaje: la continuidad es clave
* **Dirección**: dar contexto (qué pasó antes, a quién le habla, a qué distancia está), no "leer el texto"
* Grabar **variantes de intensidad** (normal, gritando, susurrando) y de distancia de interlocutor
* Esfuerzos y gritos: al final de la sesión (cansan la voz)
* **Wild lines**: líneas sueltas. **Ensemble**: varios actores juntos (más natural, más difícil de editar)
* Registrar las **circle takes** (tomas elegidas) en la planilla durante la sesión
* Contratos y derechos: usos permitidos, idiomas, plataformas, uso de la voz para IA (cada vez más regulado; revisar la normativa y los convenios vigentes)

## Edición y procesamiento

* Limpieza: ruidos de boca, clics, ruido de fondo (iZotope RX o similar)
* **Respiraciones**: atenuar, no eliminar (suena artificial)
* **Niveles**: consistencia entre líneas. Referencia habitual de trabajo: diálogo normalizado por loudness (ej. −23 a −18 LUFS por línea según el proyecto) con picos controlados
* De-esser, EQ suave, compresión moderada
* **Procesamiento creativo** (radio, casco, intercomunicador, criatura, IA): en lo posible **en tiempo real en el middleware**, así la misma línea sirve en varios contextos
* Recorte: dejar pocos ms de aire al principio (sin silencio largo → latencia)
* Nombre del archivo = `line_id` exacto

## Implementación de diálogo

* **Wwise**:
  * **Dialogue Events**: eligen la línea según **Arguments** (personaje, situación, estado), muy útil para barks con muchas combinaciones
  * Objetos de voz marcados como **Voice** para habilitar idiomas
  * **External Sources**: para proyectos con muchísimas líneas, el juego decide qué archivo reproducir en tiempo de ejecución
* **FMOD**:
  * **Programmer Instrument** + **Audio Tables**: el evento es genérico y el código le pasa la "key" de la línea
  * Bancos de audio por idioma (*localized audio tables*)
* **Unreal**: **Dialogue Wave** + **Dialogue Voice** (contextos hablante/oyente) con soporte de localización y subtítulos
* **Unity nativo**: una tabla (ScriptableObject) `line_id → AudioClip + subtítulo`
* **Sistema de prioridades de voz**:
  * Una línea importante (historia) interrumpe a un bark; un bark no interrumpe a la historia
  * **Cooldowns**: un mismo bark no se repite antes de X segundos
  * **Ducking** de música y SFX bajo el diálogo

## Subtítulos

* Los subtítulos son una cuestión de **accesibilidad** (ver [Mezcla final, QA y accesibilidad](mezcla-final.md))
* Buenas prácticas:
  * Activados por defecto o preguntados al iniciar el juego
  * Tamaño ajustable y fondo opcional para contraste
  * Indicar quién habla (nombre o color)
  * Máximo 2 líneas, ≈ 38–42 caracteres por línea
  * **Closed captions**: además del diálogo, describir sonidos importantes (`[explosión a la izquierda]`, `[pasos acercándose]`)

## Localización

* Tipos:
  * **Solo texto** (subtítulos traducidos, voz original)
  * **Doblaje completo** (*full localization*)
* Desafíos:
  * **Duración**: el alemán o el español suelen ocupar más tiempo que el inglés. Definir tolerancias de duración (ej. ±10–20 %)
  * **Lip-sync**: en cinemáticas puede requerir regrabación con restricción de tiempo o animación facial generada por audio
  * **Consistencia** de personajes y terminología entre idiomas (glosario del juego)
  * **Variantes regionales**: español neutro / latinoamericano / de España; portugués de Brasil / de Portugal
* Entregar a los estudios de doblaje: planilla con contexto, referencia de audio original, duración máxima, pronunciación de nombres propios
* El sistema de audio debe poder **cambiar de idioma** sin reiniciar (o reiniciando, según el diseño) y cargar solo el idioma activo en memoria

## Videos y lecturas
* [Wwise — Dialogue Events](https://www.audiokinetic.com/library/)
* [FMOD — Programmer Instruments y Audio Tables](https://www.fmod.com/docs)
* [Game Accessibility Guidelines — subtítulos](https://gameaccessibilityguidelines.com/)
* Libro: *The Game Audio Strategy Guide* — Zdanowicz & Bambrick (capítulos de diálogo)

## Autoevaluación
1. ¿Qué es un bark y por qué necesita muchas variaciones?
2. ¿Por qué conviene aplicar el efecto "radio" en el middleware y no en el archivo?
3. Nombrá 5 columnas imprescindibles de una planilla de diálogo.
4. ¿Qué herramienta de Wwise usarías para elegir un bark según personaje y situación? ¿Y en FMOD?
5. ¿Qué diferencia hay entre subtítulos y closed captions?
