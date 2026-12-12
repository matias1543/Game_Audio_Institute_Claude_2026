# Resolución — Ejercicio 2: Presupuesto y profiling

[Ver consigna](../../../consignas/optimizacion/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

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

### Respuesta de referencia

**Ejemplo de antes y después** (los valores son ilustrativos; los tuyos salen del Profiler):

| Medida | Presupuesto | Antes | Después | Qué se cambió |
|---|---|---|---|---|
| Voces físicas (pico) | 64 | 112 | 58 | Límite por grupo (impactos 6, pasos 8) y virtualización de ambientes lejanos |
| Memoria de audio | 120 MB | 185 MB | 104 MB | Música y diálogo en streaming; ambientes en Vorbis Q3 |
| CPU de audio | 5 % | 9 % | 4 % | 3 reverbs en buses en lugar de 20 por objeto |

## Cómo se llega

1. Definí el presupuesto antes de medir
2. Armá la escena de peor caso
3. Medí y encontrá qué excede
4. Ajustá de a una cosa y medí de nuevo

## Errores frecuentes

* Medir una escena tranquila
* Cambiar todo a la vez
* No guardar las capturas del antes

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Presupuesto definido | 2 |
| Escena de peor caso | 2 |
| Ajustes documentados | 3 |
| Antes y después medidos | 3 |
