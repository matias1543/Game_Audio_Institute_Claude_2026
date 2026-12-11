# Resolución — Ejercicio 2: Viento procedural

[Ver consigna](../../../consignas/metasounds/ej2.md)

**Grafo de referencia:**
```
Input Intensidad (Float 0–1)
White Noise → State Variable Filter (Band Pass)
   Cutoff = Map Range(Intensidad, 0..1 → 300..1800) + LFO(Rate = Map Range(Intensidad → 0.05..0.6 Hz), Amplitude 300)
   Resonance = 0.3
→ Multiply por Map Range(Intensidad → 0.1..0.8)
→ Mono to Stereo / Stereo Delay corto para ancho
→ Out Stereo
(sin On Finished: el viento suena siempre hasta que se detiene el componente)
```
**Blueprint:** en Event Tick del personaje: `Get Actor Location.Z` → `Map Range Clamped` (0..3000 → 0..1) → `Audio Component.Set Float Parameter("Intensidad")`. Suavizar con `FInterp To` para que no salte.
