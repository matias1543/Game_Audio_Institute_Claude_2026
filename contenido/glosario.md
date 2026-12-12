# Glosario

| Término | Definición |
|---|---|
| **ADPCM** | Formato de compresión simple (≈ 4:1) con muy poco costo de CPU. Muy usado para SFX cortos |
| **ADSR** | Envolvente de Attack, Decay, Sustain, Release |
| **Ambisonics** | Formato que representa el campo sonoro como una esfera, independiente de los parlantes |
| **AmbiX** | Convención de ambisonics (orden ACN, normalización SN3D) más usada hoy |
| **Asset list** | Planilla con todos los sonidos que necesita el juego y su estado |
| **Atenuación** | Reducción del volumen (y otros parámetros) con la distancia |
| **Audio Listener** | "Oídos" del juego; normalmente en la cámara |
| **Audio Source / Emisor** | Objeto del mundo que produce sonido |
| **Aux bus / Send** | Bus de retorno para efectos compartidos (reverb) |
| **Bank / SoundBank** | Paquete de datos de audio que carga el juego (Wwise: SoundBank; FMOD: Bank) |
| **Bark** | Línea de voz corta y reactiva disparada por el sistema |
| **Bed** | Capa base continua de un ambiente |
| **Blend Container** | Contenedor de Wwise que mezcla hijos según un RTPC |
| **Blueprint** | Sistema de programación visual de Unreal |
| **BPM** | Pulsos por minuto: medida del tempo (GA03) |
| **Bus** | Canal de mezcla que agrupa sonidos |
| **Callback** | Aviso del motor de audio al juego (pulso, marcador, fin) |
| **Closed captions** | Subtítulos que además describen sonidos relevantes |
| **Compás (métrica)** | Agrupación regular de pulsos, como 4/4 o 3/4 (GA03) |
| **Concurrency** | Reglas de cuántas instancias de un sonido pueden sonar a la vez (Unreal) |
| **Contenedor** | Objeto de middleware que organiza y elige sonidos (Random, Sequence, Switch, Blend) |
| **Cooldown** | Tiempo mínimo entre dos disparos del mismo sonido |
| **Cuantización** | Alinear un evento musical a la grilla rítmica (pulso, compás) |
| **dBFS** | Decibeles relativos a escala digital completa (0 dBFS = máximo) |
| **Diegético** | Sonido que existe en el mundo del juego |
| **Dominante** | Acorde del quinto grado; genera tensión que pide resolver en la tónica (GA03) |
| **Doppler** | Cambio de altura por el movimiento relativo entre fuente y oyente |
| **dspTime** | Reloj del motor de audio de Unity, preciso a nivel de muestra |
| **Ducking** | Bajar un grupo de sonidos cuando suena otro |
| **Evento** | Lo que el juego llama para que algo suene (Wwise/FMOD) |
| **Extradiegético** | Sonido que solo escucha el jugador (música de fondo, UI) |
| **Foley** | Sonidos de acciones grabados en sincronía (pasos, ropa, objetos) |
| **Game Sync** | En Wwise: RTPC, Switch, State y Trigger |
| **Gizmo** | Dibujo de ayuda en el editor de Unity |
| **HDR Audio** | Sistema de Wwise que maneja una ventana de rango dinámico en tiempo real |
| **Head-locked** | Sonido que se mueve con la cabeza del jugador (VR) |
| **Horizontal (resecuenciación)** | Música que cambia de segmento según el juego |
| **HRTF** | Función de transferencia de la cabeza: base del audio binaural |
| **Identidad sonora** | Cómo suena un juego y qué lo hace reconocible (GA16) |
| **Instancia** | Cada reproducción concreta de un evento |
| **Leitmotiv** | Motivo musical asociado a un personaje, lugar o idea, que reaparece transformado (GA03) |
| **LFO** | Oscilador de baja frecuencia usado para modular parámetros |
| **Loop region** | En FMOD, zona de la línea de tiempo que se repite |
| **LUFS / LKFS** | Unidad de loudness (sonoridad percibida) |
| **MetaSound** | Sistema de audio procedural de Unreal Engine 5 |
| **Middleware** | Software entre el DAW y el motor para diseñar el comportamiento del sonido (Wwise, FMOD) |
| **Mixer snapshot** | Estado guardado de una mezcla al que se puede transicionar |
| **Modo** | Escala que empieza en otro grado del mismo conjunto de notas: dórico, frigio, lidio... (GA03) |
| **Motivo** | La idea musical más chica que se reconoce (GA03) |
| **Nyquist** | La frecuencia máxima representable es la mitad del sample rate |
| **Obstrucción** | Obstáculo en el camino directo; el sonido llega rodeándolo |
| **Oclusión** | El sonido está completamente detrás de un obstáculo |
| **One-shot** | Sonido que se reproduce una vez, sin loop |
| **Parámetro** | Valor que el juego envía a FMOD (equivalente al RTPC de Wwise) |
| **Pentatónica** | Escala de cinco notas sin semitonos; muy consonante (GA03) |
| **Pilares sonoros** | Principios que guían las decisiones sonoras de un proyecto (GA16) |
| **Placeholder** | Sonido temporal para probar mientras se produce el definitivo |
| **Pool** | Conjunto fijo de recursos reutilizables (fuentes de audio) |
| **Portal** | En Wwise Spatial Audio, abertura entre habitaciones |
| **Prefetch** | Cargar el comienzo de un archivo de streaming en memoria para evitar latencia |
| **Programmer Instrument** | Instrumento de FMOD que el código llena con un sonido en tiempo de ejecución |
| **Quartz** | Sistema de reloj musical cuantizado de Unreal |
| **Random Container** | Contenedor que elige un hijo al azar |
| **Reel** | Video breve con los mejores trabajos de un profesional de audio (GA16) |
| **Remezcla vertical** | Música en capas que se suman o quitan según el juego |
| **Room** | En Wwise Spatial Audio, una habitación con su propia reverb |
| **RT60** | Tiempo que tarda una reverb en caer 60 dB |
| **RTPC** | Real-Time Parameter Control: valor continuo enviado a Wwise |
| **Scatterer** | Instrumento de FMOD que dispara sonidos al azar en tiempo y espacio |
| **ScriptableObject** | Asset de datos en Unity |
| **Sidechain** | Usar una señal para controlar un efecto en otra (compresión de la música con la voz) |
| **Snapshot** | Estado de mezcla que se activa en ciertas situaciones |
| **Spatial Blend** | En Unity, cuánto se espacializa una fuente (0 = 2D, 1 = 3D) |
| **Spread** | Ancho percibido de una fuente 3D |
| **State** | Valor discreto global en Wwise |
| **Stealing** | Política para elegir qué instancia cortar cuando se supera el máximo |
| **Stem** | Pista exportada por separado (capa de música, grupo de mezcla) |
| **Stinger** | Frase musical corta superpuesta para marcar un evento |
| **Streaming** | Leer el audio del disco mientras suena |
| **Submix** | Bus de mezcla en Unreal |
| **Switch** | Valor discreto por objeto en Wwise |
| **Transdiegético** | Sonido que cruza entre diegético y extradiegético |
| **Transition marker / region** | En FMOD, marcador que salta a otra parte de la línea de tiempo según una condición |
| **Trigger** | Volumen invisible que detecta entradas, o señal de evento en Wwise/MetaSounds |
| **True peak (dBTP)** | Estimación del pico real tras la conversión D/A |
| **Tónica** | Nota o acorde de reposo de una tonalidad (GA03) |
| **UCS** | Universal Category System: estándar de nombres y categorías para librerías de sonido |
| **VCA** | Control de volumen de grupos sin afectar el ruteo (FMOD) |
| **Virtual voice** | Sonido inaudible que no consume CPU pero sigue "vivo" |
| **Vorbis** | Códec con pérdida muy usado para música y ambientes |
| **WAAPI** | Wwise Authoring API: automatización de Wwise con scripts |
| **Work Unit** | Archivo en que Wwise guarda partes del proyecto |
| **World-locked** | Sonido fijo en el mundo aunque la cabeza gire (VR) |
