# Resolución — Ejercicio 5: Kit de UI

[Ver consigna](../../../consignas/produccion/ej5.md)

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
