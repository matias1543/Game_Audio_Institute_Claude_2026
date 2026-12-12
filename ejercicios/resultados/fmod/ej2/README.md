# Resolución — Ejercicio 2: Ambiente con Scatterer

[Ver consigna](../../../consignas/fmod/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Estructura del evento `event:/Amb/Swamp` (2D):**
* Pista 1: bed estéreo en loop (Loop Region en toda la duración)
* Pista 2: **Scatterer** con ranas e insectos: *Spawn Interval* 1–4 s, *Min/Max Distance* 5–25, *Volume Randomization* 4 dB, *Pitch Randomization* 2 st
* Pista 3: Scatterer con ramas/búho, intervalo 8–20 s
* Parámetro global `Hora` (labeled: Dia, Noche): automatiza el volumen del bed de noche vs. de día, y del Scatterer de búho (solo de noche) y pájaros (solo de día)
* Emisores fijos (`event:/Amb/Stream`, `event:/Amb/Generator`): eventos 3D con Spatializer; en Unity, **Studio Event Emitter** en cada objeto
* Cambiar la hora: `RuntimeManager.StudioSystem.setParameterByNameWithLabel("Hora", "Noche");`

**Nota:** el Scatterer posiciona sus sonidos en 3D alrededor del listener aunque el evento sea 2D, si se activa el spatializer interno del instrumento.

## Cómo se llega

1. Armá el bed en una pista
2. Agregá los Scatterers con sus parámetros
3. Creá los emisores 3D
4. Creá el parámetro global y automatizá

## Errores frecuentes

* Scatterer con intervalos regulares (se nota el patrón)
* Emisores 2D
* Parámetro local en lugar de global

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Bed | 2 |
| Scatterers configurados | 3 |
| Emisores 3D | 2 |
| Parámetro global Hora | 3 |
