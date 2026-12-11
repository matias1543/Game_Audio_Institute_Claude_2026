# Resolución — Ejercicio 5: Oclusión y espacialización

[Ver consigna](../../../consignas/metasounds/ej5.md)

**Pasos:**
* Atenuación de la radio: *Enable Occlusion* activado, *Occlusion Low Pass Filter Frequency* ~ 800 Hz, *Occlusion Volume Attenuation* 0,4, *Occlusion Interpolation Time* 0,2 s
* Steam Audio: activar el plugin, *Project Settings > Platforms > Windows > Audio > Spatialization Plugin = Steam Audio*, en la atenuación *Spatialization Method = Binaural*
* Ambisonics: importar el archivo de 4 canales (AmbiX) → Unreal lo detecta como **Soundfield**; reproducirlo 2D, rota con el listener
* Reverb de convolución: Submix `SM_Pasillo` con efecto **Convolution Reverb** (importar IR como *Impulse Response*), envío desde una Audio Gameplay Volume en el pasillo

**Diferencias esperables (HRTF vs. Panning):** con HRTF se perciben arriba/atrás y la fuente cercana se siente "dentro de la cabeza"; con panning todo queda en el eje izquierda-derecha.
