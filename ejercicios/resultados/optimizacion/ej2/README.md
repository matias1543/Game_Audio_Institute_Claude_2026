# Resolución — Ejercicio 2: Presupuesto y profiling

[Ver consigna](../../../consignas/optimizacion/ej2.md)

**Presupuesto de ejemplo (PC de gama media):**
* Voces físicas máx.: 64
* Memoria de audio: 120 MB
* CPU de audio: < 5 % de un núcleo

**Ajustes típicos para cumplirlo:**
* Límite por grupo: impactos 6, pasos de enemigos 8, disparos enemigos 10
* Virtualizar ambientes lejanos (*Virtual voice behavior: Send to virtual voice*)
* Reverbs en 2–3 buses auxiliares en vez de efectos por objeto
* Bajar la calidad de Vorbis en ambientes
* Streaming de música y diálogo

Entregar capturas del Profiler/Performance Monitor con picos antes y después.
