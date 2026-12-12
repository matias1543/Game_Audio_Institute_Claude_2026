# Resolución — Ejercicio 1: Conversión por plataforma

[Ver consigna](../../../consignas/optimizacion/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Tabla de referencia (Wwise *Conversion Settings*):**

| Asset | PC | Switch | Mobile |
|---|---|---|---|
| Música | Vorbis Q4, 48 kHz, streaming | Opus 96 kbps, streaming | Opus 64–96 kbps, streaming |
| Ambiente bed | Vorbis Q3, streaming | Opus 80 kbps, streaming | Opus 64 kbps, 32 kHz |
| Diálogo | Vorbis Q4, streaming + prefetch | Opus 64 kbps | Opus 48 kbps, 24–32 kHz |
| Disparo | ADPCM, en memoria | ADPCM | ADPCM, 32 kHz |
| UI | PCM o ADPCM | ADPCM | ADPCM 24 kHz |

Comparar el tamaño de los bancos generados por plataforma (*SoundBank Manager* / carpeta GeneratedSoundBanks). Las cifras de bitrate son puntos de partida a ajustar escuchando.

## Cómo se llega

1. Elegí 10 assets representativos de cada tipo
2. Definí la configuración por plataforma empezando por los valores de referencia
3. Aplicala en el middleware
4. Generá los bancos y anotá los tamaños

## Errores frecuentes

* La misma configuración en todas las plataformas
* Comprimir SFX cortos y frecuentes con un códec costoso
* No escuchar el resultado

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Tabla de 10 assets por plataforma | 4 |
| Configuración aplicada | 2 |
| Tamaños de bancos | 2 |
| Justificación | 2 |
