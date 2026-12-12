# GA15 — Audio inmersivo, VR y AR

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Audio Interactivo · **Clases:** 1 · **Correlativas:** GA07
>
> **Objetivos de aprendizaje**
> * Entender HRTF, binaural y ambisonics
> * Conocer las herramientas de espacialización
> * Diseñar audio para experiencias en primera persona en VR y AR
>
> **Conocimientos previos:** GA07

## ¿Por qué es distinto?

* En realidad virtual el jugador **mueve la cabeza** libremente: el sonido tiene que quedar "pegado" al mundo, no a la pantalla
* El audio es clave para la **presencia** (sentir que estás ahí) y para guiar la atención: no se puede "encuadrar" con la cámara, el jugador mira donde quiere
* Errores de audio en VR rompen la inmersión mucho más que en pantalla

## HRTF y binaural

* **HRTF** (*Head-Related Transfer Function*): cómo la cabeza, el torso y las orejas filtran un sonido según su dirección
* Aplicando HRTF a una fuente mono obtenemos audio **binaural**: con auriculares se percibe arriba, abajo, adelante y atrás
* Limitaciones:
  * Las HRTF genéricas no funcionan igual para todas las personas (confusión adelante/atrás)
  * Funciona mejor con sonidos de **banda ancha** (con agudos)
  * Cuesta CPU: aplicar a las fuentes importantes
* **Head tracking**: el giro de cabeza actualiza el procesamiento en tiempo real; ayuda mucho a resolver ambigüedades

## Ambisonics

* Formato que representa el **campo sonoro completo** (una esfera) en lugar de canales de parlantes
* **Primer orden (FOA)**: 4 canales (W, X, Y, Z). Órdenes superiores (HOA) = más precisión espacial
* Formatos de canal: **AmbiX** (ACN/SN3D, el más usado) y FuMa (antiguo)
* Usos en juegos: **beds de ambiente** 360° que rotan con la cabeza. Se graban con micrófonos ambisonics o se crean posicionando fuentes en un panner ambisonics en el DAW
* Wwise, FMOD, Unity (con plugins) y Unreal soportan reproducción ambisonics con decodificación binaural

## Herramientas

* **Steam Audio** (Valve): HRTF, oclusión física, transmisión, reflexiones y reverb calculadas por geometría (con opción de *baking*). Plugins para Unity, Unreal, FMOD y Wwise
* **Meta XR Audio SDK**: HRTF, reflexiones y ambisonics optimizados para Quest. Plugins para Unity, Unreal, FMOD y Wwise
* **Resonance Audio** (Google, open source): espacialización y ambisonics multiplataforma. Ya no recibe desarrollo activo de Google, pero sigue disponible
* **Wwise Spatial Audio** y su espacializador; **FMOD** con resonance/steam/meta como plugins
* **Unreal**: espacialización nativa (*Built-in Spatialization*, HRTF con plugins), *Audio Gameplay Volumes*
* **Apple** (visionOS): *Spatial Audio* nativo con RealityKit

## Diseño para VR/AR

* **Todo lo del mundo** en mono y espacializado; pocos sonidos "pegados a la cabeza" (*head-locked*)
* **Música**: decidir si es diegética (en el espacio), *world-locked* (ambisonics) o *head-locked* (estéreo tradicional)
* **UI**: espacializada en la posición del panel o de la mano
* **Escala realista**: los objetos suenan del tamaño que son; atenuaciones más realistas que en juegos de pantalla
* **Cerca del oído** (*near-field*): sonidos a menos de 1 m necesitan tratamiento especial (efecto de proximidad, nivel interaural) — los SDKs incluyen opciones de near-field
* **Guiar la atención**: un sonido a la espalda hace girar al jugador
* **Comodidad**: evitar sonidos que confundan la orientación o generen mareo (graves muy fuertes constantes, cambios bruscos de espacio)
* **AR**: el sonido se mezcla con el mundo real → oclusión y reverb deben parecerse al lugar real (algunos SDKs estiman la acústica de la habitación)

## Rendimiento en VR

* Los visores independientes (Quest) tienen CPU limitada y el juego tiene que mantener **72–120 fps**
* Limitar las fuentes con HRTF de alta calidad; usar *baking* de reflexiones
* La **latencia** de movimiento de cabeza → audio debe ser mínima

## Ejemplos resueltos

### Ejemplo resuelto: cuatro fuentes en VR
| Fuente | Tipo | Por qué |
|---|---|---|
| Radio en la mesa | World-locked | Está en el mundo: si giro la cabeza, se queda en su lugar |
| Respiración del personaje | Head-locked | Es mía: me sigue |
| Aviso de "batería baja" | Head-locked, suave | Información del sistema |
| Pájaro que vuela | World-locked, en movimiento | Atrae la mirada hacia arriba |

### Ejemplo en un juego
* En los juegos de VR de terror, un sonido detrás del jugador (un paso, una respiración) es la herramienta principal para hacerlo girar

### Contraejemplo
* Música estéreo pegada a la cabeza con elementos muy localizados (una campana a la izquierda): al girar, la campana sigue a la izquierda y el jugador la busca en el mundo

## Errores frecuentes

* Música y ambientes que se mueven con la cabeza cuando deberían estar fijos en el mundo
* Espacializar todo, incluso lo que debería ser 2D
* Ignorar el costo de CPU de la espacialización

## Actividades prácticas

* [Trabajos prácticos de GA15](../ejercicios/consignas/inmersivo/README.md) · [Resoluciones](../ejercicios/resultados/inmersivo/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Uso correcto de binaural y ambisonics
* Decisiones de espacialización justificadas
* Análisis con vocabulario técnico
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Steam Audio — documentación](https://valvesoftware.github.io/steam-audio/)
* [Meta XR Audio SDK](https://developers.meta.com/horizon/documentation/unity/meta-xr-audio-sdk-unity/)
* [Resonance Audio](https://resonance-audio.github.io/resonance-audio/)
* Libro: *Immersive Sound* — Agnieszka Roginska & Paul Geluso (eds.)

## Autoevaluación
1. ¿Qué es una HRTF y por qué una genérica puede fallar?
2. ¿Qué diferencia hay entre un sonido world-locked y uno head-locked? Dá un ejemplo de cada uno.
3. ¿Cuántos canales tiene el ambisonics de primer orden?
4. ¿Qué cambia en el diseño de UI sonora en VR?
5. ¿Qué técnica usarías para tener reflexiones realistas sin gastar mucha CPU?

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. La función que describe cómo la cabeza, las orejas y el torso modifican el sonido según la dirección de la que llega. Una genérica puede fallar porque cada persona tiene orejas distintas: algunos oyentes confunden adelante con atrás o perciben mal la altura.
2. **World-locked**: fijo en el mundo, aunque gires la cabeza (una radio en la mesa). **Head-locked**: sigue a la cabeza (la respiración propia, una notificación del sistema).
3. **4** canales (W, X, Y, Z).
4. Los sonidos de interfaz se ubican en el espacio donde está la interfaz (un panel en la mano suena desde la mano), se evita que todo suene "dentro de la cabeza" y se cuida la fatiga: sonidos más suaves y cortos.
5. Reflexiones precalculadas (*baking*) o una reverb por habitación con zonas y portales, en lugar de trazar rayos en tiempo real para cada fuente.

</details>
