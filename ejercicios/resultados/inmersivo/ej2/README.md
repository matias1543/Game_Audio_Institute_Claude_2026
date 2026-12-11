# Resolución — Ejercicio 2: Escena binaural

[Ver consigna](../../../consignas/inmersivo/ej2.md)

**Checklist (Unity + Steam Audio):**
* *Project Settings > Audio > Spatializer Plugin*: Steam Audio Spatializer
* En cada Audio Source: *Spatialize* activado + componente **Steam Audio Source** (HRTF, Occlusion: Raycast)
* Pared con **Steam Audio Geometry** + material acústico; exportar la escena (*Steam Audio > Export Active Scene*)
* Fuente cercana (< 1 m): activar near-field si el SDK lo permite y bajar el min distance
* Bed ambisonics: Audio Source 2D con el clip de 4 canales, marcado como **Ambisonic** en la importación, con el decodificador ambisonic de Steam Audio en *Project Settings > Audio > Ambisonic Decoder Plugin*

**Video:** grabar con la salida binaural (OBS) y explicar que se escucha con auriculares.
