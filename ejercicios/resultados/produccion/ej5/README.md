# Resolución — Ejercicio 5: Kit de UI

[Ver consigna](../../../consignas/produccion/ej5.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Familia retro-futurista de referencia:** base de onda cuadrada/pulso con filtro LP, bitcrusher suave (12 bit), reverb de placa corta.

| Sonido | Gesto |
|---|---|
| Navegar | Tick muy corto (20 ms), tono medio |
| Confirmar | Dos notas ascendentes (5ª) |
| Cancelar | Dos notas descendentes |
| Error | Nota grave repetida 2 veces |
| Abrir/Cerrar menú | Barrido de filtro ascendente/descendente |
| Comprar | Arpegio + sonido de "moneda" procesado |
| Subir de nivel | Arpegio mayor largo con cola |

**Render:** una región por sonido, *Region Render Matrix*, `ui_$region`.

## Cómo se llega

1. Definí la base de la familia (timbre y procesamiento)
2. Diseñá confirmar y cancelar como opuestos
3. Agregá el resto variando ritmo y pitch
4. Exportá con Region Render Matrix

## Errores frecuentes

* Sonidos de interfaz largos
* Confirmar y cancelar indistinguibles
* Volúmenes desparejos

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 8 sonidos | 3 |
| Familia coherente retro-futurista | 3 |
| Gestos que comunican la función | 2 |
| Exportación por lotes | 2 |
