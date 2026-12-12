# Resolución — Ejercicio 1: Bed ambisonics

[Ver consigna](../../../consignas/inmersivo/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Pasos en Reaper con IEM Plug-in Suite:**
1. Pista master con **4 canales** (o 16 para 3er orden)
2. Cada fuente mono en su pista (4 canales) con **IEM StereoEncoder** (Order 1): Azimuth / Elevation de cada fuente
3. En el master: **IEM BinauralDecoder** para escuchar con auriculares (desactivar al exportar)
4. Para rotar la escena: **IEM SceneRotator** antes del decoder
5. Exportar con el decoder desactivado: WAV de 4 canales, orden ACN, normalización SN3D (AmbiX)

**Criterio:** fuentes distribuidas en la esfera (alguna arriba: pájaros en los árboles; alguna abajo: agua) y loop sin cortes.

### Respuesta de referencia

**Ejemplo de ubicación de fuentes:**

| Fuente | Azimut | Elevación | Por qué |
|---|---|---|---|
| Pájaro carpintero | 60° | +45° | En un árbol, arriba a la izquierda |
| Pájaros pequeños | −120° | +35° | Copas detrás a la derecha |
| Arroyo | 150° | −20° | Abajo y detrás |
| Viento en hojas | 0° | +30° | Cubre el frente; con mucho ancho |
| Insectos | −45° | −10° | Cerca del suelo |
| Rama que cruje | 100° | +10° | Punto aislado que se repite poco |

(En el encoder de IEM el azimut positivo es hacia la izquierda.)

## Cómo se llega

1. Armá el master de 4 canales
2. Ubicá cada fuente con el encoder (azimut y elevación)
3. Escuchá con el decodificador binaural y rotá la escena
4. Exportá sin el decodificador

## Errores frecuentes

* Exportar con el decodificador binaural activado
* Todas las fuentes en el plano horizontal
* Formato equivocado (FuMa en lugar de AmbiX)

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 6 fuentes en la esfera | 3 |
| Escucha binaural y rotación | 2 |
| Exportación AmbiX de 4 canales | 3 |
| Loop sin cortes | 2 |
