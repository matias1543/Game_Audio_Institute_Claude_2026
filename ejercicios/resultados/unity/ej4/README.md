# Resolución — Ejercicio 4: Importación por plataforma

[Ver consigna](../../../consignas/unity/ej4.md)

**Tabla de referencia:**

| Clip | PC | Android | Justificación |
|---|---|---|---|
| SFX corto (0,5 s) | Decompress On Load, ADPCM | Decompress On Load, ADPCM, 22–32 kHz si es opaco | Latencia cero, CPU mínima |
| Ambiente 60 s | Compressed In Memory, Vorbis 60–70 % | Streaming, Vorbis 50 % | Largo pero sonando siempre |
| Música 2 min | Streaming, Vorbis 70 % | Streaming, Vorbis 50 %, Force To Mono opcional | Muy largo: streaming |

Los tamaños concretos dependen del material; lo importante es mostrar la diferencia **original vs. importado** (en el Inspector, *Imported size*) y que Vorbis reduce ≈ 8–12 veces el tamaño.
