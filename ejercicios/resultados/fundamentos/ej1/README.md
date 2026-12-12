# Resolución — Ejercicio 1: Cálculos de acústica y dB

[Ver consigna](../../../consignas/fundamentos/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**1.** En campo libre el nivel baja 6 dB cada vez que se duplica la distancia:
* 2 m → 80 − 6 = **74 dB**
* 4 m → **68 dB**
* 16 m → 4 duplicaciones (1→2→4→8→16) → 80 − 24 = **56 dB**

**2.** λ = 343 / f
* 50 Hz → **6,86 m**
* 1 kHz → **0,343 m (34,3 cm)**
* 8 kHz → **0,043 m (4,3 cm)**

**3.** dB = 20 · log10(valor)
* 0,5 → **−6,02 dB**
* 0,25 → **−12,04 dB**
* 0,1 → **−20 dB**

**4.** Nyquist: 22.050 / 2 = **11.025 Hz**. Suficiente para sonidos graves u opacos, no para platillos o voces brillantes.

**5.** d = v · t = 343 × 3 = **1.029 m ≈ 1 km**. (La luz llega prácticamente instantánea.)

## Cómo se llega

1. Escribí la fórmula antes de reemplazar: −6 dB por duplicación, λ = v / f, dB = 20·log10(valor), Nyquist = sr / 2, d = v·t
2. Contá las duplicaciones de distancia (1→2→4→8→16 son 4)
3. Hacé las cuentas con calculadora y redondeá al final
4. Revisá que las unidades tengan sentido (una longitud de onda de 50 Hz mide metros, una de 8 kHz, centímetros)

## Errores frecuentes

* Restar 6 dB por cada metro en lugar de por cada duplicación
* Usar 10·log10 para amplitud (es para potencia)
* Olvidar dividir el sample rate por 2

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Distancias en dB | 2 |
| Longitudes de onda | 2 |
| Slider a dB | 2 |
| Nyquist | 2 |
| Distancia del trueno | 2 |
