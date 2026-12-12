# Resolución — Ejercicio 5: Oclusión y espacialización

[Ver consigna](../../../consignas/metasounds/ej5.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Pasos:**
* Atenuación de la radio: *Enable Occlusion* activado, *Occlusion Low Pass Filter Frequency* ~ 800 Hz, *Occlusion Volume Attenuation* 0,4, *Occlusion Interpolation Time* 0,2 s
* Steam Audio: activar el plugin, *Project Settings > Platforms > Windows > Audio > Spatialization Plugin = Steam Audio*, en la atenuación *Spatialization Method = Binaural*
* Ambisonics: importar el archivo de 4 canales (AmbiX) → Unreal lo detecta como **Soundfield**; reproducirlo 2D, rota con el listener
* Reverb de convolución: Submix `SM_Pasillo` con efecto **Convolution Reverb** (importar IR como *Impulse Response*), envío desde una Audio Gameplay Volume en el pasillo

**Diferencias esperables (HRTF vs. Panning):** con HRTF se perciben arriba/atrás y la fuente cercana se siente "dentro de la cabeza"; con panning todo queda en el eje izquierda-derecha.

## Cómo se llega

1. Configurá la oclusión y probala
2. Activá Steam Audio y compará con panning
3. Agregá la convolución en el pasillo
4. Escribí las diferencias percibidas

## Errores frecuentes

* Comparar con parlantes
* IR de mala calidad o con ruido
* Diferencias sin ejemplos

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Oclusión | 2 |
| HRTF vs. panning comparado | 3 |
| Convolución | 3 |
| Documento de diferencias | 2 |
