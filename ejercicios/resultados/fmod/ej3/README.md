# Resolución — Ejercicio 3: Motor con parámetro

[Ver consigna](../../../consignas/fmod/ej3.md)

Ver [`MotorFMOD.cs`](MotorFMOD.cs).

**En FMOD:** evento 3D, parámetro local `RPM` (0–8000, *Seek speed* ~4000/s para suavizar). Tres pistas: `idle` (vol. 0 dB hasta 1500, fade a −∞ en 2500), `mid` (entra 1500–2500, sale 5000–6000), `high` (entra 5000–6000). Automatización de **pitch** en cada pista para que el loop acompañe las RPM dentro de su rango. `setParameterByID` es más eficiente que por nombre en `Update`.
