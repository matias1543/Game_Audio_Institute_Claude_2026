# Resolución — Ejercicio 4: Importación por plataforma

[Ver consigna](../../../consignas/unity/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Tabla de referencia:**

| Clip | PC | Android | Justificación |
|---|---|---|---|
| SFX corto (0,5 s) | Decompress On Load, ADPCM | Decompress On Load, ADPCM, 22–32 kHz si es opaco | Latencia cero, CPU mínima |
| Ambiente 60 s | Compressed In Memory, Vorbis 60–70 % | Streaming, Vorbis 50 % | Largo pero sonando siempre |
| Música 2 min | Streaming, Vorbis 70 % | Streaming, Vorbis 50 %, Force To Mono opcional | Muy largo: streaming |

Los tamaños concretos dependen del material; lo importante es mostrar la diferencia **original vs. importado** (en el Inspector, *Imported size*) y que Vorbis reduce ≈ 8–12 veces el tamaño.

### Respuesta de referencia

**Cuentas de referencia** (PCM de 16 bit, que es como Unity guarda el original importado):

| Clip | Formato | Tamaño original (PCM) | Importado aproximado |
|---|---|---|---|
| SFX 0,5 s mono 48 kHz | ADPCM | 0,5 × 48.000 × 2 bytes = **48 KB** | ≈ 14 KB (ADPCM ≈ 3,5 veces menos) |
| Ambiente 60 s estéreo 48 kHz | Vorbis 60 % | 60 × 48.000 × 2 canales × 2 bytes = **11,5 MB** | ≈ 1 a 1,5 MB |
| Música 120 s estéreo 48 kHz | Vorbis 70 % | **23 MB** | ≈ 2 a 3 MB |

Los tamaños de Vorbis dependen del material: el Inspector muestra el valor real en *Imported size*.

## Cómo se llega

1. Importá los 3 clips
2. Configurá PC y Android con *override* por plataforma
3. Anotá tamaño original e importado
4. Justificá cada decisión

## Errores frecuentes

* Música en Decompress On Load
* La misma configuración en las dos plataformas
* No anotar el tamaño importado

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Configuración por plataforma | 4 |
| Tabla de tamaños | 3 |
| Justificación | 3 |
