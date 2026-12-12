# Resolución — Ejercicio 4: Loop para un nivel

[Ver consigna](../../../consignas/lenguaje/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Qué se evalúa
Ver la [rúbrica de música](../../../../contenido/evaluacion.md#rúbrica-de-música). En particular:
* Unión invisible entre el final y el principio (la última nota prepara la primera, las colas de reverb se incluyen al principio)
* Duración exacta y coherente con el tempo (por ejemplo, 16 compases de 4/4 a 96 BPM = 40 s)
* Densidad adecuada: el registro medio no está saturado

### Técnicas para el punto de unión
* Exportar con la cola de reverb del final mezclada al principio (o exportar el loop dos veces seguidas y recortar el del medio)
* Evitar una cadencia perfecta al final del loop; terminar en una dominante o en una suspensión que pide volver
* Revisar la fase y los clics en el punto de corte con un fade de pocas muestras

### Respuesta de referencia

**Ejemplo de entrega:**
* 16 compases de 4/4 a 96 BPM → 16 × 4 × 60 / 96 = **40 s** exactos (1.920.000 muestras a 48 kHz)
* Armonía: Dm – Bb – F – C (cada acorde 2 compases, dos vueltas); termina en C (dominante relativa) que pide volver a Dm
* Instrumentos: pad grave, arpa en registro agudo, flauta con la melodía solo en los compases 5–12; el registro medio queda casi libre
* Unión: la cola de reverb de los últimos compases se exportó y se mezcló en los primeros 2 s
* **Prueba de 3 minutos (4,5 repeticiones):** a los 2 minutos la frase de flauta empieza a notarse repetida → solución propuesta: una variante B sin flauta para alternar

## Cómo se llega

1. Elegí tempo y cantidad de compases y calculá la duración exacta
2. Componé pensando en el punto de unión desde el principio
3. Dejá libre el registro medio (aprox. 300 Hz–3 kHz) o usalo con instrumentos suaves
4. Escuchala 3 minutos en loop y anotá cuándo cansa

## Errores frecuentes

* Loop que termina con un final evidente
* Silencio al principio o al final del archivo
* Duración que no coincide con un número entero de compases
* Final con cadencia perfecta
* Silencio al principio o al final
* Duración que no coincide con los compases

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Unión invisible | 3 |
| Duración exacta y coherente | 2 |
| Registro medio despejado | 2 |
| Prueba de 3 minutos documentada | 2 |
| Entrega completa | 1 |
