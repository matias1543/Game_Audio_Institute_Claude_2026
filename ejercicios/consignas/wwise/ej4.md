# Ejercicio 4: RTPC y States

* Crear el RTPC `PlayerHealth` (0–100) que:
  * Baje un low pass sobre el bus `SFX` cuando la vida es menor a 30
  * Active un latido de corazón (loop) cuyo volumen suba al bajar la vida
* Crear el State Group `GameState` con `Exploration`, `Combat` y `Pause`
* En `Pause`, bajar el bus de SFX 12 dB y aplicar low pass

Controlar la vida con teclas para probar. Entregar video.

**Ruta sin código:** este ejercicio también se puede resolver sin programar, con Visual Scripting de Unity o la lógica del middleware. La [resolución](../../resultados/wwise/ej4/README.md#ruta-sin-código) explica cómo (miralo después de intentarlo).

---

**Entrega:** en tu carpeta `entregas/<tu-nombre>/wwise/ej4/`, con un `README.md` breve (qué hiciste, decisiones y por qué), los archivos de audio o el link al proyecto y al video (ver [cómo entregar](../../../ENTREGAS.md)).
**Criterios de evaluación:** los de la materia y las [rúbricas](../../../contenido/evaluacion.md). Se escucha en contexto y fuera de contexto; el código se revisa en modo Code Review.
**Resolución de referencia:** [ver](../../resultados/wwise/ej4/README.md). Modo examen: intentalo antes.
