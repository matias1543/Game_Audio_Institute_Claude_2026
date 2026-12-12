# Resolución — Ejercicio 2: Contenedores

[Ver consigna](../../../consignas/wwise/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Configuración de referencia:**
* `Footsteps_Grass` (Random Container): Play Type *Random*, *Shuffle*, *Avoid repeating last 3*; Randomizer en Pitch −200 a +200 cents y Volume −2 a 0 dB
* Crear `Footsteps_Wood` y `Footsteps_Metal` igual
* `Footsteps` (Switch Container): Switch Group `Surface`, asignar cada Random Container a su valor; Default Switch `Grass`
* `Reload_Pistol` (Sequence Container): Play Mode *Continuous*, transición *Xfade (amp)* corta o *Trigger rate* según el timing; lista `mag_out`, `mag_in`, `slide`
* `Wind` (Blend Container): Blend Track con RTPC `WindStrength` (0–100); capas con crossfade: suave 0–40, medio 30–70, fuerte 60–100
* Evento `Play_Footstep` → Play `Footsteps`

**Error común:** poner el Randomizer en el Switch Container en lugar de en los hijos (funciona, pero no permite ajustar por superficie).

## Cómo se llega

1. Creá un Random Container y configurá el randomizer
2. Duplicalo para las otras superficies
3. Armá el Switch Container
4. Armá el Sequence y el Blend

## Errores frecuentes

* Switch sin valor por defecto
* Blend con huecos entre capas
* Sequence en modo Step

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Random Container | 3 |
| Switch Container | 3 |
| Sequence Container | 2 |
| Blend Container con RTPC | 2 |
