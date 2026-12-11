# Resolución — Ejercicio 3: Pasos por superficie

[Ver consigna](../../../consignas/wwise/ej3.md)

Ver [`PasosWwise.cs`](PasosWwise.cs).

**Notas:** el Switch se envía **antes** de postear el evento y solo si cambió. El raycast empieza 0,5 m arriba del pie para no empezar dentro del piso. Alternativa sin tags: usar el **Physic Material** del collider o un componente `Superficie` en cada piso.
