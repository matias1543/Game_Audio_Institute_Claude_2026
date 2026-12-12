# Resolución — Ejercicio 3: QA y bug reports

[Ver consigna](../../../consignas/mezcla/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Ejemplo:**
```
Título: [AUDIO] La música de combate no vuelve a exploración si el enemigo muere en el agua
Build: 0.3.1 (PC, Editor)
Severidad: Media
Pasos:
  1. Entrar en combate con el lobo cerca del lago
  2. Llevarlo al agua y matarlo ahí
Resultado esperado: transición a música de exploración en el próximo compás
Resultado actual: la música de combate sigue en loop hasta reiniciar el nivel
Frecuencia: 4/5
Adjuntos: video_bug_musica.mp4, captura del Profiler (State GameState = Combat)
```
**Criterio:** pasos reproducibles, un solo problema por reporte, severidad justificada.

## Cómo se llega

1. Jugá con auriculares, solo escuchando
2. Anotá cada problema con el momento
3. Reproducí cada uno antes de reportarlo
4. Escribí un reporte por problema con severidad justificada

## Errores frecuentes

* Varios problemas en un reporte
* Pasos que no reproducen
* Severidad sin justificación

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 5 reportes | 3 |
| Pasos reproducibles | 3 |
| Un problema por reporte | 2 |
| Severidad justificada | 2 |
