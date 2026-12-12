# Resolución — Ejercicio 5: Medición de loudness

[Ver consigna](../../../consignas/fundamentos/ej5.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Cómo medir:** grabar el gameplay con la salida digital (OBS, captura de consola) sin procesamiento extra, cargarlo en Reaper con el *JS: Loudness Meter Peak/RMS/LUFS* o Youlean, y reproducir los 3 minutos completos.

**Conclusiones esperables:**
* Los juegos de consola/PC grandes suelen rondar entre −24 y −18 LUFS integrados
* Los juegos de mobile suelen estar más fuertes (≈ −18 a −14 LUFS) y con menos LRA
* Los indies tienen más dispersión
* El LRA es mayor en juegos narrativos/de acción que en casuales

La calidad de la entrega está en **comparar** y explicar las diferencias (plataforma, género, tipo de mezcla), no en un valor exacto.

### Respuesta de referencia

**Ejemplo de tabla y conclusiones** (los valores son ilustrativos: los tuyos salen de tu medición):

| Juego | Plataforma | Integrated | LRA | True Peak |
|---|---|---|---|---|
| Juego A (acción, consola) | PS5 | −22,8 LUFS | 14 LU | −1,4 dBTP |
| Juego B (indie narrativo) | PC | −25,1 LUFS | 17 LU | −3,0 dBTP |
| Juego C (casual) | Android | −16,2 LUFS | 6 LU | −0,6 dBTP |

> A y B están cerca de la referencia de consola/PC (−24 LUFS ± 2). C está 8 LU más fuerte y con mucho menos rango dinámico: en un celular se juega con ruido alrededor y por el parlante, así que se prioriza que todo se escuche. B tiene el mayor LRA porque alterna escenas de silencio con momentos musicales intensos.

## Cómo se llega

1. Grabá la salida digital sin procesamiento
2. Medí los 3 minutos completos con el mismo medidor
3. Anotá Integrated, LRA y True Peak en una tabla
4. Explicá las diferencias por plataforma y género

## Errores frecuentes

* Medir un video subido a una plataforma (ya está normalizado)
* Medir pocos segundos
* Conclusiones sin relación con los datos

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Medición correcta de los 3 juegos | 3 |
| Tabla con los 3 valores | 2 |
| Comparación con la referencia | 2 |
| Conclusiones argumentadas | 3 |
