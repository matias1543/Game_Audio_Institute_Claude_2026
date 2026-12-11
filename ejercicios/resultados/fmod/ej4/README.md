# Resolución — Ejercicio 4: Música adaptativa en FMOD

[Ver consigna](../../../consignas/fmod/ej4.md)

Ver [`MusicaFMOD.cs`](MusicaFMOD.cs).

**En FMOD (evento `event:/Music/Bosque`):**
* Tempo marker 90 BPM 4/4
* Sección Exploración con **Loop Region**; Sección Combate con su Loop Region
* **Transition region** sobre la exploración con condición `Combate = Si`, quantización **Bar**, destino `Combate`, con **transition timeline** (puente de 2 compases)
* Transición de vuelta con condición `Combate = No`
* Capas: pistas con automatización de volumen sobre `Intensidad`
* Pista de stingers: instrumentos con condición `Stinger = 1/2/3` y **Trigger Behavior > Quantization: Beat**
