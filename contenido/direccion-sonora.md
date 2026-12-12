# GA16 — Dirección sonora y profesión

> **Departamento:** Game Audio (en conjunto con Negocios e Industria) · **Profesor responsable:** Profesor de Sound Design (con el Profesor de Desarrollo Profesional) · **Clases:** 2 · **Correlativas:** GA13
>
> **Objetivos de aprendizaje**
> * Definir la visión sonora de un proyecto: identidad, pilares sonoros y referencias
> * Mantener la coherencia del audio entre disciplinas y a lo largo de la producción
> * Conocer los roles profesionales del audio para juegos y las formas de trabajo
> * Construir un reel con breakdowns y prepararse para pruebas y entrevistas
>
> **Conocimientos previos:** GA13
>
> **Invitados:** Game Director y Career Mentor

## Visión sonora

* La **dirección sonora** asegura que todo el audio (efectos, ambientes, música, voces, interfaz, mezcla) cuente **la misma experiencia** que el resto del juego
* Documentos de visión:
  * **Identidad sonora**: cómo suena este mundo y qué lo hace reconocible. Se define con **referencias** concretas y con ejemplos de lo que **sí** y lo que **no**
  * **Pilares sonoros**: 3 a 5 principios que guían decisiones. Ejemplos: "Todo lo mecánico suena viejo y gastado", "La música nunca tapa la información de combate", "El silencio anuncia el peligro"
  * **Guía de mezcla**: qué tiene prioridad en cada situación (GA13)
* Los pilares sirven para **decir que no**: un sonido excelente que contradice los pilares se cambia
* La visión se escribe en el [Audio Design Document](../plantillas/audio-design-document.md)

## El audio entre disciplinas

* El audio participa desde la preproducción: el game feel, la legibilidad del combate y la narrativa dependen de él
* Coordinación con:
  * **Game Design**: qué información tiene que dar el sonido (feedback, telegrafiado de ataques)
  * **Programación**: eventos, parámetros, presupuesto de memoria y CPU
  * **Arte y animación**: sincronía, materiales, escala de los objetos
  * **Narrativa**: voces, tono, momentos de silencio (ver la carrera de **Narrativa y Guion**)
  * **Producción**: asset list, estimación, hitos (GA02)
* **Revisiones de audio**: escuchar el juego completo con el equipo, con [plantilla de crítica](../plantillas/critica-sonora.md), y priorizar los cambios por impacto

## Roles y formas de trabajo

| Rol | Qué hace |
|---|---|
| **Sound Designer** | Diseña y produce efectos, ambientes y sonidos de interfaz |
| **Technical Sound Designer / Audio Implementer** | Implementa en el motor y el middleware, construye sistemas |
| **Audio Programmer** | Programa herramientas, sistemas y el motor de audio |
| **Composer** | Compone y produce la música, muchas veces también su versión adaptativa |
| **Dialogue / VO Designer** | Produce, edita e implementa el diálogo |
| **Audio Director / Audio Lead** | Define la visión sonora y coordina al equipo |

* En estudios chicos, una sola persona hace casi todo: conviene una **especialidad** y una **segunda habilidad**
* **Relación de dependencia**, **freelance** por proyecto y **proyecto propio**. En un contrato revisar: alcance (cantidad de assets, revisiones), plazos, pago, **créditos**, licencia o cesión de derechos de la música. Ante dudas legales, consultar con un profesional

## Portfolio y reel

* **Rediseños de sonido** (*sound replacement*): tomar un video de gameplay, quitarle el audio y hacerlo de cero. Es la pieza más pedida. Respetar los derechos del material original: usarlo solo como demostración y citar la fuente
* **Proyectos implementados**: mostrar el proyecto de Wwise o FMOD y el motor, no solo el resultado
* **Breakdowns**: video o texto explicando decisiones (capas, lógica, mezcla). Ver la [plantilla](../plantillas/breakdown-portfolio.md)
* **Game jams**: demuestran trabajo en equipo y entregas reales (Global Game Jam, Ludum Dare)
* **Certificaciones oficiales gratuitas** de Audiokinetic (Wwise) y cursos oficiales de FMOD
* Reel breve (2 a 3 minutos), lo mejor primero, adaptado al puesto

## Pruebas y entrevistas

* **Pruebas de audio**: rediseñar un video en un plazo, implementar un sistema en un proyecto dado, componer una pieza adaptativa
* Recomendaciones: respetar el plazo y el formato, mostrar criterio y explicar las decisiones
* En la entrevista: análisis del audio de los juegos del estudio, explicación de las piezas propias y de cómo se colaboró con otras disciplinas

## Ejemplos resueltos

### Ejemplo resuelto: pilar útil vs. inútil
* **Útil**: "El silencio anuncia el peligro" → decide: antes de una emboscada se apaga el ambiente; nada de música de tensión
* **Inútil**: "El audio tiene que ser de alta calidad" → todos lo aprobarían y no decide nada

### Ejemplo en un equipo
* Ante el pedido "agreguemos música épica en el jefe", la directora sonora responde con un pilar ("la música nunca tapa la información de juego") y una alternativa (una versión intensificada del motivo con espacio para los avisos)

### Contraejemplo
* Un contrato que dice "todo el audio del juego" sin cantidad de assets, rondas de corrección ni fechas

## Errores frecuentes

* Identidad sonora definida solo con adjetivos ("épico", "inmersivo"), sin referencias ni ejemplos
* Pilares que no sirven para decidir
* Reel largo, con lo mejor al final
* Rediseños sin breakdown: no se entiende qué hiciste vos
* Aceptar trabajos sin acordar créditos ni derechos de la música

## Actividades prácticas

* [Trabajos prácticos de GA16](../ejercicios/consignas/direccion/README.md) · [Resoluciones](../ejercicios/resultados/direccion/README.md) (modo examen: intentá primero)

## Criterios de evaluación

* Visión sonora con identidad, pilares útiles y referencias
* Reel breve, con breakdowns claros
* Comprensión de roles y formas de trabajo
* Escala de 1 a 10 según las [rúbricas](evaluacion.md)

## Bibliografía y material complementario

* Zdanowicz, G. y Bambrick, S. — *The Game Audio Strategy Guide* (2019)
* Bridgett, R. — *Leading with Sound: Proactive Sound Practices in Video Game Development* (2021)
* Stevens, R. y Raybould, D. — *Game Audio Implementation* (2015)
* Chion, M. — *La audiovisión*
* [Game Audio Network Guild (G.A.N.G.)](https://www.audiogang.org/)
* [GDC Vault — Audio](https://gdcvault.com/)

## Autoevaluación

1. ¿Qué diferencia hay entre identidad sonora y pilares sonoros?
2. Escribí un pilar sonoro útil para decidir y uno inútil.
3. ¿Qué información necesita Game Design del audio?
4. ¿Qué es un rediseño de sonido y por qué es la pieza más pedida?
5. Nombrá cuatro puntos para revisar en un contrato de audio.

<details>
<summary>Respuestas (abrir después de responder)</summary>

1. La **identidad** describe cómo suena el juego en general (materiales, emociones, referencias). Los **pilares** son pocas reglas concretas que permiten decidir si algo cumple esa identidad.
2. Útil: "lo mecánico suena viejo y gastado" (decide qué sonido elegir). Inútil: "el sonido tiene que ser inmersivo" (no decide nada).
3. Qué le comunica cada sonido al jugador, con cuánta anticipación (avisos), si se escucha en la mezcla real, y qué estados del juego tienen que sonar distinto.
4. Reemplazar todo el sonido de un video de gameplay con trabajo propio. Es lo más pedido porque muestra diseño, edición, sincronización y mezcla en un solo material comparable.
5. Alcance (cantidad de assets), plazos y rondas de corrección, propiedad intelectual y licencia de uso, forma y fechas de pago, créditos.

</details>
