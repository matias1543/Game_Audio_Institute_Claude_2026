# Resolución — Ejercicio 4: Mixer y opciones

[Ver consigna](../../../consignas/programacion/ej4.md)

Ver [`OpcionesAudio.cs`](OpcionesAudio.cs).

**Configuración del mixer:**
* Grupos `Music`, `SFX`, `Ambience`, `UI` hijos de `Master`
* Clic derecho en *Volume* de cada grupo > *Expose to script*; renombrar en *Exposed Parameters* (`VolMusic`, etc.)
* Snapshot `Pausa`: Music −8 dB, Lowpass Simple en Music y SFX a ~800 Hz

**Notas:** el mínimo del slider es 0,0001 (= −80 dB) para evitar `log10(0)`. `PlayerPrefs` recuerda los valores.
