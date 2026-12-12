# Ejercicio 3: Sistema de barks en Unity

Programar un `BarkManager` en Unity que:
* Reciba pedidos de bark por **categoría** (`Alerta`, `Busqueda`, `Combate`)
* No repita la última línea de cada categoría
* Tenga **cooldown** por categoría (ej. 4 s)
* Respete **prioridad**: una línea de historia interrumpe un bark, un bark no interrumpe una línea de historia
* Muestre el **subtítulo** con el nombre del personaje mientras suena

**Ruta sin código:** este ejercicio también se puede resolver sin programar, con Visual Scripting de Unity o la lógica del middleware. La [resolución](../../resultados/dialogo/ej3/README.md#ruta-sin-código) explica cómo (miralo después de intentarlo).

---

**Entrega:** en tu carpeta `entregas/<tu-nombre>/dialogo/ej3/`, con un `README.md` breve (qué hiciste, decisiones y por qué), los archivos de audio o el link al proyecto y al video (ver [cómo entregar](../../../ENTREGAS.md)).
**Criterios de evaluación:** los de la materia y las [rúbricas](../../../contenido/evaluacion.md). Se escucha en contexto y fuera de contexto; el código se revisa en modo Code Review.
**Resolución de referencia:** [ver](../../resultados/dialogo/ej3/README.md). Modo examen: intentalo antes.
