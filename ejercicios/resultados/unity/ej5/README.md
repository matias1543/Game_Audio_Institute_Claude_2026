# Resolución — Ejercicio 5: Pasos con animación

[Ver consigna](../../../consignas/unity/ej5.md)

Ver [`PasosAnimacion.cs`](PasosAnimacion.cs).

**Notas:**
* En los clips de Mixamo/Starter Assets importados, los eventos se agregan en la pestaña **Animation > Events** del modelo (no en la ventana Animation, porque el clip es de solo lectura)
* Si el Animator hace *blend* entre caminar y correr, ambos clips disparan eventos: usar `PasoConPeso` (función con parámetro `AnimationEvent`) para sonar solo el dominante
* Los Starter Assets ya traen un sistema de pasos (`OnFootstep`): se puede reemplazar por este
