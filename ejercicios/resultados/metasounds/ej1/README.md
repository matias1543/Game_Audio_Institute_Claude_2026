# Resolución — Ejercicio 1: Primer MetaSound

[Ver consigna](../../../consignas/metasounds/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Grafo:**
```
Input "Pasos" (Wave Asset:Array)
On Play → Random Get (Wave Asset) [No Repeats = 1] → Wave Player (Mono).Play
Random Float (-0.6, 0.6) en On Play → Wave Player.Pitch Shift
Random Float (0.8, 1.0) en On Play → Multiply (Audio by Float) con la salida del Wave Player
Wave Player.On Finished → Output On Finished
Multiply → Out Mono
```
* Cambiar el `Output Format` del Source a **Mono** para espacializar
* Asignar la atenuación de pasos en el MetaSound o en el Notify

## Cómo se llega

1. Armá el grafo de la teoría
2. Conectá On Finished a la salida
3. Probalo en el editor
4. Reemplazá el Sound Cue

## Errores frecuentes

* Sin On Finished (las voces quedan activas)
* Random con repetición

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Grafo correcto | 4 |
| On Finished conectado | 3 |
| Reemplazo funcionando | 3 |
