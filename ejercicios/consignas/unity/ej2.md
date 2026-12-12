# Ejercicio 2: Fuentes 3D

En la escena `TestAudio`:

* Agregar un **Audio Source 3D** con loop en cada uno de los 4 objetos
* Cada fuente con distinta atenuación:
  * Agua: Logarithmic, min 2, max 25
  * Radio: Linear, min 1, max 12
  * Fogata: Custom (dibujar la curva)
  * Máquina: Logarithmic con Spread 90°
* Agregar a la fuente de agua un **Audio Low Pass Filter** controlado por la curva de *3D Sound Settings* para que se oscurezca con la distancia

Grabar un video de 1 minuto caminando entre las fuentes.

---

**Entrega:** en tu carpeta `entregas/<tu-nombre>/unity/ej2/`, con un `README.md` breve (qué hiciste, decisiones y por qué), los archivos de audio o el link al proyecto y al video (ver [cómo entregar](../../../ENTREGAS.md)).
**Criterios de evaluación:** los de la materia y las [rúbricas](../../../contenido/evaluacion.md). Se escucha en contexto y fuera de contexto; el código se revisa en modo Code Review.
**Resolución de referencia:** [ver](../../resultados/unity/ej2/README.md). Modo examen: intentalo antes.
