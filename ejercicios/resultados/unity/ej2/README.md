# Resolución — Ejercicio 2: Fuentes 3D

[Ver consigna](../../../consignas/unity/ej2.md)

**Configuración de referencia:**

| Objeto | Spatial Blend | Rolloff | Min | Max | Otros |
|---|---|---|---|---|---|
| Agua | 1 | Logarithmic | 2 | 25 | Low Pass con curva: 22 kHz cerca → ~2 kHz a 25 m |
| Radio | 1 | Linear | 1 | 12 | — |
| Fogata | 1 | Custom | — | 15 | Meseta 100 % hasta 2 m, caída suave hasta 0 en 15 m |
| Máquina | 1 | Logarithmic | 3 | 30 | Spread 90° |

* Para la curva del low pass: agregar el componente **Audio Low Pass Filter** al mismo objeto; en el gráfico de *3D Sound Settings* aparece la curva **Low-Pass** para editar
* Los clips deben ser **mono** (o *Force To Mono*)
