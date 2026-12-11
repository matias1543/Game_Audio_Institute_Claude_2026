# Resolución — Ejercicio 1: Bed ambisonics

[Ver consigna](../../../consignas/inmersivo/ej1.md)

**Pasos en Reaper con IEM Plug-in Suite:**
1. Pista master con **4 canales** (o 16 para 3er orden)
2. Cada fuente mono en su pista (4 canales) con **IEM StereoEncoder** (Order 1): Azimuth / Elevation de cada fuente
3. En el master: **IEM BinauralDecoder** para escuchar con auriculares (desactivar al exportar)
4. Para rotar la escena: **IEM SceneRotator** antes del decoder
5. Exportar con el decoder desactivado: WAV de 4 canales, orden ACN, normalización SN3D (AmbiX)

**Criterio:** fuentes distribuidas en la esfera (alguna arriba: pájaros en los árboles; alguna abajo: agua) y loop sin cortes.
