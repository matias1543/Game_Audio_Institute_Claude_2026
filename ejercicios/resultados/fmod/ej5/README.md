# Resolución — Ejercicio 5: Mezcla y VCAs

[Ver consigna](../../../consignas/fmod/ej5.md)

Ver [`MezclaFMOD.cs`](MezclaFMOD.cs).

**En FMOD:**
* Mixer: grupos `Music`, `SFX`, `Ambience`, `UI`, `Voice`; *return* `Reverb` con *FMOD Reverb*
* VCAs: clic derecho en el panel VCA > *New VCA*; asignar los buses
* Snapshot `Underwater` (Overriding): Lowpass en SFX y Ambience a ~600 Hz, send a Reverb +6 dB
* Sidechain: en `Music`, efecto **Compressor** con sidechain; en `Voice`, efecto **Sidechain** que lo alimenta (ratio 3:1, threshold según el nivel de las voces)
* Trigger de agua en Unity: llamar a `EntrarAgua()` / `SalirAgua()` desde `OnTriggerEnter/Exit`
