# Resolución — Ejercicio 1: Tempo y grilla

[Ver consigna](../../../consignas/lenguaje/ej1.md)

## Respuestas

Fórmula: **duración del compás (s) = pulsos por compás × 60 / BPM**

| Caso | Cálculo | Resultado |
|---|---|---|
| 4/4 a 120 BPM | 4 × 60 / 120 | **2 s** |
| 4/4 a 90 BPM | 4 × 60 / 90 | **2,667 s** |
| 3/4 a 140 BPM | 3 × 60 / 140 | **1,286 s** |
| 6/8 a 100 BPM (pulso de negra con puntillo) | 2 pulsos × 60 / 100 | **1,2 s** |

2. 8 compases × 2 s = **16 s**
3. 2 s × 48.000 muestras/s = **96.000 muestras**. Por eso los stems tienen que cortarse con precisión de muestra: un error de unas pocas muestras se acumula en cada repetición del loop
4. **Peor caso: casi 2,667 s** (si el combate empieza justo después del inicio de un compás). Para entrar a un combate puede sentirse tarde. Alternativas: cuantizar al **pulso** (0,667 s) con una transición corta, usar un **stinger** inmediato que tape la espera, o tener la capa de combate ya sonando en silencio y subirla (remezcla vertical)

## Errores frecuentes
* Usar 3 pulsos para el 6/8 con pulso de negra con puntillo (son 2)
* Olvidar que el peor caso de la cuantización es casi un compás entero
