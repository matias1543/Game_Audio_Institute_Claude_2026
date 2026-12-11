# Resolución — Ejercicio 4: Audio desde C++

[Ver consigna](../../../consignas/metasounds/ej4.md)

Ver [`Puerta.h`](Puerta.h) y [`Puerta.cpp`](Puerta.cpp).

**MetaSound `MS_Puerta`:** inputs `Velocidad` (Float) y `Cerrar` (Trigger).
* Chirrido: Wave Player con Pitch Shift = Map Range(Velocidad → −3..+4 st) y duración/playback rate según Velocidad
* `Cerrar` → Trigger Delay (según Velocidad) → Wave Player del golpe del marco

**Interacción con `E`:** en el personaje, `Line Trace` hacia adelante → Cast a `Puerta` → `Alternar(0.5)`. En el `.Build.cs`: `"Engine"` alcanza para este ejemplo (`UAudioComponent` está en Engine).
