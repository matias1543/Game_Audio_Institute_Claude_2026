# Resolución — Ejercicio 1: Conversión por plataforma

[Ver consigna](../../../consignas/optimizacion/ej1.md)

**Tabla de referencia (Wwise *Conversion Settings*):**

| Asset | PC | Switch | Mobile |
|---|---|---|---|
| Música | Vorbis Q4, 48 kHz, streaming | Opus 96 kbps, streaming | Opus 64–96 kbps, streaming |
| Ambiente bed | Vorbis Q3, streaming | Opus 80 kbps, streaming | Opus 64 kbps, 32 kHz |
| Diálogo | Vorbis Q4, streaming + prefetch | Opus 64 kbps | Opus 48 kbps, 24–32 kHz |
| Disparo | ADPCM, en memoria | ADPCM | ADPCM, 32 kHz |
| UI | PCM o ADPCM | ADPCM | ADPCM 24 kHz |

Comparar el tamaño de los bancos generados por plataforma (*SoundBank Manager* / carpeta GeneratedSoundBanks). Las cifras de bitrate son puntos de partida a ajustar escuchando.
