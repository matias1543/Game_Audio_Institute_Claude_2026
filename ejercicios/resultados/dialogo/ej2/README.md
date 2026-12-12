# Resolución — Ejercicio 2: Grabación y edición

[Ver consigna](../../../consignas/dialogo/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Cadena de edición de referencia:** RX De-click → De-noise (adaptativo leve) → EQ HPF 80 Hz → De-esser → Compresor 3:1 suave → normalizar por loudness (ej. −20 LUFS por línea) con limitador −1 dBTP.

**Radio en Reaper:** EQ pasa banda 300 Hz–3 kHz, saturación, bitcrusher leve, compresión fuerte, ruido de estática de fondo y "clic" de PTT al inicio y al final.

**Comparación con el middleware:** el resultado puede ser igual, pero en el middleware la misma línea sirve **con y sin radio** (menos archivos, menos memoria, cambio en tiempo real).

## Cómo se llega

1. Grabá todas las líneas en la misma sesión y lugar
2. Aplicá la misma cadena de edición a todas
3. Normalizá por loudness y exportá con el `line_id`
4. Hacé la versión radio y comparala con la del middleware

## Errores frecuentes

* Niveles distintos entre líneas
* Nombres de archivo distintos a los IDs
* Procesar demasiado y perder inteligibilidad

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Grabación y limpieza | 3 |
| Niveles consistentes | 2 |
| Nombres con line_id | 2 |
| Versión radio y comparación | 3 |
