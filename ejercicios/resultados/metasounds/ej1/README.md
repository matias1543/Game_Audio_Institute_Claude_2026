# Resolución — Ejercicio 1: Primer MetaSound

[Ver consigna](../../../consignas/metasounds/ej1.md)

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
