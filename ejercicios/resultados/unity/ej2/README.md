# Resolución — Ejercicio 2: Fuentes 3D

[Ver consigna](../../../consignas/unity/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Configuración de referencia:**

| Objeto | Spatial Blend | Rolloff | Min | Max | Otros |
|---|---|---|---|---|---|
| Agua | 1 | Logarithmic | 2 | 25 | Low Pass con curva: 22 kHz cerca → ~2 kHz a 25 m |
| Radio | 1 | Linear | 1 | 12 | — |
| Fogata | 1 | Custom | — | 15 | Meseta 100 % hasta 2 m, caída suave hasta 0 en 15 m |
| Máquina | 1 | Logarithmic | 3 | 30 | Spread 90° |

* Para la curva del low pass: agregar el componente **Audio Low Pass Filter** al mismo objeto; en el gráfico de *3D Sound Settings* aparece la curva **Low-Pass** para editar
* Los clips deben ser **mono** (o *Force To Mono*)

## Cómo se llega

1. Configurá una fuente y probala caminando
2. Copiá la configuración y ajustá cada una
3. Dibujá la curva custom de la fogata
4. Agregá el low pass al agua y su curva

## Errores frecuentes

* Clips estéreo en fuentes 3D
* Spatial Blend en 0
* Curvas con saltos bruscos

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 4 fuentes 3D con su atenuación | 4 |
| Curva custom | 2 |
| Low pass por distancia | 2 |
| Video | 2 |
