# GA06 — Producción sonora para videojuegos

> **Departamento:** Game Audio · **Profesor responsable:** Profesor de Sound Design · **Clases:** 4 · **Correlativas:** GA01, GA02
>
> **Objetivos de aprendizaje**
> * Pasar de un brief a un asset terminado
> * Diseñar sonidos por capas para armas, vehículos, criaturas, magia e interfaz
> * Producir ambientes y loops sin cortes, y variaciones coherentes
> * Organizar y exportar por lotes, y respetar las licencias de las librerías
>
> **Conocimientos previos:** GA01, GA02

## Del brief al asset

* Antes de abrir el DAW, respondé:
  * ¿Qué **comunica** este sonido? (¿es una amenaza? ¿una recompensa? ¿un error?)
  * ¿Cuántas veces va a sonar? (una por partida o cien por minuto)
  * ¿Desde dónde? (2D o 3D, cerca o lejos)
  * ¿Con qué compite en la mezcla?
  * ¿Cuál es la **estética** del juego? (realista, caricaturesca, retro, ciencia ficción)
* Pedí siempre **referencia visual**: video del gameplay, animación, concept art
* Trabajá **sobre la captura** del gameplay en el DAW (importá el video) para sincronizar y juzgar en contexto

## Ambientes

* Un ambiente de juego no es una sola grabación: es un **sistema** de capas
  * **Bed / base**: loop estéreo largo y suave (viento, tono de sala, zumbido de ciudad)
  * **Elementos puntuales (one-shots)**: pájaros, perros, gotas, crujidos. Se disparan al azar en el tiempo y en el espacio (3D)
  * **Emisores fijos**: fuentes que están en un lugar (una cascada, una máquina, una fogata). Loops mono en 3D
* Ventaja: con 1 loop + 10 one-shots evitamos que el jugador reconozca el ciclo y el ambiente "respira"
* Pensá en **zonas** y **transiciones** (bosque → cueva) con crossfades o snapshots/States

## SFX: capas y procesamiento

* La mayoría de los SFX de juego se construyen con **capas**. Un esquema clásico:
  * **Transiente / ataque**: el clic, el golpe inicial, lo que da definición
  * **Cuerpo**: el peso, las frecuencias medias y graves
  * **Cola**: la resonancia, el reverb, los escombros
  * **Sweetener**: un detalle característico (un sub-drop, un brillo, un elemento animal)
* Fuentes: grabación de foley, librerías, síntesis (Serum, Vital, Phase Plant), procesamiento extremo de grabaciones
* Procesos frecuentes:
  * EQ para separar capas (que no compitan en la misma banda)
  * Compresión y saturación para densidad
  * Pitch shifting y *time stretching* para tamaño (más grave = más grande)
  * Transient shaping para el impacto
  * Reverb **solo si el sonido no va a recibir la reverb del juego** (normalmente se entrega seco)
* **Entregá seco** todo lo que vaya a sonar en 3D: la espacialización y la reverb las pone el motor

## Loops perfectos

* Un loop no debe tener clic ni "salto" en el punto de unión
* Técnicas en Reaper:
  * Cortar en cruces por cero
  * Copiar el final sobre el principio con un **crossfade** largo y luego recortar
  * Verificar con *Repeat* activado en Reaper (`R`)
* Loops de ambiente: mínimo 30 a 60 segundos para que no se perciba el ciclo
* Loops de máquinas o motores: pueden ser muy cortos (1 a 3 s) si son estables

## Variaciones

* Regla práctica:
  * Sonidos muy frecuentes (pasos, disparos): 6 a 12 variaciones
  * Frecuentes (saltos, golpes): 3 a 6
  * Raros (eventos únicos): 1 o 2
* Las variaciones deben ser **distintas pero de la misma familia**: mismo nivel y carácter, cambian detalles
* Técnica rápida: una toma larga de foley (caminar 2 minutos) → cortar los mejores 10 pasos → igualar niveles → exportar como `_01` a `_10`

## Voces realistas y fantásticas

* **Voces realistas (VO)**: diálogos de personajes
  * Grabación seca, mic de condensador o dinámico de radio, sala tratada
  * Edición: limpieza de ruidos, respiraciones (atenuar, no eliminar del todo), de-essing
  * Niveles consistentes entre líneas y entre actores
  * Cada línea es un archivo con un ID: `vo_npc_merchant_greet_01.wav`, relacionado a un guion en planilla
* **Voces fantásticas / criaturas**:
  * Combinar voz humana con animales (cerdos, leones, aves), procesada
  * Pitch shifting, formant shifting, vocoder, granular, distorsión
  * Diseñar **vocalizaciones por estado**: idle, alerta, ataque, dolor, muerte
* **Esfuerzos (efforts)**: gruñidos, golpes, saltos, caídas. Son muchos y deben tener variaciones

## UI y feedback

* Los sonidos de interfaz definen la "personalidad" del juego antes de jugar
* Deben ser **cortos**, **claros** y coherentes entre sí (una familia sonora)
* Típicos: navegar, confirmar, cancelar, error, abrir/cerrar menú, comprar, subir de nivel
* El **feedback de gameplay** (acierto, daño, recompensa) tiene que destacarse en cualquier mezcla: frecuencias medias-agudas y transientes claros

## Exportación por lotes

* En Reaper, nombrar cada item o región con el nombre final del archivo
* **File > Render** (`Ctrl+Alt+R`):
  * *Source*: **Region render matrix** o **Selected media items**
  * *File name*: `$region` o `$item`
  * Formato: **WAV 48 kHz 24 bit**, mono o estéreo según el asset
  * Activar *Tail* si hay cola de efectos
* Verificar: nombres, cantidad de archivos, picos (sin clip, dejando aire: picos ≈ −1 dBFS)
* **Loudness**: no hay un estándar único en juegos, pero una referencia muy usada es la recomendación ASWG-R001 de Sony: alrededor de **−24 LUFS** integrados (±2) para la mezcla final en consolas/PC y alrededor de **−18 LUFS** en mobile

## Armas: cerca, medio y lejos

* Un arma en un shooter no es un solo sonido. Se diseña por **capas según distancia y entorno**:
  * **Close / mecánica**: el mecanismo, el gatillo, el retroceso (solo para el jugador)
  * **Body / disparo**: el núcleo
  * **Tail / cola**: depende del **entorno** (interior, exterior abierto, bosque, urbano). Se dispara una cola distinta según la zona
  * **Distant**: versión lejana (más grave y filtrada) que reemplaza o se mezcla según la distancia
* Además: **casquillos** (según superficie), **recarga**, **arma vacía**, **cambio de arma**, **impactos** (por material) y **zumbido de bala** (*whizz-by*) cuando pasa cerca
* Primera persona vs. tercera persona: el arma del jugador suena más grande y detallada que la de los enemigos

## Vehículos

* Técnica clásica: grabar el motor **a RPM estables** (ralentí, 1500, 3000, 4500, 6000…) en carga y sin carga
* Cada grabación se convierte en un loop; en el middleware se hacen **crossfades por RPM** (Blend Container en Wwise, capas con automatización en FMOD) y se ajusta pitch entre puntos
* Alternativa: **síntesis granular** sobre una aceleración grabada (plugins como REV de Crankcase Audio, o granulares de Wwise/FMOD/MetaSounds)
* Capas adicionales: escape, transmisión, turbo, neumáticos (por superficie y derrape), viento por velocidad, golpes de suspensión, colisiones

## Destrucción y físicas

* Los sistemas de física generan **cientos** de impactos: hay que organizarlos por **material** (madera, metal, vidrio, piedra, plástico) y **tamaño** (chico, mediano, grande)
* Variables que suele enviar el juego: velocidad del impacto, masa, material de cada objeto
* Diseñar también: **rodar**, **arrastrar** (*scrape*), **romper**, **escombros** (*debris*) que caen después
* Limitar instancias: una pila de cajas cayendo puede disparar 50 impactos a la vez

## Magia, sci-fi y lo que no existe

* No hay grabación "real": se construye con **metáforas sonoras**
  * Fuego mágico = fuego real + voces procesadas + campanas invertidas
  * Escudo de energía = zumbido eléctrico + pad sintético + capa de vidrio
* Principios:
  * **Anticipación → acción → resolución** (*cast*, *loop*, *impact*, *dissipate*)
  * Cada escuela/elemento con su **paleta** propia (hielo: cristales, crujidos, agudos; tierra: rocas, graves)
  * Las mismas reglas de lenguaje: el jugador tiene que poder reconocer el hechizo **sin verlo**

## Librerías y licencias

* **Librerías comerciales**: Boom Library, Sound Ideas, Pro Sound Effects, A Sound Effect (marketplace), etc.
* **Gratuitas o de bajo costo**:
  * **Sonniss GDC Game Audio Bundle**: paquete gratuito que se publica cada año con licencia libre de regalías para uso comercial (revisar la licencia de cada edición)
  * **Freesound.org**: cada sonido tiene su licencia Creative Commons (CC0, CC-BY, CC-BY-NC). **CC-BY exige atribución; NC prohíbe uso comercial**
* **Siempre** verificar y registrar la licencia de todo lo que usás (planilla con fuente y licencia)
* Las librerías son materia prima: un sonido de librería sin procesar casi nunca es un sonido "final" de juego

## Organizar tu librería

* Nombrar y etiquetar con **UCS** (Universal Category System): `CATsub_Descripción_Creador_Fuente`
* Buscadores: **Soundly** (tiene versión gratuita), **Soundminer**, **BaseHead**, o el **Media Explorer** de Reaper (con búsqueda por metadata)
* Guardar también tus **sesiones de diseño**: rehacer un sonido parecido es mucho más rápido desde la sesión

## Ejemplos resueltos

### Ejemplo resuelto: capas de un golpe de espada contra escudo
| Capa | Material | Función | Rango principal |
|---|---|---|---|
| Transiente | Llave inglesa contra una placa | El instante del golpe | 2–6 kHz |
| Cuerpo | Sartén golpeada, pitch −4 st | El peso | 150–800 Hz |
| Cola | Resonancia metálica filtrada | El material | 1–4 kHz, se desvanece |
| Sweetener | Golpe de bombo muy corto | Impacto físico | 50–100 Hz |

### Ejemplo de cálculo de variaciones
* El jugador da ≈ 2 pasos por segundo: en 5 minutos de exploración, 600 pasos. Con 3 variaciones, cada una suena 200 veces; con 8 y pitch ±3 %, la repetición deja de notarse

### Contraejemplo
* Entregar los SFX 3D con reverb incluida: en una cueva del juego suena la reverb de la cueva **más** la de la grabación

## Errores frecuentes

* Una sola capa para sonidos que necesitan peso, cuerpo y detalle
* Variaciones tan parecidas que se repiten, o tan distintas que parecen otro objeto
* Loops con clic en el punto de unión
* Sonidos que solo funcionan con la imagen
* Usar sonidos de librerías sin revisar la licencia

## Actividades prácticas

* [Trabajos prácticos de GA06](../ejercicios/consignas/produccion/README.md) · [Resoluciones](../ejercicios/resultados/produccion/README.md) (modo examen: intentá primero)
* Cada entrega se revisa con la [plantilla de crítica sonora](../plantillas/critica-sonora.md)

## Criterios de evaluación

* Comunicación: el sonido explica la acción, el tamaño y el material
* Calidad técnica (capas integradas, sin ruido ni clipping)
* Variaciones coherentes
* Coherencia con la identidad sonora
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario
* [Reaper — manual de usuario](https://www.reaper.fm/userguide.php)
* Libro: *The Sound Effects Bible* — Ric Viers
* Libro: *Designing Sound* — Andy Farnell (síntesis procedural)
* Comunidad: [r/GameAudio](https://www.reddit.com/r/GameAudio/)

## Autoevaluación
1. ¿Cuáles son las capas típicas de un SFX?
2. ¿Por qué los SFX 3D se entregan secos?
3. ¿Cuántas variaciones harías para los pasos del personaje? ¿Por qué?
4. ¿Cómo se graba un motor para usarlo en un juego?
5. ¿Qué significa una licencia CC-BY-NC en Freesound?
6. Describí el proceso de exportación por lotes en Reaper.

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. Transiente (ataque), cuerpo (peso), cola (resonancia o espacio) y sweetener (un detalle que da carácter).
2. Porque el motor agrega la espacialización y la reverb del lugar donde suenan; si vienen con reverb, se duplica y no se adapta al espacio.
3. Entre 8 y 12 por superficie, porque los pasos suenan cientos de veces y la repetición se nota enseguida; se combinan con variación de pitch y volumen.
4. Con varios micrófonos (escape, motor, interior) y a RPM estables por tramos (ralentí, medias, altas), además de aceleraciones y desaceleraciones; así se arman loops por rango de RPM para hacer crossfades.
5. Atribución obligatoria (hay que nombrar al autor) y **no comercial**: no se puede usar en un juego que se venda o se monetice.
6. Una región por sonido con su nombre, *File > Render* con la fuente en *Region render matrix* (o *All project regions*), nombre de archivo `$region`, formato WAV 48 kHz y la cola necesaria.

</details>
