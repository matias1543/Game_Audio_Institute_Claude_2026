# Resolución — Ejercicio 2: Escena binaural

[Ver consigna](../../../consignas/inmersivo/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Checklist (Unity + Steam Audio):**
* *Project Settings > Audio > Spatializer Plugin*: Steam Audio Spatializer
* En cada Audio Source: *Spatialize* activado + componente **Steam Audio Source** (HRTF, Occlusion: Raycast)
* Pared con **Steam Audio Geometry** + material acústico; exportar la escena (*Steam Audio > Export Active Scene*)
* Fuente cercana (< 1 m): activar near-field si el SDK lo permite y bajar el min distance
* Bed ambisonics: Audio Source 2D con el clip de 4 canales, marcado como **Ambisonic** en la importación, con el decodificador ambisonic de Steam Audio en *Project Settings > Audio > Ambisonic Decoder Plugin*

**Video:** grabar con la salida binaural (OBS) y explicar que se escucha con auriculares.

## Cómo se llega

1. Configurá el plugin de espacialización en el proyecto
2. Ubicá las 4 fuentes según lo pedido
3. Agregá la geometría y la pared para la oclusión
4. Agregá el bed ambisonics y grabá girando

## Errores frecuentes

* Clips estéreo en fuentes espacializadas
* Olvidar exportar la geometría
* Grabar el video sin la salida binaural

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 4 fuentes con HRTF | 3 |
| Oclusión funcionando | 3 |
| Bed ambisonics | 2 |
| Video binaural | 2 |
