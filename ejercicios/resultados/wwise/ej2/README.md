# Resolución — Ejercicio 2: Contenedores

[Ver consigna](../../../consignas/wwise/ej2.md)

**Configuración de referencia:**
* `Footsteps_Grass` (Random Container): Play Type *Random*, *Shuffle*, *Avoid repeating last 3*; Randomizer en Pitch −200 a +200 cents y Volume −2 a 0 dB
* Crear `Footsteps_Wood` y `Footsteps_Metal` igual
* `Footsteps` (Switch Container): Switch Group `Surface`, asignar cada Random Container a su valor; Default Switch `Grass`
* `Reload_Pistol` (Sequence Container): Play Mode *Continuous*, transición *Xfade (amp)* corta o *Trigger rate* según el timing; lista `mag_out`, `mag_in`, `slide`
* `Wind` (Blend Container): Blend Track con RTPC `WindStrength` (0–100); capas con crossfade: suave 0–40, medio 30–70, fuerte 60–100
* Evento `Play_Footstep` → Play `Footsteps`

**Error común:** poner el Randomizer en el Switch Container en lugar de en los hijos (funciona, pero no permite ajustar por superficie).
